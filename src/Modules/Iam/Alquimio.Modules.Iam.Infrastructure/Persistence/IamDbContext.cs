using Alquimio.BuildingBlocks.Persistence;
using Alquimio.BuildingBlocks.Persistence.Auditing;
using Alquimio.BuildingBlocks.Persistence.Outbox;
using Alquimio.BuildingBlocks.Persistence.ModelBuilding;
using Alquimio.Modules.Iam.Domain.Consents;
using Alquimio.Modules.Iam.Domain.DataSubjectRequests;
using Alquimio.Modules.Iam.Domain.Roles;
using Alquimio.Modules.Iam.Domain.Users;
using Alquimio.Modules.Iam.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.Modules.Iam.Infrastructure.Persistence;

/// <summary>The <c>iam</c> schema (doc 15 §2). Only this module reads or writes it; others use its Contracts (ADR-001).</summary>
public sealed class IamDbContext(DbContextOptions<IamDbContext> options) : DbContext(options)
{
    public const string Schema = "iam";

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    public DbSet<RoleAssignment> RoleAssignments => Set<RoleAssignment>();

    public DbSet<Consent> Consents => Set<Consent>();

    public DbSet<DataSubjectRequest> DataSubjectRequests => Set<DataSubjectRequest>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.ApplyAlquimioConventions();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfiguration(new UserProfileConfiguration());
        modelBuilder.ApplyConfiguration(new RoleAssignmentConfiguration());
        modelBuilder.ApplyConfiguration(new ConsentConfiguration());
        modelBuilder.ApplyConfiguration(new DataSubjectRequestConfiguration());

        // ST-1.12: role, consent and request changes are audited in the same transaction; platform owns the table.
        modelBuilder.AddAuditTable(excludeFromMigrations: true);
        // ST-1.13: events are written with the change that raises them (ADR-016); platform owns the tables.
        modelBuilder.AddOutboxTables(excludeFromMigrations: true);
    }
}

/// <summary>Used by <c>dotnet ef</c> only (migrations add / bundle).</summary>
public sealed class IamDesignTimeDbContextFactory : ModuleDesignTimeDbContextFactory<IamDbContext>
{
    protected override string Schema => IamDbContext.Schema;

    protected override IamDbContext Create(DbContextOptions<IamDbContext> options) => new(options);
}
