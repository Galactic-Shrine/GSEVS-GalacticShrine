# Changelog · GalacticShrine

**English** · [Français](CHANGELOG.fr.md)

## Unreleased

### Tests

- Correct the historical theme test to accept the supported Linux and macOS theme values; production DLL unchanged (test build 10).

## [1.5.1] - 2026-12-24

### Fixed

- Correct nullable contracts and handle absent file/directory and storage references consistently.
- Build 1.5.1.172.

## 2026-12-22 · Source update (1.5.0.167)

Source update on GitHub: [c6a85f17c452](https://github.com/Galactic-Shrine/GSEVS-GalacticShrine/commit/c6a85f17c45235c6b493c0ba77430356eabce7ea). This is not a GitHub release.

### Changed

- Reorganize the library around shared services; separate HTTP, terminal, and identifier-specific code from the core.
- Replace the generic Chinese resource with Simplified and Traditional Chinese resources.
- Keep the xUnit suite with its library under Tests, as a separate project excluded from the production assembly.

## Preserved history

- [GitHub-CHANGELOG.md](Documentation/Historique/GitHub-CHANGELOG.md)
