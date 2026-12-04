# Dusk / year-3000 environment and animation pass

## References inspected

- User grass GIF: https://i.imgur.com/0QvfQHI.gif — inspected across 35 frames. The reference combines leaf movement with localized movement around the player and foreground grass over the lower body.
- FireRed grass artwork: https://github.com/pret/pokefirered/blob/master/graphics/field_effects/pics/tall_grass.png
- FireRed grass animation sequence: https://github.com/pret/pokefirered/blob/master/src/data/field_effects/field_effect_objects.h — five frame entries in the tall-grass reaction; the original artwork and code are reference only.
- FireRed general tiles: https://github.com/pret/pokefirered/blob/master/data/tilesets/primary/general/tiles.png
- Gold Johto tiles: https://github.com/pret/pokegold/blob/master/gfx/tilesets/johto.png
- Gold tile animation routines: https://github.com/pret/pokegold/blob/master/engine/tilesets/tileset_anims.asm — discrete water/flower frame updates and tile scrolling informed the restrained, pixel-stepped motion.

Reference downloads stayed outside the repository. The game uses original generated art and its own animation implementation.

## Current assets and behavior

The built-in image-generation tool created `Assets/Resources/Art/WorldFuture.png` and `EnvironmentMotion.png`. The prior color human sheet remains active. No creature art was created.

WorldFuture is a 4×4 sheet matching the earlier world atlas indices: trees, pine, rock, grass; home, clinic, shop, research hall; kiosk, planter, fountain, cargo crate; rail, dock, turbine, beacon. Building art deliberately has no doors. Door panels are drawn at an explicit grid coordinate shared by rendering, collision and transition code.

EnvironmentMotion has four frames per row: gentle grass sway; footstep grass rustle; ripple ring; flowers. Animation frames share bounds within each row, preventing the individual-frame cropping jitter that an ordinary asset atlas would produce. Native frames are 16×16 pixels. A footstep triggers a 0.56-second local reaction on the tiles entered and left; idle wind resumes afterward. Foreground leaves cover boots, never the player's head. Water, flowers, canopy tips, kiosks, fountain ripples and beacon lights animate at restrained rates.

The world uses darker jade vegetation, slate paving, blue-gray water, steel buildings, solar roofs, and cyan/amber details. People retain stronger color contrast for readability.

## World prompt

Original game production sprite atlas, muted dusk retro-futuristic YEAR 3000 town for a top-down 16-bit handheld RPG. Square transparent canvas, EXACT 4x4 equal-cell grid, NO visible divider lines. Coarse clean pixel art originally drawn on 32x32 or64x64 grids, crisp nearest-neighbor edges, simple 4-6 color clusters per asset, dark blue-gray outlines, NO gradients, bloom, shadows outside sprites, no realism. Restrained palette: dark evergreen foliage #32645d, muted sage #78a783, slate steel #414f68, blue gray #78869c, creamgray #b8bbae, subtle cyan emissive strips #65c6c9, small amber lamps. Darker than bright lime handheld art, but readable. Same topdown viewpoint and scale for all. Row1: dense round layered tree dark jade canopy; pine dark jade; gray cliff rock with moss; low dense broadleaf tall-grass clump like FireRed grass NOT long spiky blades. Row2 FOUR complete 4x4-tile buildings with broad roofs and visible front wall: cozy future home with slate solar roof and small antenna; medical station with muted burgundy roof and small plus; supply shop with teal panel roof; research hall with violet roof. All buildings occupy entire cell width and height with 5% padding. IMPORTANT for row2: NO DOORS anywhere, leave the bottom middle front wall plain solid dark steel, no windows in lower center half; game will overlay a precisely aligned animated sliding doorway there. Windows only at left and right edges. Rooftop solar panels, vents and tiny antennae distinguish future architecture but silhouettes remain compact village houses, not skyscrapers. Row3: small holographic information kiosk on pedestal; a planter of muted purple and amber flowers; circular cyan energy fountain; gray metal cargo crate. Row4: short dark steel rail fence; metal dock platform; small rooftop turbine on mast; compact whitegray lighthouse with cyan beacon and red-brown bands. No humans, no creatures, no text, no lettering except clinic plus. Transparent alpha around assets, not white background.

## Motion prompt

Game-ready animation sprite atlas. EXACT 4x4 equal square cells on a square transparent canvas, NO grid lines or text. Each cell represents a 16x16 pixel sprite enlarged with nearest-neighbor. Original handheld RPG art with dark bluegreen outlines and muted jade green leaves, sage highlights, no bright lime, no gradients or illustration shading. All sprites centered with identical scale and identical bottom baseline across each row. Row1 is FOUR consecutive frames of the SAME low dense broad-leaf tall grass tuft gently swaying: neutral, tips bend left by one native pixel, neutral, tips bend right by one pixel. Grass should resemble a compact cluster of layered oval-pointed leaves with a dark center, NOT long thin reeds, not a bush ball. Bottom roots stay fixed. Row2 same grass tuft FOUR frames reacting to a person's footstep: leaves spread outward slightly, further outward with center opened, rebound inward, return neutral. Same footprint and baseline; no person. Row3 FOUR frames of a small cyan water ripple ring on transparent background: small ring, wider ring, broken wide ring, faint fragments; pixelated rings, no glow blur. Row4 FOUR frames of the SAME small purple and amber flower cluster swaying: neutral, tips left, neutral, tips right, roots fixed. Strictly aligned equal-sized cells; no captions, no background, no divider lines, no extra graphics. This is a practical animated tile sheet, not a concept image.
