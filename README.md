# Pocket Wilds — 90s GB

An original, muted-color handheld-style exploration RPG in Unity **6000.3.22f1**, with a cozy year-3000 setting. Four connected towns, three routes, and fifteen enterable buildings. Creature designs, combat, trading, and quests remain future work.

## Play

Open `Assets/Scenes/Main.unity` and press Play. Select **New adventure**. The local Mac build is `Builds/PocketWilds.app` (ignored by Git).

- WASD / arrows: walk. Newer direction presses take priority; quick turns are buffered during a step.
- Z / Enter / Space: interact with the person or object ahead.
- Walk into the cyan doorway from below to enter; use the bottom-center exit inside.
- Z / Enter: dismiss dialogue. M: region map. Escape: menu. Menu buttons use the mouse.

If this project was open during the update, stop Play mode and reopen Main to load the new saved scene.

## Edit the world in Unity

The world is saved scene content, visible **before Play**. There is no runtime map builder, procedural town generator, or IMGUI world renderer.

- `Assets/Scenes/Main.unity`: Mossbank. Other towns, routes, and interiors are in the corresponding subfolders of `Assets/Scenes`.
- Each scene contains a Grid with Ground and Collision Tilemaps, placed props and characters, spawn markers, portals, a camera, and UI.
- `Assets/Tiles`: terrain Tile assets. Ground handles appearance; Collision contains invisible solid cells for water and walls. Keep both layers consistent when changing terrain.
- `Assets/Prefabs`: reusable buildings, furniture, residents, grass, and the player. Move placed objects in the Scene view; change dialogue in their World Interactable component.
- Building prefabs contain the visible door, wall colliders, portal, and outside arrival marker together. Keep the doorway clear. Each placed portal references its destination scene and named arrival marker.
- Interiors contain named furnishing groups, such as kitchen, bedroom, treatment area, workshop, or warehouse. Edit these directly in their scenes.
- `Assets/Art/Sprites`: standalone, point-filtered native sprites. Source art sheets live in `Assets/Resources/Art`.
- `Assets/UI`: editable UI Toolkit UXML, USS, and panel settings.
- `Assets/SceneCatalog.asset`: scene lookup for saves and development captures. Add new scenes to both the catalog and Build Settings.

Runtime scripts under `Assets/Scripts/SceneWorld` handle input, movement, interactions, animation, saving, UI, camera following, and transitions. They do not lay out towns or furnish rooms. `PlayerMotor.stepSeconds` controls walking speed independently of environmental animation. The camera follows directly without easing; ambient animation stays slow.

## Region

```text
Flintvale ── Riverwalk ── Bellwater
    │
Pinewatch Trail
    │
Alderwick
    │
Orchard Way
    │
Mossbank
```

| Town | Layout and interiors |
| --- | --- |
| Mossbank | Residential lane and cultivated gardens; home, gardener's home, field-study house, clinic |
| Alderwick | Market and fountain square; stocked shop, weaver's home, guild archive, clinic |
| Flintvale | Working yard; workshop hall, worker's home, supply store, clinic |
| Bellwater | Harbor street and docks; dispatch office with warehouse, shared sailor quarters, clinic |

The fifteen interiors have distinct furniture arrangements and appropriate floor materials. Furniture includes beds, kitchens, sofas, dining tables, treatment beds, cabinets, counters, shelving, refrigerators, desks, bookcases, workbenches, and lockers. Outdoor flowers and grass are excluded from rooms. Clinics restore the existing saved party and capsules; shops and guilds currently provide dialogue.

## Saves

Manual local JSON save: `Application.persistentDataPath/pocket-wilds.json`. Version 4 stores area and grid position. Older saves migrate to the new Mossbank starting position while retaining party data. Starting a new adventure does not overwrite the saved file until Save is selected.

## Validation

Unity menu **Pocket Wilds → Validate authored scenes** checks all 22 scenes: navigation, spawn markers, destinations, doorway alignment, interaction access, distinct furnished interiors, and actual movement against scene colliders. Input checks cover first-tick response, newer-key priority, short turns, releases, and expired taps.

Batch entry points: `SceneValidation.Validate` and `SceneValidation.Build`. The latter validates and produces the Mac development build. Validation opens scenes; save your scene edits before running it.

Development builds accept `--scene-capture /absolute/output/folder`: render all 22 scenes and exercise exit/entry round trips for all fifteen interiors, checking arrival positions. Current screenshots are in `Docs/SceneReview`; older preview folders show the previous implementation.

## Art

Original world and character sheets were generated using the built-in image tool; prompts and visual-reference notes are in `Docs/Art/FutureMotion.md`. New interior furniture provenance is in `Docs/Art/InteriorFurniture.md`. Source sheets are converted to imported sprite assets ahead of time; no textures are constructed during gameplay.

Source remote: https://github.com/JayLenahan/90s-GB.git
