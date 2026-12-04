# Pocket Wilds — 90s GB

Original Game Boy Color inspired RPG world for Unity **6000.3.22f1**.

## Play

Open this folder in Unity Hub, open `Assets/Scenes/Main.unity`, and press Play. Choose **New adventure** to start in Mossbank. A standalone Mac build is also generated locally at `Builds/PocketWilds.app` (not tracked in Git).

- **WASD / arrows:** walk; hold to keep moving.
- **Z / Enter / Space:** face a person or kiosk to interact. Walk north into the cyan-framed doorway to enter automatically (Z also opens it when aligned).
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

Current screenshots and animation previews: `Docs/PreviewsFuture/`. Earlier color and monochrome captures in `Docs/PreviewsColor/` and `Docs/Previews/` are historical.

The active world sheet is `Assets/Resources/Art/WorldFuture.png`: muted steel architecture, solar roofs, cyan terminals, and jade vegetation. `PeopleColor.png` supplies human sprites; `EnvironmentMotion.png` supplies grass, ripple and flower frames. The built-in image-generation tool produced these original assets. See `Docs/Art/FutureMotion.md` for the prompts and the inspected FireRed/Gold references.

The world remains on a 160×144-style viewport with point-filtered pixel art. Grass sways and plays a local four-frame reaction when stepped on; foreground leaves obscure boots. Water ripples, flowers, canopy tips, information kiosks, energy fountains and beacon lights animate. The palette is darker and more restrained, with high-contrast characters.

Every building has exactly one cyan-framed door tile. Art, collision, entry animation and return position share that coordinate. Walking into the adjacent facade stays blocked. Sliding panels open before the player steps inside, followed by a brief fade.

`Region.cs` defines map geometry, connections, interiors and dialogue. `WorldView.cs` handles scrolling, sprite rendering, movement, interactions and the region map. `WorldMotion.cs` handles environmental motion and animated door entry. Collision follows each object's rectangular footprint. Rendering currently uses IMGUI; this is an exploration milestone, not a finished RPG engine or campaign.

## Saves

Manual local JSON save: `Application.persistentDataPath/pocket-wilds.json`. Version 3 persists the current area and position. Version 1 and 2 saves migrate safely to the new Mossbank starting position, retaining the existing party. New adventure overwrites the prior save only when you select Save game.

## Validation and builds

Unity batch entry points:

- `ProjectSetup.Validate`: level growth, JSON round trip, all map exits and arrival tiles, all building entrances, blocked adjacent facade tiles, aligned exit positions, grass reaction lifecycle, interaction reachability, and area persistence.
- `ProjectSetup.Build`: runs validation and builds the development Mac application.
- `ProjectSetup.Create`: recreates the initial scene; use only when intentionally resetting it.

Development builds accept `--capture-tour /absolute/output/folder` to render screenshots of all outdoor areas, a room, and the region map. `--capture-motion /absolute/output/folder` additionally checks all 15 actual door-entry/return flows and records grass and door animation frames. These options are excluded from release builds.

Source remote: https://github.com/JayLenahan/90s-GB.git
