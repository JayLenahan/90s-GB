# Interior furniture

Generated with the built-in image-generation tool in transparent-background mode, then imported as standalone point-filtered Unity sprites. No API/CLI fallback was used.

Source: `Assets/Resources/Art/InteriorFurniture.png`.
Usable sprites: `Assets/Art/Sprites/Furniture_00.png` through `Furniture_15.png`.
Placed assets: `Assets/Prefabs/Furniture_0.prefab` through `Furniture_15.prefab`.

Prompt:

> Original game-ready FURNITURE sprite atlas for a top-down handheld-style science fiction village RPG, year 3000 but cozy inhabited interiors. EXACT 4 by 4 equal square cells, isolated objects centered, real transparent background, NO grid lines or text. Coarse crisp pixel art with flat color clusters, near-black blue-gray outlines, no antialiasing, no painterly gradients. Consistent top-down three-quarter perspective matching classic 16-bit RPG interior furniture. Muted palette: slate steel, dusty burgundy, sage, warm wood-brown, cream fabric, small cyan and amber displays. All furniture should look drawn at 32x32 native pixels. Row1 left-to-right: single bed with mauve blanket and white pillow; compact kitchen cabinet with sink and induction cooker; two-seat sofa with teal cushions; round dining table with two place settings. Row2: clinic treatment bed with cyan mattress and small bedside monitor; glass medical supply cabinet; reception counter with terminal (horizontal rectangle, no person); privacy screen partition. Row3: stocked shop shelving with recognizable bottles and boxes; waist-high glass display counter; wall refrigerator with blue glass door; two stacked metallic cargo boxes. Row4: researcher desk with computer and books; tall bookcase; metal workbench with tools and small machine; pair of upright gray lockers. No flowers, no plants, no people, no creatures. Every item fully inside its own cell with padding, no overlaps, no floors or walls, no drop shadows outside objects. Distinct silhouettes, usable game props.

The fifteen interiors are separately saved scenes with their own furnishing arrangements. The one-time conversion utility is not included in the project; edit the imported assets, prefab instances, and Tilemaps directly in Unity.
