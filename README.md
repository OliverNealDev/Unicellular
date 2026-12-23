# Unicellular

An idle game about a growing colony, stress-tested with ten thousand cells.

**[Play in your browser](https://olivernealdev.itch.io/unicellular)** · [Read more on my site](https://oliverneal.dev/unicellular.html)

<picture><source media="(prefers-reduced-motion: reduce)" srcset=".github/media/unicellular.webp"><source type="image/avif" srcset=".github/media/unicellular.avif"><img src=".github/media/unicellular.webp" width="846" alt="Unicellular from above: glowing cells with little faces, drifting and fighting in the dark"></picture>

Made alone in Unity and released in February 2025.

## How it works

**Ten thousand cells, one manager.** The game rewards you for having more cells, so each one has to be cheap. One manager works through them all, instead of every cell running its own update.

**Not everything needs doing at the same speed.** Each cell acts on its decision twenty times a second. Breeding and levelling up are checked every two seconds. The expensive question, what’s near me, is asked for 150 cells at a time, picking up where it left off.

**What a cell does.** If another cell is in range it fights. If it’s hurt it rests. Otherwise it goes looking for food.

## Code to start with

- [How the colony runs at more than one speed](Assets/Scripts/Managers/UnicellManager/EntityManager.cs#L195-L214) in `EntityManager.cs`
- [How the cells take turns to look around](Assets/Scripts/Managers/UnicellManager/EntityManager.cs#L313-L367) in `EntityManager.cs`

## What I’d change

I’d build it on Unity’s Entity Component System, because most of this works around the cost of ten thousand separate game objects. The search for neighbours would go first. It leans on Unity’s 2D physics and makes a new array for every cell it looks around.

## Opening it

Unity 6 (6000.0.45f1). The scene is `Assets/Scenes/Play Scene.unity`.

Made by [Oliver Neal](https://oliverneal.dev).
