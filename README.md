# Starborne Empires

A 2D space strategy game made in Unity with C#. I built it for my A-level Computer Science coursework.

You explore eight planets, build mines and cities to earn resources, and defend them against aliens and asteroids.

## Features

- **Alien pathfinding:** aliens use the A* algorithm on a grid of nodes to chase the player around planets. Each search is spread over many frames so the game stays smooth.
- **Turrets:** four types, which aim at the closest alien or asteroid in range
- **Economy:** population, oil, iron, titanium, crystals and uranium
- **Upgrades:** ten upgrades for the player, resources and turrets
- **Difficulty:** aliens and asteroids get stronger over ten levels
- **Gravity:** planets pull in the player and other objects
- **Saving:** progress is stored as JSON

## Run it

1. Open this folder in Unity Hub with Unity **6000.0.30f1**.
2. Open `Assets/#Scenes/MenuScene.unity` and press Play.
3. Log in with username `Gaurav` and password `123`.

## Where to look

- `Assets/Game Screen/Entities/Aliens/Pathfinding`: A* pathfinding
- `Assets/Game Screen/Buildings`: buildings and turrets
- `Assets/GameData/PlayerDataManager.cs`: saving and loading

## Notes

- The background music isn't included because I don't own the rights to it.
- The login is a simple demo that uses unsalted SHA-256. I would now use Argon2id with a salt.
- Code from other sources, including ChatGPT, is credited in the comments.
