# Repository Guidelines

## Project Structure & Module Organization
This repository is a minimal .NET terminal UI prototype.

- `Program.cs`: application entry point and terminal control loop.
- `HackTui.csproj`: project configuration (`net9.0`, nullable enabled).
- `HackTui.sln`: solution file for IDE and CLI workflows.
- `bin/`, `obj/`: build artifacts (generated; do not edit).

As the project grows, prefer organizing source into folders like `src/Terminal/`, `src/Input/`, and `tests/`.

## Build, Test, and Development Commands
Use the .NET CLI from the repository root:

- `dotnet restore`: restore NuGet dependencies.
- `dotnet build`: compile the project in Debug mode.
- `dotnet run`: run the TUI locally in your terminal (iTerm2 target).
- `dotnet format`: apply SDK-based formatting rules.
- `dotnet test`: run tests (after a test project is added).

Example:
```bash
dotnet build
dotnet run
```

## Coding Style & Naming Conventions
- 4-space indentation.
- Braces on same line (example below)
- Prefer explicit, descriptive names: `EnterAlternateScreen`, `ExitAlternateScreen`.
- Use `PascalCase` for types/methods/constants and `camelCase` for locals/parameters.
- Keep methods small and focused; isolate terminal escape-sequence logic behind named constants or helpers.
- Respect nullable reference types; avoid suppressing warnings unless justified.

## Testing Guidelines
There is no test project yet. When adding tests:

- Use xUnit (`dotnet new xunit -o tests/HackTui.Tests`).
- Name test files `<UnitUnderTest>Tests.cs`.
- Name test methods `Action_State_ExpectedResult`.
- Run `dotnet test` before opening a PR.

Prioritize tests for input handling, terminal state transitions, and graceful shutdown behavior.

## Commit & Pull Request Guidelines
This repository currently has no commit history; adopt Conventional Commits:

- `feat: add key handling for quit`
- `fix: restore terminal state on exception`
- `docs: add contributor guidelines`

PRs should include:
- a concise description of behavior changes,
- relevant issue links (`Closes #<id>` when applicable),
- terminal screenshots or output snippets for visible TUI changes,
- confirmation that `dotnet build` (and tests, if present) pass.
