using Alquimio.BuildingBlocks.Persistence.ModelBuilding;
using Alquimio.Modules.Iam.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alquimio.Modules.Iam.Infrastructure.Persistence.Configurations;

/// <summary><c>iam.UserProfile</c> with the doc 15 §3 constraints (D-28 attestation rule).</summary>
internal sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public const string InterestsColumn = "InterestsJson";
    public const string VersionProperty = "Version";

    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable(nameof(UserProfile), table => table.HasCheckConstraint(
            "CK_UserProfile_AgeAttestation", $"[Status] <> '{nameof(UserStatus.Active)}' OR [AgeAttestedAt] IS NOT NULL"));
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).ValueGeneratedNever();

        builder.Property(user => user.ExternalSubject).HasMaxLength(UserProfile.ExternalSubjectMaxLength);
        builder.HasIndex(user => user.ExternalSubject).IsUnique();

        builder.Property(user => user.Email).HasMaxLength(UserProfile.EmailMaxLength);
        builder.HasIndex(user => user.Email).IsUnique().HasFilter("[Email] IS NOT NULL");

        builder.Property(user => user.DisplayName).HasMaxLength(UserProfile.DisplayNameMaxLength);
        builder.HasAllowedValues(user => user.PreferredLocale, SupportedLocales.MaxLength, SupportedLocales.All);
        builder.HasStringEnum(user => user.Theme);
        builder.HasStringEnum(user => user.ExperienceLevel);
        builder.HasStringEnum(user => user.Status);

        // EF primitive collection: a JSON array of taxonomy term IDs (doc 15 InterestsJson).
        builder.PrimitiveCollection(user => user.InterestIds).HasColumnName(InterestsColumn);
        builder.HasJsonCheck(InterestsColumn);

        // Optimistic concurrency on the mutable aggregate (doc 15 §1); a shadow property keeps the Domain storage-free.
        builder.Property<byte[]>(VersionProperty).IsRowVersion();
    }
}
