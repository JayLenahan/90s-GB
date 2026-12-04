# Pocket Wilds — 90s GB

Original Game Boy Color inspired RPG world for Unity **6000.3.22f1**.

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
| Mossbank | Garden hometown | Flower gardens, pond, home, field study house, rest house |
| Orchard Way | Winding rural trail | Orchard rows, grass clearings, fishing pond and dock |
| Alderwick | Market crossroads | Fountain square, seed shop, guild, homes and rest house |
| Pinewatch Trail | Wooded ridge | Pine groves, switchbacks, lookout rock and trail markers |
| Flintvale | Quarry settlement | Stone plaza, spring, stoneworkers' hall, provisions and rest house |
| Riverwalk | River crossing | Long bridge, river bend, reed clearings and fishing spot |
| Bellwater | Harbor town | Waterfront docks, lighthouse, harbor exchange, sailor's home |

Seven compact outdoor maps (24×24 towns, 24×32 vertical routes, and a 32×24 river route), plus 15 enterable building interiors. Travel is bidirectional. Signs and residents describe the routes. Rest-house nurses restore existing parties and refill capsules. Shops and guilds currently provide dialogue, not trading or quests. The lighthouse is an outdoor landmark.

## Art and implementation

Current color screenshots: `Docs/PreviewsColor/`. The earlier monochrome screenshots in `Docs/Previews/` are historical.

The active sprite sheets are `Assets/Resources/Art/WorldColor.png` and `PeopleColor.png`, generated using the supplied Gold-era screenshots as style references. Runtime atlas slicing samples native-size sprites (16×20 people, 32×32 props, 64×64 buildings), uses point filtering, and renders a 160×144-style world viewport. Trees form dense borders; paths use stippled tiles; water is blue with animated ripples and rocky bank edges. The palette is full color with no green screen tint. UI panels are cream with blue accents. See `Docs/Art/ColorGeneration.md` for the prompts and provenance. Original green atlases are retained as historical assets.

`Region.cs` defines map geometry, connections, interiors and dialogue. `WorldView.cs` handles scrolling, sprite rendering, movement, interactions and the region map. Collision follows each object's rectangular footprint. Rendering currently uses IMGUI; this is an exploration milestone, not a finished RPG engine or campaign.

## Saves

Manual local JSON save: `Application.persistentDataPath/pocket-wilds.json`. Version 3 persists the current area and position. Version 1 and 2 saves migrate safely to the new Mossbank starting position, retaining the existing party. New adventure overwrites the prior save only when you select Save game.

## Validation and builds

Unity batch entry points:

- `ProjectSetup.Validate`: level growth, JSON round trip, all map exits and arrival tiles, all building entrances, interaction reachability, and area persistence.
- `ProjectSetup.Build`: runs validation and builds the development Mac application.
- `ProjectSetup.Create`: recreates the initial scene; use only when intentionally resetting it.

Development builds accept `--capture-tour /absolute/output/folder` to render screenshots of all outdoor areas, a room, and the region map. This option is excluded from release builds.

Source remote: https://github.com/JayLenahan/90s-GB.git
