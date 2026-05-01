# Unity Card Collector (2D Prototype)

This is a lightweight Unity prototype for a **2D card collecting game**.

## Features

- Open booster packs with weighted rarity drops.
- Build and persist your card collection (saved with `PlayerPrefs`).
- Track missing vs owned cards in a collection list.
- Run quick auto-resolved battles against an AI deck.
- Earn pack tokens from battles and complete-set bonuses.

## Unity Version

- Recommended: **Unity 2022.3.26f1** (configured in `ProjectSettings/ProjectVersion.txt`).

## How to Run

1. Open Unity Hub.
2. Click **Add** and select `UnityCardCollector`.
3. Open scene: `Assets/Scenes/Main.unity`.
4. Press **Play**.

The game UI is generated via `OnGUI` in `GameBootstrap.cs`, so no manual prefab setup is needed.

## Controls

- **Open Pack (cost 1 token)**: opens a 5-card pack and adds cards to collection.
- **Grant +1 Token**: debug helper to add currency.
- **Play Quick Battle**: auto-runs a short battle using your best owned cards.

## Main Scripts

- `CardData.cs` - card model and rarity enum.
- `CardDatabase.cs` - static/default card pool and random card selection.
- `CollectionSaveData.cs` - serializable save payload.
- `CollectionManager.cs` - collection inventory and save/load.
- `PackOpeningSystem.cs` - pack opening flow + rarity rolling.
- `CardBattleManager.cs` - quick battle simulation.
- `GameBootstrap.cs` - runtime bootstrap and UI.
