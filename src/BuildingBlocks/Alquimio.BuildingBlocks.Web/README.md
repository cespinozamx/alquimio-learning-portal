# Alquimio.BuildingBlocks.Web — ASP.NET Core contracts for modules

**Purpose:** the HTTP-side contracts that every module's Endpoints layer needs (ST-1.09). It is separate from
`Alquimio.BuildingBlocks` so Domain and Application layers never take an ASP.NET Core dependency (CLAUDE.md rule 2).
It references only the ASP.NET Core shared framework, never a module or an infrastructure library.

## Public contracts

| Type | Purpose |
|---|---|
| `Modules.IModule` | A bounded context plugged into the host: `Name` (kebab-case route segment and OpenAPI tag), `AddServices`, `MapEndpoints` |
| `Modules.ModuleExtensions.AddModules(configuration, params IModule[])` | Registers the modules listed explicitly by the host (no assembly scanning) |
| `Modules.ModuleExtensions.MapModules()` | Maps each module under `/api/v1/{Name}`; rejects duplicate names at startup |

**Data owned:** none. **Stories:** ST-1.09 (module registration), ST-1.10 (architecture tests will enforce that modules talk only through published contracts).
