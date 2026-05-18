# DelayedSnake

Experimental game of snake but the inputs are delayed by some amount of steps.

Unity 2D project to find out the maximum number of 'input delays' before a player can no longer play a game of snake effectively.

## Project

- Unity 2022.3.50f1
- Project folder: `DelayedSnake/`
- Open via Unity Hub > Add > select `DelayedSnake/`

## Controls

- WASD or arrow keys move the snake.
- The snake does **not** move on its own — it only moves when you press a direction key.
- With `controlDelay = 1` (the default), the first key press is banked. The snake first moves on your **second** press, executing your first one. Each subsequent press executes the next queued direction.
- Set `controlDelay = 0` on the `SnakeHead` component for a standard, undelayed game.

## Scripts

- `Assets/Scripts/SnakeHead.cs` — handles input, the delay buffer, head movement, and spawns the body chain at runtime.
- `Assets/Scripts/SnakeBodySegment.cs` — positions and re-skins each body segment (straight / corner / tail) every move.

## Setting up the scene

1. Open `DelayedSnake/` in Unity Hub with editor 2022.3.50f1.
2. Create a new scene (`Assets/Scenes/DelayedSnakeGame.unity`).
3. Set the Main Camera to `Orthographic`, position `(0, 0, -10)`.
4. Create an empty GameObject called `SnakeHead`.
5. Add a `SpriteRenderer` and set its sprite to `SnakeHead.png`.
6. Add the `SnakeHead` script and drag the straight, corner, and tail sprites into the matching fields.
7. Hit Play.
