using Microsoft.EntityFrameworkCore.Migrations;

namespace Alquimio.BuildingBlocks.Persistence.Migrations;

/// <summary>
/// Least-privilege grants for the application (doc 12 §1, doc 15 §1, T-07). The API's managed identity is a database user
/// whose only membership is <see cref="Role"/>: data access on each module schema, no DDL, no changes to the migration
/// history, and append-only tables where a module asks for them. Migrations run as a separate, privileged identity.
/// Each module's migration grants its own schema; creating the role is idempotent, so module order does not matter.
/// </summary>
public static class AppRoleMigrations
{
    /// <summary>Database role of the application user (A-47). Deployment adds the API identity to this role only.</summary>
    public const string Role = "alquimio_app";

    private const string HistoryTable = "__EFMigrationsHistory";

    // Names are interpolated into DDL, so only plain identifiers are accepted.
    private static void EnsureIdentifier(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!name.All(c => char.IsAsciiLetterOrDigit(c) || c == '_'))
        {
            throw new ArgumentException("Only letters, digits and underscores are allowed.", nameof(name));
        }
    }

    /// <summary>Creates the role if needed and grants it SELECT, INSERT, UPDATE and DELETE on <paramref name="schema"/>.</summary>
    public static void GrantSchemaToAppRole(this MigrationBuilder migrationBuilder, string schema)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        EnsureIdentifier(schema);

        migrationBuilder.Sql($"IF DATABASE_PRINCIPAL_ID(N'{Role}') IS NULL CREATE ROLE [{Role}];");
        migrationBuilder.Sql($"GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[{schema}] TO [{Role}];");
        // The history table lives in the schema too; only the migration job may change it.
        migrationBuilder.Sql($"DENY INSERT, UPDATE, DELETE ON [{schema}].[{HistoryTable}] TO [{Role}];");
    }

    /// <summary>Reverts <see cref="GrantSchemaToAppRole"/> for <paramref name="schema"/>. The role itself is kept.</summary>
    public static void RevokeSchemaFromAppRole(this MigrationBuilder migrationBuilder, string schema)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        EnsureIdentifier(schema);

        migrationBuilder.Sql($"REVOKE INSERT, UPDATE, DELETE ON [{schema}].[{HistoryTable}] FROM [{Role}];");
        migrationBuilder.Sql($"REVOKE SELECT, INSERT, UPDATE, DELETE ON SCHEMA::[{schema}] FROM [{Role}];");
    }

    /// <summary>
    /// Makes <paramref name="schema"/>.<paramref name="table"/> append-only for the role: an explicit DENY wins over the
    /// schema grant, so the role keeps INSERT and SELECT only (NFR-AUD-01, T-07).
    /// </summary>
    public static void MakeAppendOnlyForAppRole(this MigrationBuilder migrationBuilder, string schema, string table)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        EnsureIdentifier(schema);
        EnsureIdentifier(table);

        migrationBuilder.Sql($"DENY UPDATE, DELETE ON [{schema}].[{table}] TO [{Role}];");
    }

    /// <summary>Reverts <see cref="MakeAppendOnlyForAppRole"/>.</summary>
    public static void RevokeAppendOnlyForAppRole(this MigrationBuilder migrationBuilder, string schema, string table)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        EnsureIdentifier(schema);
        EnsureIdentifier(table);

        migrationBuilder.Sql($"REVOKE UPDATE, DELETE ON [{schema}].[{table}] FROM [{Role}];");
    }
}
