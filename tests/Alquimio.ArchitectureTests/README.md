# Alquimio.ArchitectureTests — architecture conformance (ST-1.10)

**Purpose:** make illegal references and undeclared endpoints fail the build (NFR-MNT-02, ADR-001, ADR-015). The CI test
step runs these tests, so a violation blocks the pull request.

## Conventions the tests enforce

Modules live in namespaces `Alquimio.Modules.{Module}.{Layer}` (one project per layer, A-30):

| Layer | May depend on | Must not depend on |
|---|---|---|
| `Domain` | **Allowlist:** BCL (except `System.Data`, `System.Net.Http`, `System.Net.Sockets`), `Alquimio.BuildingBlocks` (not `.Web`), its own Domain and Contracts, other modules' Contracts | anything else (frameworks, `Microsoft.Extensions.*`, the host) |
| `Application` | Same allowlist as Domain, plus its own Application and `Microsoft.Extensions.Logging` (D-24) | anything else (e.g., `IServiceCollection`, `HttpClient`, EF Core) |
| `Infrastructure` | inner layers, frameworks, other modules' `Contracts` | other modules' internals, its own Endpoints, the host |
| `Endpoints` | inner layers, its Infrastructure (composition root), frameworks, other modules' `Contracts` | other modules' internals, the host |
| `Contracts` (published) | BCL allowlist, `Alquimio.BuildingBlocks`, other Contracts | any other layer of its own module |

- **Across modules:** only `Alquimio.Modules.{Other}.Contracts`; no module depends on the host (`Alquimio.Api`).
- **Namespaces:** every module type sits in a layer namespace, and a module assembly declares types only in its own namespace.
- **Coverage:** every `*.csproj` under `src/Modules` must be referenced (directly or transitively) by `Alquimio.Api`; otherwise its code would escape the rules.
- **BuildingBlocks:** never depends on a module or the host. `Alquimio.BuildingBlocks` (pure) also has no framework; `Alquimio.BuildingBlocks.Web` may use ASP.NET Core.
- **Endpoints (ADR-015):** every endpoint declares a **named** policy (`RequireAuthorization("RequireLearner")`) or `AllowAnonymous()`, on the endpoint or its group, and the policy must be **registered**. A bare `RequireAuthorization()`, an unknown policy name or a non-route endpoint fails. The runtime fallback policy (authenticated user) is added with JWT authentication in ST-1.16 (A-31).

## How it works

| File | Role |
|---|---|
| `Rules/Architectures.cs` | Loads the host plus every `Alquimio.*` assembly it references (ArchUnitNET), and the fixture assembly |
| `Rules/DependencyRules.cs` | Boundary, layer and BuildingBlocks rules over type dependencies; each returns `source -> target` violations |
| `Rules/EndpointPolicyRule.cs` | Lists endpoints without a named policy or anonymous access |
| `tests/Fixtures/Alquimio.ArchitectureFixtures` | Deliberate violations: each rule has a test proving it fails |

**Stories:** ST-1.10. The authorization matrix (`tests/authz-matrix.json`, ST-1.17) builds on the endpoint enumeration used here.
