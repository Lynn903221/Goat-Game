# Area 2 texture and visual-art handoff

## Upstream art sources · 2026-12-14

Open `Assets/Area02ArtPreview/Area02_ArtPreview.unity` to inspect the existing waterfall pass. The three campaign rooms still use their own art. For preview work, edit the guarded `Assets/Area02ArtPreview/Generated/Room05_Overlay.prefab`, `Room06_Overlay.prefab` and `Room08_Overlay.prefab` with their original transforms. Preserve manual edits and keep the Area 3 preview independent. Use F8 for the original comparison, Home for the overview, End to follow the player and G for the tile grid.

Match the revised water in `Assets/Area02ArtPreview/WaterRevision/`. At 32 pixels per unit, keep the top 0.25-unit visible water strip aligned on its 1-unit transparent canvas. Use four surface variants with four frames each, eight interior tiles and point sampling. Keep the existing horizontal span and waterline. Extend the fill to y = −19, −18 and −17 respectively. Connect all 18 background drops (4, 4 and 10) to the receiving waterline with curved lips and foam. These are visual depths only. See `Docs/Codex/AREA02_ART_PREVIEW.md` and `Docs/Codex/AREA02_WATER_REVISION.md` before editing.

Consult `AssetPacks/CompleteArt_20261214/README.md` and `SHA256SUMS.txt` for the archived source packs and revisions. Inspect individual files outside Unity. Import only needed art after checking existing references and GUIDs. Keep archived projects, historical scripts and duplicate metadata outside `Assets/`.

## Purpose and editing contract

This is an AI-readable art brief for the existing Waterfall campaign rooms. The room geometry, physics, interactions, routes, and object positions are already authored. Treat the saved scenes as the final source of truth and the builders as regeneration references. Change renderers, sprite assignments, tilemaps, materials, and non-colliding decorative children only.

Do not move or resize scene roots, colliders, platforms, pressure plates, moving-platform paths, water volumes, crate systems, whirlpools, checkpoints, lifts, camera limits, or exit triggers. Do not change component references, scene names, object names used by scripts, sorting layers that control mechanics, or replay participation. Do not rebuild a room unless explicitly asked; the saved scene may contain corrections newer than its builder. If a texture does not fit the existing geometry, report the mismatch instead of changing gameplay.

Official Area 2 scenes:
- `Assets/_OneMoreTime/Scenes/Main_Room05.unity` — Area 2, room 1; recording/replay pickup and broken bridge.
- `Assets/_OneMoreTime/Scenes/Main_Room06.unity` — Area 2, room 2; broken bridges and the broad stepped river.
- `Assets/_OneMoreTime/Scenes/Main_Room08.unity` — Area 2, room 3; diagonal river ascent and the Grand Waterfall cave exit.

Useful builder references:
- `Assets/_OneMoreTime/Editor/RoomFourBuilder.cs` and `RoomFourUpdate.cs` (Room 05)
- `Assets/_OneMoreTime/Editor/RoomFiveLayout.cs` (Room 06)
- `Assets/_OneMoreTime/Editor/RoomEightLayout.cs` and `RoomEightScenery.cs` (Room 08)
- `Assets/_OneMoreTime/Editor/BridgeScaffoldBuilder.cs` (Room 05/06 beam supports)

## Shared art direction and technical rules

The chapter theme is **The Forest and The Grand Waterfall**: rich forest greens, clear blue-green water, weathered warm wood, mossy stone, and soft waterfall mist. Match the current goat and other game sprites in pixel density, outline weight, palette, and contrast. Keep the result tile-based where practical. Do not use the Area 5 tundra/sakura filter look; Area 2 has no era-filter landscape swap.

When available, use the optional waterfall tile module at `Assets/GoatTerrainModules/Current/Waterfall/PNG/`. If this module is absent, retain the existing WorldOne water sprites and shaders listed below. The module sprites are imported at **32 pixels per unit** with Point filtering. Preserve that pixel scale and use integer/native sizing where possible. Existing game art in `Assets/_OneMoreTime/Generated/WorldOne/` has its own established scale and material/shader setup; keep each existing asset at its authored PPU and do not stretch one family to imitate another. New tile sprites must align to the source grid and match it in visible pixel size.

Useful existing tile families include:
- Ground: `GroundFill.png`; `PlatformLeft.png`, `PlatformMiddle.png`, `PlatformRight.png`.
- River animation: `River_*Calm0..3.png` and `River_*Rapid0..3.png`, plus matching `Bank` tiles.
- Water channels and transitions: `River_ChannelHorizontal*`, `River_ChannelVertical*`, `River_EndToEast*`, `River_EndToWest*`, `River_EndToNorth*`, `River_EndToSouth*`, and `River_Outer*` corner sets.
- Existing project animation: `RiverSurface*.asset`, `WaterfallLip*.asset`, `WaterfallBody*.asset`, `WaterfallSplash*.asset`, and `SidewaysWaterfall*.asset` under `Assets/_OneMoreTime/Generated/WorldOne/`.

