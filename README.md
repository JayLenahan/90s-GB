# Pocket Wilds — 90s GB

Original handheld-style RPG world for Unity **6000.3.22f1**.

## Play

Open this folder in Unity Hub, open `Assets/Scenes/Main.unity`, and press Play. Choose **New adventure** to start in Mossbank. A standalone Mac build is also generated locally at `Builds/PocketWilds.app` (not tracked in Git).

- **WASD / arrows:** walk; hold to keep moving.
- **Z / Enter / Space:** face a person or sign to interact. Face north at the center of a building's front wall to enter.
- **Z / Enter:** advance dialogue.
- **M:** region map. **Escape:** party/save menu.
- Walk through a room's bottom-center doorway to leave.
- Mouse selects title/menu buttons. Creature encounters and starter selection are disabled in this world-focused build; previous battle code remains for future development.

## Region

```text
Flintvale ── Riverwalk (03) ── Bellwater
    │
Pinewatch Trail (02)
    │
Alderwick
    │
Orchard Way (01)
    │
Mossbank
```

| Place | Identity | What is there |
| --- | --- | --- |
| Mossbank | Garden hometown | Windmill, flower gardens, home, field study house, rest house |
| Orchard Way | Winding rural trail | Orchard rows, grass clearings, fishing pond and dock |
| Alderwick | Market crossroads | Fountain square, seed shop, guild, homes and rest house |
| Pinewatch Trail | Wooded ridge | Pine groves, switchbacks, lookout rock and trail markers |
| Flintvale | Quarry settlement | Stone plaza, spring, stoneworkers' hall, provisions and rest house |
| Riverwalk | River crossing | Long bridge, river bend, reed clearings and fishing spot |
| Bellwater | Harbor town | Waterfront docks, lighthouse, harbor exchange, sailor's home |

Seven outdoor maps, each 40×32 tiles, plus 15 enterable building interiors. Travel is bidirectional. Signs and residents describe the routes. Rest-house nurses restore existing parties and refill capsules. Shops and guilds currently provide dialogue, not trading or quests. The lighthouse and windmill are outdoor landmarks.

## Art and implementation

Original generated world and human-character atlases are in `Assets/Resources/Art`. Point filtering and uncompressed import preserve edges. Human art includes four facing directions and alternate walking poses, plus eight NPC designs. The generated art is a first pass; it evokes handheld RPGs but is not an exact four-color hardware-authentic tileset. Terrain is drawn in code; buildings, props and people use the PNG atlases. See `Docs/Art/Generation.md` for provenance and prompts.

`Region.cs` defines map geometry, connections, interiors and dialogue. `WorldView.cs` handles scrolling, sprite rendering, movement, interactions and the region map. Collision follows each object's rectangular footprint. Rendering currently uses IMGUI; this is an exploration milestone, not a finished RPG engine or campaign.

## Saves

Manual local JSON save: `Application.persistentDataPath/pocket-wilds.json`. Version 2 persists the current area and position. Version 1 saves migrate to Mossbank with the existing party retained. New adventure overwrites the prior save only when you select Save game.

## Validation and builds

Unity batch entry points:

- `ProjectSetup.Validate`: level growth, JSON round trip, all map exits and arrival tiles, all building entrances, interaction reachability, and area persistence.
- `ProjectSetup.Build`: runs validation and builds the development Mac application.
- `ProjectSetup.Create`: recreates the initial scene; use only when intentionally resetting it.

Development builds accept `--capture-tour /absolute/output/folder` to render screenshots of all outdoor areas, a room, and the region map. This option is excluded from release builds.

Source remote: https://github.com/JayLenahan/90s-GB.git
