# Alquimio Learning Platform

Portal de entrenamiento en temas relacionados con Azure, Cloud Native, Data Engineering, DevOps y más.

Bilingual (es-419 / en) technology learning platform: Training Academy, Interactive Labs, Tips & Tricks, Technical Articles and
**Alquimio**, an original AI mentor. *Transform Knowledge into Experience.*

## Status

Phase 1 — Foundations & Walking Skeleton (in progress). See [`docs/engineering/PHASE1_PROGRESS.md`](docs/engineering/PHASE1_PROGRESS.md).

## Documentation

- Product discovery, requirements, architecture and decisions: [`docs/discovery/`](docs/discovery/README.md)
- Official decision log: [`docs/discovery/25_DECISION_LOG.md`](docs/discovery/25_DECISION_LOG.md)
- Engineering conventions for contributors and agents: [`CLAUDE.md`](CLAUDE.md)

## Prerequisites

- .NET SDK 10.0.404 or a later 10.0 feature band (see `global.json`)
- Node.js 24+ and npm (web app; npm workspaces)

## Build

```bash
dotnet build Alquimio.slnx -c Release
dotnet test --solution Alquimio.slnx

npm install
npm run lint && npm run typecheck && npm run test
```

## License

MIT — see [LICENSE](LICENSE).
