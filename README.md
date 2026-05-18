# DelayedSnake

Experimental game of snake but the inputs are delayed by some amount of steps.

Unity 2D project to find out the maximum number of *input delays* before a
player can no longer play a game of snake effectively.

![DelayedSnake title logo](TitlePageLogo.png)

## Project

- Unity **6 (6000.4.3f1)**
- Project folder: `DelayedSnake/`
- Open via Unity Hub > Add > select `DelayedSnake/`, then open the scene
  `Assets/Scenes/DelayedSnakeGame.unity` and hit Play.

## Controls

- WASD or arrow keys move the snake.
- The snake does **not** move on its own — it only moves when you press a
  direction key.
- With `controlDelay = 1` (the default), the first key press is banked. The
  snake first moves on your **second** press, executing your first one. Each
  subsequent press executes the next queued direction.
- Set `controlDelay = 0` on the `SnakeHead` component for a standard,
  undelayed game. Higher values queue more presses ahead.

## Scripts

- `Assets/Scripts/SnakeHead.cs` — handles input, the delay buffer, head
  movement, and spawns the body chain at runtime.
- `Assets/Scripts/SnakeBodySegment.cs` — positions and re-skins each body
  segment (straight / corner / tail) every move.

## Repo layout

```
.
├── CLAUDE.md            ← project notes for Claude Code sessions
├── README.md            ← you are here
├── TitlePageLogo.png    ← title-screen art
├── DelayedSnake/        ← Unity project root
│   ├── Assets/
│   │   ├── Materials/
│   │   ├── Scenes/      ← DelayedSnakeGame.unity
│   │   ├── Screenshots/ ← playtest captures
│   │   ├── Scripts/     ← gameplay scripts
│   │   └── Sprites/     ← all PNG art
│   ├── Packages/
│   └── ProjectSettings/
└── .github/             ← issue / PR templates + labels.yml
```

## Where work is tracked

All work lives on GitHub:

- [Issues](https://github.com/talonbaker/DelayedSnake/issues) — Epics, Stories,
  Bugs, Decision-requests.
- [Pull requests](https://github.com/talonbaker/DelayedSnake/pulls) — one PR
  per Story. The PR body is the test-report packet.
