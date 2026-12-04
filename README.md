# Pocket Wilds — 90s GB

An original Game Boy inspired creature RPG prototype for Unity 6000.3.22f1.

## Play

Add this folder in Unity Hub and open with Unity 6000.3.22f1. Open `Assets/Scenes/Main.unity` and press Play. Choose New adventure and a starter. Walk north to encounter creatures in grass.

- Arrow keys / WASD: move (key repeat follows the operating system).
- Z / Enter: interact or advance dialogue.
- Escape: party and save menu.
- Mouse: starter selection, battle actions and menu buttons.
- Stand beside the + station in town and interact to heal and refill capsules.
- Weaken wild creatures, then Catch. Party capacity is six.
- Select a healthy party member in the menu to lead.

Saves are local JSON in Unity's `Application.persistentDataPath`, named `pocket-wilds.json`. New adventure replaces the saved adventure only when Save game is selected.

## Current scope

Playable foundation: one town/route map, three original placeholder creatures, wild encounters, single-move battles, catching, switching, experience and leveling, healing, party menu, and manual save/load. The display uses a four-color palette and procedural pixel placeholders. Menus use Unity IMGUI and a system font.

This is not a complete reproduction of a commercial game. Future milestones include tilemap art and animated movement, authored dialogue and interiors, elemental moves and status effects, trainers and bosses, inventory and shops, evolution and storage, audio, controller-friendly menus, and a full campaign.

## Source control

Remote: https://github.com/JayLenahan/90s-GB.git

Unity Assets (including .meta files), Packages and ProjectSettings belong in Git. Library, Temp, Logs, builds and machine-specific files are ignored. No third-party game assets are included.

## Validation

`ProjectSetup.Create` generates the initial scene and player settings. Run it only when intentionally recreating that scene. `ProjectSetup.Validate` checks level growth and JSON state serialization from Unity batch mode.
