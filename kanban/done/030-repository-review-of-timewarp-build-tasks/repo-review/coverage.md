# Coverage

Boundary reviewers add one row per area. An area with no row has not been reviewed yet.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `kanban/**` | none | skipped | Task history, excluded in `scope.md`; read only as an intent source |
| `source/**` | `package` | examined | Read all 4 files in full |
| `.github/`, `.githooks/`, `.editorconfig`, `.gitignore`, `.vscode/`, `.tools/timewarp/ganda/`, root build files, `msbuild/`, `documentation/`, `skills/`, `readme.md`, `AGENTS.md`, `glossary.md`, `license` | `ci-config` | examined | Read all 23 files in full |
| `assets/` | `ci-config` | sampled | 4 image files: type, size, and use checked; artwork not reviewed |
| `tests/**` | `tests` | examined | Read all 6 files in full |
| `tools/dev-cli/**`, `.tools/timewarp/dev-cli/dev.jsonc`, `.envrc` | `dev-cli` | examined | Read all 9 files in full |
