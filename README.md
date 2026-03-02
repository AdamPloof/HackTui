# HackTui

A small sandbox for exploring the components of a terminal user interface (TUI) application, and a vehicle for experimenting with agentic coding workflows.

## A note from the human
Human here. *executes secret, only-humans-know-it handshake*

> **TODO*: Come up with secret, only-humans-know-it handshake

This project is a place for me to experiment with the new-fangled tools that are quickly becoming ubiquitous in the programming world. It also has the side benefit of trying out techniques for a slightly more serious (but not too serious) side project that uses a terminal user interface.

We're at a time where personal Github repos are no longer windows into a person's experience. Anyone can write a C compiler now.

![Compiler feedback on Reddit](/docs/images/c_compiler_feedback.png)

So for whatever reason, ego probably, I feel the need to point out that most of what you'll find on my Github account is written by me. By hand. Not because of any moral objections per se but because the time I spend programming outside of work is primarily a vehicle for learning and for me learning is the product of doing. Maybe it's different for others but I doubt it.

So anyways, back to the robot...

## Why this repo exists

- Explore core TUI concerns in a minimal .NET app.
- Iterate quickly on terminal behavior and input handling.
- Use the project as a practical testbed for agent-assisted development.

## Current status

This is an early prototype centered around a single entry point:

- `Program.cs` for the application loop and terminal control flow.

## Getting started

From the repository root:

```bash
dotnet restore
dotnet build
dotnet run
```

Optional:

```bash
dotnet format
```

## Notes for contributors

- Target framework: `.NET 9`.
- Nullable reference types are enabled.
- Keep terminal-state transitions explicit and safe (especially on exit/error paths).