Animated frames belonging to one tile family must retain the same dimensions, pivot, alpha boundary, palette, and pixel alignment. Select one coherent calm/rapid family for each connected flow; order frames as authored and check the final-to-first transition for a visible jump. Do not mix the module's river animation with unrelated waterfall frames. Water art is visual only: never add collision to a river, stream, waterfall, foam, or spray.

### Waterfall sources and checkpoint alignment

Keep the water attached to the upper bank across all animation frames. Overlap the transparent crest with the lip and place wet stone or foliage in front of the outer corners. Keep the center of the stream unobstructed. For a basin landing, keep foam at the waterline and `WaterFeature.fallFade` at zero. The free-falling spring in Area 5-3 uses a fading tail because it has no pool. That treatment does not apply to the Grand Waterfall.

Align each statue base with the actual checkpoint height. The goat must reach that elevation to save. Keep the feet of the travelling statue aligned with its moving deck throughout the ascent, including after a reset.

### Tile assembly and readability

- Build long terrain from left/end, repeatable middle, right/end, and appropriate corner pieces. Fill the full solid body behind every top cap; no background-colored seams may show when the camera moves.
- Use inner/outer corners and end pieces where banks change height. Connect each falling stream from the upper lip to the lower pool so water does not appear from nowhere.
- Thin ledges/platforms get a narrow top and visible underside only. Do not paint a thin platform as a full-height block.
- A visually dark/background version must remain visibly behind and less contrasted than a playable deck. It must not read as a walkable route.
- Keep bridge deck tops and actual collider tops visually aligned. Supports, rails, decorative ropes, and water never add collision.
- Props and particles stay clear of the goat, platform tops, exit sign, pressure plates, counters, and hazards.
- Prefer tiled/sliced art over non-uniformly stretching detailed pixel sprites. Extend textures beyond the camera crop when necessary to hide edge gaps.

## Room 05 — Recording pickup and broken bridge

The scene is a short forest river crossing that introduces the recording/replay ability. Use the existing scene geometry and pickup placement; do not add another route, bridge, or ability tutorial object.

| Existing feature | Art treatment |
|---|---|
| Ground banks and raised ledges | Match the existing grassy dirt terrain: crisp green turf cap, earthy tiled fill, clean end/corner pieces. Keep all caps aligned to their current collider tops. |
| Breakable bridge near x=19.5, deck top y=4 | Make the intact suspension bridge read as old timber, with plank deck and restrained rope/beam details. Keep its four existing breakaway segments visible as authored. After break, the pieces should read as separated timber, not a continuous usable bridge. Preserve its existing collider/break behavior. |
| Record/replay pickup at the bridge | Keep the relic as the focal point, readable against the tree/river background. Do not resize or relocate it. Avoid bright effects crossing the pickup silhouette. |
| Water pits/channels | Existing water surfaces are at y=0, y=2, and y=4 across their authored spans. Use animated surface tiles and darken/deepen the body below the surface. The small waterfall near the upper channel should visually connect the two water levels. |
| Floating crates | Use the existing crate sprite/prefab style. They are moving platform objects with their current one-way collision and rewind behavior. Keep art centered on their existing object roots. |
| Existing grass/wood footholds | Distinguish grassy ledge caps from the narrow wooden traversal platform. Do not add decorative top surfaces that suggest extra footholds. |

Room 05 does not switch between present and past landscapes. The bridge's broken/intact states are its existing gameplay states, not an era-filter effect.

## Room 06 — Broken Bridges and broad river bend

This scene follows the wide U-shaped river route from a high western bank, down through several drops, across a broad lower channel, then up to the exit lift. The bridge supports and current bridges are part of the authored layout.

| Existing feature | Art treatment |
|---|---|
| Stepped river | The authored water levels are: western run x=4..26 at y=4; drops through x=26..29 and x=29..33; long lower bend x=33..74 at y=0; rising steps x=74..76 at y=3 and x=76..82 at y=7. Tile water horizontally and vertically with matching corners/lips. Preserve the animated flow and its direction. |
| Waterfall drops | Connect each higher level to the next lower pool with the matching waterfall lip, body, and restrained splash. The river remains a hazard/current, not a walkable ice surface. |
| Red/active bridge spans | Timber suspension-deck artwork with a clearly readable top. These are the existing collidable bridge portions; preserve exact spans. |
| Orange/background bridge spans | Dark, weathered bridge remnants/supports behind the route. In this room orange marks decorative background bridge art; it is **not** an era marker and these spans must not appear usable or gain collision. |
| Bridge supports | Continue the existing scaffold style using sturdy vertical posts plus horizontal crosspieces, like the reference. Make the horizontal and vertical members join cleanly across repeated spans; avoid a support pattern that restarts every tile and creates broken-looking loops. Supports extend down from bridges as already authored and remain non-colliding, behind the route. |
| Grass islands and checkpoint island | Use a bright grass top and tiled dirt body. Where decorative dirt pillars extend toward/below the river, use the darker background treatment and no collision. Keep the central goat statue/checkpoint visible. |
| Pressure plate and powered shuttle | Give the plate and narrow moving deck distinct silhouettes. Keep the existing 7-unit horizontal shuttle path and decorative rail. No new beams, plates, or stepping platforms. |
| Floating crates and whirlpool | Crates spawn into the lower river, move at the authored 2.5 units/second, and spawn every 5 seconds. Keep only the existing functional whirlpool at x≈60. At the drain, crates visibly sink beneath the waterline and disappear; do not leave them floating or add decorative whirlpools elsewhere. |
| Exit lift | Preserve the upward lift at the east bank; use matching wood/stone accents and keep its landing/cabin art readable against the river background. |

