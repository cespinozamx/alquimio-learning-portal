using Alquimio.BuildingBlocks.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Alquimio.Modules.Iam.Infrastructure.Persistence.Migrations
{
    /// <summary>ST-1.12 / T-07: the application role reads and writes the <c>iam</c> schema; no DDL, no history changes.</summary>
    public partial class AppRoleGrants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.GrantSchemaToAppRole(IamDbContext.Schema);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RevokeSchemaFromAppRole(IamDbContext.Schema);
        }
    }
}
