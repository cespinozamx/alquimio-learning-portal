using Alquimio.BuildingBlocks.Persistence.Auditing;
using Alquimio.BuildingBlocks.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Alquimio.Modules.Platform.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// ST-1.12 / T-07: the application role reads and writes the <c>platform</c> schema, except <c>AuditEvent</c>, which is
    /// append-only for it (INSERT and SELECT only, NFR-AUD-01).
    /// </summary>
    public partial class AppRoleGrants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.GrantSchemaToAppRole(PlatformDbContext.Schema);
            migrationBuilder.MakeAppendOnlyForAppRole(PlatformDbContext.Schema, nameof(AuditEvent));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RevokeAppendOnlyForAppRole(PlatformDbContext.Schema, nameof(AuditEvent));
            migrationBuilder.RevokeSchemaFromAppRole(PlatformDbContext.Schema);
        }
    }
}
