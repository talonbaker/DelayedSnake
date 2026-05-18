# DelayedSnake — project CLAUDE.md

> Per-project notes for Claude Code sessions. Read together with the user-level
> `~/.claude/CLAUDE.md`, which defines the standard workflow, role model, and
> engineering priorities. This file only adds project-specific context and
> overrides.

## What this project is

DelayedSnake is an experimental Unity 2D snake game where the player's inputs
are queued through a configurable delay buffer (`controlDelay` segments).
The point of the experiment is to find out the maximum number of input delays
before the game becomes unplayable — and to make that exploration feel like a
hand-drawn notebook doodle.

## Where things live

- Unity project root: `DelayedSnake/`
- Target editor: **Unity 6 (`6000.4.3f1`)**
- Scripts: `DelayedSnake/Assets/Scripts/`
  - `SnakeHead.cs` — input, delay buffer, head movement, body spawning
  - `SnakeBodySegment.cs` — per-segment positioning and sprite swap
- Scene: `DelayedSnake/Assets/Scenes/DelayedSnakeGame.unity`
- Sprites: `DelayedSnake/Assets/Sprites/` (notebook-paper aesthetic)
- Tests (planned): `DelayedSnake/Assets/Tests/`

## Where work is tracked

- Repo: <https://github.com/talonbaker/DelayedSnake>
- Issues: <https://github.com/talonbaker/DelayedSnake/issues>
- PRs: <https://github.com/talonbaker/DelayedSnake/pulls>
- Project board (v2): <https://github.com/users/talonbaker/projects/3>
- Active Epic — *v0.1, Core playable snake*: <https://github.com/talonbaker/DelayedSnake/issues/14>

Project board columns (per user CLAUDE.md §3): Backlog → Ready → In Progress → In Review → Awaits Weekend Test → Done.

## Conventions

- One PR per Story. Branch naming: `<type>/<short-kebab-summary>` where type is
  `feat`, `fix`, `chore`, `docs`, `refactor`, or `test`.
- Unity scenes and prefabs are merge-hostile — keep scene changes in their own
  PRs where possible, and prefer building objects from script (`Start()`) over
  authoring them in the scene when the construction is mechanical.
- `controlDelay` is the experiment knob. Anywhere the player can tweak it
  (inspector, UI slider, command-line arg) should agree on the same range.

## Unity-specific notes

- The Coplay Unity-MCP package is installed (`Packages/manifest.json`), so
  Editor automation is possible via MCP when the editor is running.
- `.meta` files are version-controlled; never edit them by hand unless you
  understand the GUID consequences.
- `Library/`, `Logs/`, `UserSettings/`, `Temp/` are ignored — do not commit
  them.

## Overrides from user CLAUDE.md

None yet. Strong defaults apply.