## Room 08 — Diagonal ascent, Grand Waterfall, and cave transition

The finale is a long diagonal climb along an ascending series of water steps. The route ends at a cave behind a giant foreground waterfall, signaling transition to a new area. Keep the ground line at the cave mouth unambiguous.

| Existing feature | Art treatment |
|---|---|
| Entry from below | The goat arrives by jumping up from below onto the small starting ledge. Do not add a bridge across the opening. At the beginning, distinguish the red flow-direction/whirlpool marks from the actual red bridge spans. The real lower red bridge around x=19.7..24.7 remains; the arrow/drain cue is not another bridge. |
| Ascending river steps | There are many short water shelves rising diagonally from the lower left toward the upper right. Use consistent tile borders, visible water depth, and connected vertical falls between shelf heights. Keep the two actual crate streams and their water surfaces readable. |
| Crates and drains | Existing crates move left at 2 units/second and spawn every 6 seconds. Each crate sinks below the waterline at its existing whirlpool/drain and disappears. Do not draw the crate above the surface once it is sinking. |
| Small platforms and grass shelves | Preserve the existing wood and grass platform silhouettes and their spacing. Grass surfaces have their own cap and earthy fill; wooden ledges use plank tops and a restrained underside. Do not add extra platforms. |
| Six-second loop platforms | These are moving platform decks following authored paths. Keep deck art centered on the platform root; any path guide is faint background decoration and must not look like a collision surface. |
| Two-plate statue carrier | Preserve both plates, the existing one-way moving deck, travelling goat statue, and its 10-second ascent. Keep the platform counter visible: white for 0/2 and 1/2; green for 2/2. Do not add controls or alter the path. |
| Bridge timber and scaffold | Keep the real red bridge spans visually distinct from orange background remnants. Add a consistent grid of vertical beams and horizontal crosspieces extending down from each authored bridge span; beams are decorative and must not create collision. |
| Grand Waterfall | Use a layered, broad falls curtain with a clear source at the top. The source must visibly connect to the river above the cliff lip; the water body continues without gaps to the basin, with impact foam/mist at the bottom. Keep animation pixel-aligned and loopable. The foreground layer should feel large and close, while the darker depth layer gives scale behind it. Do not make the falls look like a free-floating rectangle or let its edge expose a thin gap at the screen border. |
| Cave behind the falls | The cave is on the east/right side beyond the waterfall. Use darker rock framing, a recessed mouth, and a continuous visible floor at the existing collider top. The floor must read clearly as the path into the cave and must not imply additional steps. Keep cave depth behind the foreground water. The wooden exit sign is on the ground behind the giant waterfall to point the player into the cave; preserve its placement and leave enough contrast/visibility to recognize its arrow through/around the water. |

## Art handoff checklist

1. Open each saved scene first; use actual renderers, hierarchy, colliders, and object transforms rather than sketch coordinates alone.
2. Confirm each object’s intended category before texturing: solid terrain, thin one-way platform, animated water, non-colliding background bridge, non-colliding beam, moving deck, checkpoint, waterfall foreground, or cave background.
3. Apply the existing Waterfall module and WorldOne generated art at their authored scales. Keep animation frame dimensions/pivots consistent and test tile joins visually without altering mechanism timing.
4. Keep all gameplay object names, colliders, layers, paths, plate links, rewind/replay components, crate sink behavior, and scene transitions intact.
5. Inspect the full route and both screen edges for seams, false walkable surfaces, obscured counters/signs, and a waterfall source that does not connect to its top river.
6. If an art request cannot be satisfied without changing geometry or gameplay, leave the scene unchanged and report the exact object and requested adjustment.

## Explicit non-goals

No new level geometry, colliders, puzzle mechanics, era-filter behavior, extra whirlpools, platforms, route hints, new exit trigger, or changes to the story/room order. This pass only supplies or integrates art for the existing Area 2 layouts.
