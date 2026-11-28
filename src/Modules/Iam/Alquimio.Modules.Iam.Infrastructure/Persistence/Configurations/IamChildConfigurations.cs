using Alquimio.BuildingBlocks.Persistence.ModelBuilding;
using Alquimio.Modules.Iam.Domain.Consents;
using Alquimio.Modules.Iam.Domain.DataSubjectRequests;
using Alquimio.Modules.Iam.Domain.Roles;
using Alquimio.Modules.Iam.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Alquimio.Modules.Iam.Infrastructure.Persistence.Configurations;

/// <summary><c>iam.RoleAssignment</c>: at most one active assignment per user and role.</summary>
internal sealed class RoleAssignmentConfiguration : IEntityTypeConfiguration<RoleAssignment>
{
    public void Configure(EntityTypeBuilder<RoleAssignment> builder)
    {
        builder.ToTable(nameof(RoleAssignment));
        builder.HasKey(assignment => assignment.Id);
        builder.Property(assignment => assignment.Id).ValueGeneratedNever();
        builder.HasStringEnum(assignment => assignment.Role);
        builder.HasOne<UserProfile>().WithMany().HasForeignKey(assignment => assignment.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(assignment => new { assignment.UserId, assignment.Role })
            .IsUnique()
            .HasDatabaseName("UX_RoleAssignment_Active")
            .HasFilter("[RevokedAt] IS NULL");
    }
}

/// <summary><c>iam.Consent</c>: append-only history, indexed for the current-consent lookup.</summary>
internal sealed class ConsentConfiguration : IEntityTypeConfiguration<Consent>
{
    public void Configure(EntityTypeBuilder<Consent> builder)
    {
        builder.ToTable(nameof(Consent));
        builder.HasKey(consent => consent.Id);
        builder.Property(consent => consent.Id).ValueGeneratedNever();
        builder.HasStringEnum(consent => consent.ConsentType);
        builder.Property(consent => consent.PolicyVersion).HasMaxLength(Consent.PolicyVersionMaxLength).IsUnicode(false);
        builder.HasOne<UserProfile>().WithMany().HasForeignKey(consent => consent.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(consent => new { consent.UserId, consent.ConsentType, consent.RecordedAt })
            .HasDatabaseName("IX_Consent_Current")
            .IsDescending(false, false, true);
    }
}

/// <summary><c>iam.DataSubjectRequest</c>: indexed for the admin queue.</summary>
internal sealed class DataSubjectRequestConfiguration : IEntityTypeConfiguration<DataSubjectRequest>
{
    public void Configure(EntityTypeBuilder<DataSubjectRequest> builder)
    {
        builder.ToTable(nameof(DataSubjectRequest));
        builder.HasKey(request => request.Id);
        builder.Property(request => request.Id).ValueGeneratedNever();
        builder.HasStringEnum(request => request.RequestType);
        builder.HasStringEnum(request => request.Status);
        builder.Property(request => request.Notes).HasMaxLength(DataSubjectRequest.NotesMaxLength);
        builder.HasOne<UserProfile>().WithMany().HasForeignKey(request => request.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(request => new { request.Status, request.RequestedAt }).HasDatabaseName("IX_DataSubjectRequest_Queue");
    }
}
