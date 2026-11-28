using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alquimio.BuildingBlocks.Persistence.ModelBuilding;

/// <summary>Data-model conventions of doc 15 §1, applied by every module's EF Core model.</summary>
public static class SqlServerModelExtensions
{
    /// <summary>Enums are stored as readable strings, <c>varchar(32)</c>.</summary>
    public const int EnumMaxLength = 32;

    /// <summary>Times are <c>datetimeoffset(3)</c>, always UTC.</summary>
    public static ModelConfigurationBuilder ApplyAlquimioConventions(this ModelConfigurationBuilder configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        configuration.Properties<DateTimeOffset>().HavePrecision(3);
        return configuration;
    }

    /// <summary>Stores <typeparamref name="TEnum"/> by name in <c>varchar(32)</c>, with a CHECK listing the names.</summary>
    public static PropertyBuilder<TEnum> HasStringEnum<TEntity, TEnum>(
        this EntityTypeBuilder<TEntity> entity, Expression<Func<TEntity, TEnum>> property)
        where TEntity : class
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(entity);
        var builder = entity.Property(property).HasConversion<string>().HasMaxLength(EnumMaxLength).IsUnicode(false);
        entity.HasAllowedValuesCheck(builder.Metadata.GetColumnName(), Enum.GetNames<TEnum>());
        return builder;
    }

    /// <summary>Nullable variant of <see cref="HasStringEnum{TEntity,TEnum}(EntityTypeBuilder{TEntity},Expression{Func{TEntity,TEnum}})"/>; NULL passes the CHECK.</summary>
    public static PropertyBuilder<TEnum?> HasStringEnum<TEntity, TEnum>(
        this EntityTypeBuilder<TEntity> entity, Expression<Func<TEntity, TEnum?>> property)
        where TEntity : class
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(entity);
        var builder = entity.Property(property).HasConversion<string>().HasMaxLength(EnumMaxLength).IsUnicode(false);
        entity.HasAllowedValuesCheck(builder.Metadata.GetColumnName(), Enum.GetNames<TEnum>());
        return builder;
    }

    /// <summary>A code column (<c>varchar</c>) restricted by CHECK to <paramref name="allowed"/>, e.g. locale codes.</summary>
    public static PropertyBuilder<string> HasAllowedValues<TEntity>(
        this EntityTypeBuilder<TEntity> entity, Expression<Func<TEntity, string>> property, int maxLength, IEnumerable<string> allowed)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        var builder = entity.Property(property).HasMaxLength(maxLength).IsUnicode(false);
        entity.HasAllowedValuesCheck(builder.Metadata.GetColumnName(), allowed);
        return builder;
    }

    /// <summary>JSON text in <c>nvarchar(max)</c> with an <c>ISJSON</c> CHECK (NULL passes), for genuinely schemaless data.</summary>
    public static PropertyBuilder<string?> HasJsonText<TEntity>(
        this EntityTypeBuilder<TEntity> entity, Expression<Func<TEntity, string?>> property)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        var builder = entity.Property(property).HasColumnType("nvarchar(max)");
        entity.HasJsonCheck(builder.Metadata.GetColumnName());
        return builder;
    }

    /// <summary>Adds the <c>ISJSON</c> CHECK on an existing column (for example an EF primitive collection).</summary>
    public static EntityTypeBuilder<TEntity> HasJsonCheck<TEntity>(this EntityTypeBuilder<TEntity> entity, string column)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        return entity.ToTable(table => table.HasCheckConstraint(ConstraintName(entity, column), $"ISJSON([{column}]) = 1"));
    }

    private static void HasAllowedValuesCheck<TEntity>(this EntityTypeBuilder<TEntity> entity, string column, IEnumerable<string> allowed)
        where TEntity : class
    {
        var values = string.Join(", ", allowed.Select(value => $"'{value.Replace("'", "''", StringComparison.Ordinal)}'"));
        entity.ToTable(table => table.HasCheckConstraint(ConstraintName(entity, column), $"[{column}] IN ({values})"));
    }

    private static string ConstraintName<TEntity>(EntityTypeBuilder<TEntity> entity, string column)
        where TEntity : class =>
        $"CK_{entity.Metadata.GetTableName() ?? entity.Metadata.ClrType.Name}_{column}";
}
