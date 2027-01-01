# Fridge Raider

2D stealth game made in Unity: you play as a raccoon that sneaks into the neighbourhood's houses at night to gather food for its kits before time runs out.

Final project for Paradigmas y Técnicas de Programación · Universidad Pontificia Comillas (ICAI).

## Authors
- Eduardo Tovar Ruiz
- Miguel Troyano Martín

## Requirements
- Unity **6000.6.8f1**
- Git LFS (`git lfs install`)

## Opening the project
1. Clone the repository.
2. Run `git lfs pull`.
3. Open the folder with Unity Hub (version 6000.6.8f1).

## How to play
- Each night, choose a house and an entry point.
- Find food without being seen by the owner and get out before dawn.
- If you get caught in a house, you can't go back to it.
- Gather enough food for your kits before the nights run out.

## Project structure
```
Assets/
  _Project/
    Scripts/
      UI/          # HUD, house map, shop, menus
      Core/        # GameManager, game state machine and states
      Night/       # Night setup and flow, entry points, hiding spots, food, traps
      Campaign/    # Campaign state, house records, night results
      Player/      # Raccoon: movement, vision, inventory, scent, stats and upgrades, status effects
      AI/          # Owners: state machine, perception, pathfinding
      Shared/      # Event bus, events, shared interfaces
      Data/        # ScriptableObject classes
    ScriptableObjects/  # Design data assets: houses, owners, food, upgrades, config
    Prefabs/
    Scenes/
    Art/
    Audio/
    Sandbox/       # Test scenes and assets: one folder per line of work, not in the build
```

## Credits
Third-party assets keep their own licenses. See `CREDITS.md`.
