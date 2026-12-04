# Art generation

Created with the built-in image-generation tool for this project. No Pokémon character or map assets are included. Creature art was not generated in this milestone.

Outputs:
- `Assets/Resources/Art/WorldAtlas.png`: 4×4 atlas, indexed left-to-right, top-to-bottom: leafy tree, pine, boulder, grass; cottage, clinic, shop, civic hall; sign, flowers, fountain, barrel; fence, dock, windmill, lighthouse.
- `Assets/Resources/Art/PeopleAtlas.png`: 4×4 atlas. First two rows: traveler south/north/west/east, idle then alternate walk pose. Last two rows: gardener, elder, shopkeeper, hiker, sailor, nurse, quarry worker, scholar.

## World prompt

Create a production game sprite atlas for an original 1990s handheld top-down RPG. Square 1024x1024 image, EXACTLY 4 columns by 4 rows, each cell exactly 256x256 with no gutters or borders. Each isolated asset centered in its cell. Transparent background. Sharp chunky pixel art, four shades ONLY: cream #e0efb1, sage #91ae69, forest #47664a, near black #20382f. Consistent top-down three-quarter Game Boy perspective. Row 1 cells left to right: round leafy tree, tall pine tree, gray layered boulder, cluster of tall grass. Row 2: cottage with pitched tiled roof front door and two windows, larger healing clinic with plus symbol on roof, town shop with striped awning, large stone civic hall with columns. Buildings occupy whole cell, front at bottom, each single intact building. Row 3: wooden signpost, square flower bed, small stone fountain, wooden barrel. Row 4: short wooden fence horizontal, wooden dock platform, windmill with visible blades and stone base, lighthouse with striped tower. No text or letters except clinic plus, no creatures, no characters, no watermark. Clean reusable game assets, not a scene.

## Human prompt

Production sprite sheet for original Game Boy inspired top-down RPG. Transparent square canvas. EXACT 4x4 grid of equal cells with ample transparent padding around every sprite and absolutely no overlap. 16 human sprites total. Each figure occupies central 60% of cell width and 80% height, identical scale. Chunky low-resolution pixel art, only cream #e0efb1 sage #91ae69 forest #47664a and ink #20382f. Row 1 same young traveler wearing short brim cap, vest and backpack, in four views: front facing south, back facing north, left facing west, right facing east. Row 2 same four directions for traveler walking with alternate foot extended (clear walk cycle variation). Row 3 four distinct front-facing village NPCs: gardener with straw hat, elderly woman, shopkeeper with apron, hiker with backpack. Row 4 four distinct front-facing NPCs: sailor, nurse, quarry worker with helmet, scholar wearing spectacles. Authentic readable 16x24 pixel silhouette style enlarged nearest-neighbor, simple faces, no shading gradients, no labels, no text, no creatures, no shadows outside sprite. Strict aligned grid.

The generated output is not guaranteed to obey the requested four-color constraint or native sprite dimensions exactly. Original generated PNGs are preserved; Unity samples each equal atlas cell with point filtering.
