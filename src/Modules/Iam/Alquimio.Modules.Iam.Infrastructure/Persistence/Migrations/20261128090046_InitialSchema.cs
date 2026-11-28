using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Alquimio.Modules.Iam.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "iam");

            migrationBuilder.CreateTable(
                name: "UserProfile",
                schema: "iam",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExternalSubject = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PreferredLocale = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Theme = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    ExperienceLevel = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: true),
                    InterestsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPublicProfile = table.Column<bool>(type: "bit", nullable: false),
                    AgeAttestedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: true),
                    Status = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfile", x => x.Id);
                    table.CheckConstraint("CK_UserProfile_AgeAttestation", "[Status] <> 'Active' OR [AgeAttestedAt] IS NOT NULL");
                    table.CheckConstraint("CK_UserProfile_ExperienceLevel", "[ExperienceLevel] IN ('Beginner', 'Intermediate', 'Advanced')");
                    table.CheckConstraint("CK_UserProfile_InterestsJson", "ISJSON([InterestsJson]) = 1");
                    table.CheckConstraint("CK_UserProfile_PreferredLocale", "[PreferredLocale] IN ('es-419', 'en')");
                    table.CheckConstraint("CK_UserProfile_Status", "[Status] IN ('PendingAttestation', 'Active', 'Erased')");
                    table.CheckConstraint("CK_UserProfile_Theme", "[Theme] IN ('System', 'Light', 'Dark')");
                });

            migrationBuilder.CreateTable(
                name: "Consent",
                schema: "iam",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsentType = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    PolicyVersion = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    Granted = table.Column<bool>(type: "bit", nullable: false),
                    RecordedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consent", x => x.Id);
                    table.CheckConstraint("CK_Consent_ConsentType", "[ConsentType] IN ('Terms', 'Privacy', 'MarketingEmail', 'ReengagementEmail')");
                    table.ForeignKey(
                        name: "FK_Consent_UserProfile_UserId",
                        column: x => x.UserId,
                        principalSchema: "iam",
                        principalTable: "UserProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataSubjectRequest",
                schema: "iam",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestType = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    RequestedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false),
                    HandledBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataSubjectRequest", x => x.Id);
                    table.CheckConstraint("CK_DataSubjectRequest_RequestType", "[RequestType] IN ('Export', 'Delete')");
                    table.CheckConstraint("CK_DataSubjectRequest_Status", "[Status] IN ('Submitted', 'InProgress', 'Completed', 'Rejected')");
                    table.ForeignKey(
                        name: "FK_DataSubjectRequest_UserProfile_UserId",
                        column: x => x.UserId,
                        principalSchema: "iam",
                        principalTable: "UserProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleAssignment",
                schema: "iam",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Role = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    AssignedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false),
                    RevokedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RevokedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleAssignment", x => x.Id);
                    table.CheckConstraint("CK_RoleAssignment_Role", "[Role] IN ('Author', 'Reviewer', 'ContentAdmin', 'PlatformAdmin')");
                    table.ForeignKey(
                        name: "FK_RoleAssignment_UserProfile_UserId",
                        column: x => x.UserId,
                        principalSchema: "iam",
                        principalTable: "UserProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Consent_Current",
                schema: "iam",
                table: "Consent",
                columns: new[] { "UserId", "ConsentType", "RecordedAt" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "IX_DataSubjectRequest_Queue",
                schema: "iam",
                table: "DataSubjectRequest",
                columns: new[] { "Status", "RequestedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DataSubjectRequest_UserId",
                schema: "iam",
                table: "DataSubjectRequest",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UX_RoleAssignment_Active",
                schema: "iam",
                table: "RoleAssignment",
                columns: new[] { "UserId", "Role" },
                unique: true,
                filter: "[RevokedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfile_Email",
                schema: "iam",
                table: "UserProfile",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfile_ExternalSubject",
                schema: "iam",
                table: "UserProfile",
                column: "ExternalSubject",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consent",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "DataSubjectRequest",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "RoleAssignment",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "UserProfile",
                schema: "iam");
        }
    }
}
