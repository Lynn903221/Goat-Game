# Area 5 texture and visual-art handoff (5-1 to 5-3)

## Upstream art sources · 2026-12-14

Consult `AssetPacks/CompleteArt_20261214/README.md` and `SHA256SUMS.txt` for the archived source packs and revisions. Inspect individual files outside Unity. Import only needed art after checking existing references and GUIDs. Keep archived projects, historical scripts and duplicate metadata outside `Assets/`.

## Purpose and editing contract

This document is for an AI art/Unity agent texturing the existing Area 5 layouts. The geometry, colliders, gameplay, object locations, and era logic already exist. Treat the saved scenes and builders as authoritative. Change rendering/art only: do not move objects, resize colliders, change `RoomPlatform`, pressure plates, wind fields, death zones, camera limits, era groups, rewind flags, or transition triggers. Preserve prefab/component references and hierarchy names used by scripts. If the art requires a geometry change, stop and report it instead of silently changing the layout.

Unity world units: one sketch grid interval equals one unit. Main game pixel art is point-filtered; texture tiles in the Sakura module use 32 pixels per unit. Avoid smoothing, arbitrary non-uniform scaling of pixel tiles, gaps, seams, and texture stretching. Use left/end, middle/repeating, and right/end variants where provided. Tile fill must extend under top caps and behind seams, so no background-colored slivers show when the camera moves. Do not cover triggers or collision edges with visually misleading tops.

Scenes: `Assets/_OneMoreTime/Scenes/Campaign/Area05_Room01.unity`, `Area05_Room02.unity`, `Area05_Room03.unity`; 5-3 ending transition continues to `Area05_SummitEnding.unity`. Builders are `Assets/_OneMoreTime/Editor/AreaFiveBuilder.cs`, `AreaFiveTwoBuilder.cs`, `AreaFiveThreeBuilder.cs`, `AreaFiveThreeUpperBuilder.cs`, and targeted fixes in `AreaFiveThreeFixes.cs`. The 5-3 scene contains user corrections applied after its original builder; inspect the saved scene before any regeneration.

## Shared art direction and era rules

Area 5 contrasts the present: cold tundra, snow, ice, blue-gray light; and the past: warm sakura forest, wood, flowing water, orange sunset light. In 5-1 through 5-3, the filter swaps both scenery and backgrounds. Keep silhouettes and composition consistent between eras so a changed material does not imply a changed collision unless the existing era logic already changes it. Background-only scenery is non-solid and visually darker/lower contrast. Solid terrain should read clearly against the background. Preserve the existing pastel sky transition colors unless asked to redesign them.

Era membership comes from `ChapterEraGroup`, `TundraLandscape.presentArt/pastArt`, and explicit water/ice mechanisms. Preserve all memberships and hidden/disabled behavior. Past objects shown as remnants in the present are deliberately dim, translucent, and behind current geometry; retain their lower sorting. Do not accidentally make a non-colliding past remnant look like a usable present platform.

## Tile construction rules

- Snow and sakura grass banks: use matching left cap, repeatable middle cap, right cap, and fill below. Current source set: `Assets/GoatTerrainModules/Current/Sakura/Snow/PNG/{SnowLeft,SnowMiddle,SnowRight,SnowFill}.png` and `.../Spring/PNG/{GrassLeft,GrassMiddle,GrassRight,GrassFill}.png`. Tile horizontal cap only across its actual ledge width; fill the vertical dirt/snow body behind it. Maintain a continuous top line over joins.
- Thin platforms are not terrain blocks. Give them a narrow top strip and small readable side/underside; do not draw a full-height column unless the named object is a bank or wall. The collider top is the exact walkable edge.
- Solid ice blocks/walls use a distinct icy block face, bevel/highlight and cold shadow; tile edges so adjacent blocks do not show seams. Do not use grassy caps on ice.
- Wood platforms use weathered brown plank tops, visible grain and restrained supports. Past wood is active only where its `ChapterEraGroup` says past. Decorative beams/scaffolding are background-only unless a collider already exists.
- Flowing water uses the existing animated water assets/components and must tile/loop without frame discontinuity. Frozen counterpart is a solid ice surface/block only where a collider already exists. Never add collider to water visuals or a non-solid waterfall visual.
- Keep moving-platform art centered on its existing root so artwork follows the existing path. Do not bake a path into the sprite.

## 5-1 — A Warm Memory

Scene width 100 units. Present is snow/tundra; past is warm sakura forest. Retain all gameplay systems and the E pickup of the Past Lens at the buried glimmer around `(20,-6)`.

| Existing feature | Art instruction |
|---|---|
| Entry, buried-lens shelf, first-tree bank, wind-checkpoint bank, exit bank | Present snow cap and compacted snow fill; past matching grass/earth cap and soil fill. Preserve exact tops and bank silhouette. |
| Broken bridge from x=10 to 47 at y=0 | **Past only, usable in past.** Reconstruct as continuous wooden bridge deck with rope/beam supports. In present it is a broken, unusable remnant: keep its existing dim/background appearance. Existing broken planks/posts in present are decorative and must not become platforms. |
| Small return foothold x=10..11.2, top -1.25 | Wood platform in the present/shared arrangement as currently authored. Do not widen it. |
| Two sakura trees near `(61,0)` and `(74,8)` | Present: bare/frosted tree silhouette. Past: low-poly sakura canopy and warm bark. Preserve branch colliders and era-specific ledges. |
| Past tree branches around first tree and upper tree | Wood plank platforms, past-only; avoid painting branches as solid if no collider. |
| Filter item, snow mound, glimmer | Preserve item size, interaction point and glimmer. Snow mound stays present-side. Lens sprite remains legible against both backgrounds. |
| Wind region x≥67 through exit | Show a rightward gust in the present for a 9-unit jump at full strength. Keep the past calm; see wind cue standard below. Snow/particle art is present-only where configured. |

## 5-2 — Frozen Dam

Scene width 126 units. Past is flowing river and old stonework; present freezes the river. Wind changes by era in the right-hand region. The dam control plate exists **only in the past** and selects A while pressed, B when released. Its hidden causal action still works through replay.

| Existing feature | Art instruction |
|---|---|
| Entry, river island, dam-approach bank, far bank, wind tower, exit bank | Present snow/ice cap and snow fill; past grass/earth cap and soil fill, aligned at same collider tops. |
| Lower/upper river, island outflow, rising river | Past animated water, with flowing direction/animation from the existing `WaterCurrent2D` and water feature. Present is the existing solid frozen river surface/block. Keep water visuals behind the foreground route where authored. |
| Ancient stone dam deck, x=52..72, top≈5.65 | Past-only old stone bridge/dam. Tile as jointed stone, not wood. Preserve its one continuous deck and existing supports/joints. |
| Four vertical A/B outlets, centers x=56,60,64,68 | Past: animated water columns behind the climb; present: matching solid ice pillars, 1.5 units wide. Alternating A/B activation is already implemented. Texture the entire visible column without obscuring adjacent ledges. Preserve counter labels and their readability. |
| Past stone wall at x≈72 | Large solid old masonry wall and camera barrier. Extend texture to its existing collider bounds; do not imply passable gaps. |
| Present foothold and ice blocks 1–4 on right route | **Solid present ice blocks**, not thin one-way platforms. Maintain their exact block bounds and separate silhouettes. |
| Mist zone around x=92..119 | Present-only mist using the existing flash-clearing system. Keep the mist edges readable. Only 5-3 has a permanent circular refuge. Keep platforms and hazards legible. |
| Wind from x≈92 in present / x≈78 in past | Until x=119, present wind blows left and past wind blows right. Rightward jump targets at full strength are 1 and 6 units respectively. |

## 5-3 — The Windward Ascent (lower and upper halves)

Full room is a vertical climb. Present tundra has ice, snow, downdrafts, mist and a frozen waterfall. Past has sakura/wood, updrafts, flowing water and the past-only plates/ledges. Checkpoints/statues remain in their authored positions. A cloud transition leads to the separate summit-ending scene.

### Lower half, sketch markers *1–*11

| Marker/object | Required visual and material treatment |
|---|---|
| *1 first pressure plate and 4-second approach platform | Small plate and thin moving **platform**, in the configured present/shared era. Platform goes right only while held; returns on release. Draw as compact ice or neutral mechanical platform, not an extended terrain block. |
| *2 tall ice wall | Present solid ice wall from its existing x≈20.6 boundary down to y=-30. Its top matches the authored top; show the full wall continuing below camera. No grass/soil texture. |
| *3 past updraft | Show air rising over the wooden landing near x=22–27. The target jump height is 5 units. Leave the tower-side steps readable. |
| *4 mushrooms | Two spring caps at x=37.4 and 42.3, y=3. Keep the contact surface at the crown. A bounce rises 7 units and retains sideways momentum. |
| *5 mist and footholds | Present-only solid ice blocks. Left edges 55.8, 69.2 and 76.9. Widths 6, 2 and 2.4. All are 1.6 units thick. Preserve the clear circle centered at (66.7,17.5), radius 3.2. Show leftward wind even when Photoflash clears the mist. |
| *6 vertical shuttle | Holding the plate at (85.4,22.5) runs the five-second cycle. Keep the thin wooden deck 2.4 units wide, with 6.2 units of vertical travel. |
| *7 diagonal shuttle | Holding the plate at (75.4,41.2) runs a four-second cycle. The 1.8-unit wooden deck moves from (71.2, top 40.3) toward (62.8, top 44.9). Ice stops the moving deck. Keep the landing edge clear. |
| *8 spring and valve | Follow the state table below. The waterfall itself closes the shaft in the present. Keep the square step distinct from the ice column. |
| *9 present downdraft | Target jump height 1.6 units. After shutoff the final jump from the square to the statue is sheltered. Leave the pocket x=59–64, y=45.7–48.4 calm in that state. |
| *10 stronger present downdraft | Target jump height 0.8 units. Use denser, faster downward streaks than in *9. |
| *11 alternating climb | Past ledges are **wooden thin one-way platforms**. Present ledges are **icy thin one-way platforms**, designed like the old wooden platforms in collision/deck proportions (0.18-unit collision depth), with pale blue ice surface and icy rim. They are not 0.8-unit solid ice blocks. Keep present ledges at saved tops (60.8 and 69.8) and widths (1.2 and 1.0). Past ledge 1 was raised by 1 unit (top 58.3). |

### 5-3 marker 8 — spring, valve and checkpoint

The moving platform arrives from the right. Preserve the visual connection between the stream bed and the curtain even on the least opaque animation frame. Use the following four states to check the shot.

| Era and valve | What must be visible |
|---|---|
| Present, flowing | A solid frozen waterfall spans x=61–64, y=34.2–48.2. It fills the break in the ridge and blocks the shuttle. Hide the past shelf, plate and spring. |
| Past, flowing | Passable water pours out of the dark opening beneath the statue. Keep the brass plate and amber diamond readable in front of it. The shelf is 1.2 units wide at (61.85, top 45.8). The rock bed above is solid. |
| Past, shut off | Hide the water, retain the damp recess, stone bed, vines, shelf and green indicator. The valve stays off after release until retry or rewind restores a different state. |
| Present, shut off | The curtain, old stream bed and ice column are gone. The solid square at x=61.3–62.4, top 45.8, supports the goat. Preserve clear space above it to the one-way checkpoint shelf at y=48.2. Never add a gate or overhead ice beam. |

- Source hierarchy under terrain is `Valve spillway/Past stream bed/Rock spring`. Keep its wet rock and recessed shadow after shutoff. The `Past controlled waterfall` root switches separately. The fall starts at (61,34.2) with visual size 3 × 13.62. Its crest overlaps the stone bed to hide the transparent margin. Keep the opening behind the water and the side rocks in front. The authored sorting orders are 1, 2 and 3 respectively.
- Preserve the existing `RockOverhang`, `WetStoneStack` and two `HangingVine` sprites. The free end breaks into fading strands over 3.8 units. Avoid a horizontal splash in open air. Leave `fallFade` at zero for ordinary pool impacts.
- See `DressSpring` in `AreaFiveThreeBuilder.cs`, `Runtime/WorldOne/WaterFeature.cs` and `Shaders/WaterFeature.shader` under `Assets/_OneMoreTime/`. Check the recorded-era view inside a replay aura and ordinary filter swaps. Do not add collision to art.
- Keep statue bases flush with the actual save surface. The goat's feet must reach base height. Never lower the statue to make activation easier.
- Reference PNGs in `Docs/Codex/Evidence/Area5/` use the same wider camera framing. Compare `frozen.png`, `past.png`, `dry.png` and `open.png` in that order. Use them for composition, not collision measurements.

### Upper half, sketch markers *12–*23

| Marker/object | Required visual and material treatment |
|---|---|
| *12 spike-lined ground/walls | Keep the visible steel spike sprite runs and hazard shapes aligned to existing `CaveHazard` transforms. Do not cover spike tips with terrain caps or low contrast snow. Spike chunks raised per latest correction; preserve collider/art alignment. |
| *13 floating spike chunk | Raised by 4 units after the correction; lower route beneath should remain visibly passable. It must visually block jumping over its top. Keep all faces and spikes coherent, not a floating bare collider. |
| *13 three solid ice blocks | Base top 75.1, then two half-unit blocks with tops 78.5 and 82. All span x=73.2–75.2. Keep the gaps open. |
| *14 wind zones | Present wind blows left, limiting a rightward jump to 1 unit. Past wind blows down, limiting jump height to 2 units. |
| *15 wooden arrow signs | Use existing wooden sign sprites/prefabs, face their arrows along the route. |
| *16 reverse wind section | Wind blows right in the present and equally strongly left in the past. The two past wooden crossings have tops at 101 and 100. |
| *15 hollow and signs | The wall cascade runs down to y=88, turns left, then spills into the full basin x=83.2–93.2, y=83–86. Use flowing water in the past and continuous solid ice in the present. Keep the left arrow and both right arrows above the scenery. |
| *17–20 green platforms | All five green tops including the cascade lip are thin one-way ice decks in the present. Leave their undersides open. Show progressively stronger present downdrafts at *18, *19 and *20 with jump heights of 2, 1.6 and 0.8 units. Preserve the past waterfall. Keep the long approach at y=97.3 clear of spikes. |
| *21 updraft | Past updraft for a 20-unit jump with upward streaks and swirling pink petals leading into the clouds. Keep the launch rim visible. |
| *22 cloud transition | Extend the thick cloud bank beyond the top of the screen. Keep the transition volume clear of solid surfaces. |
| *23 final past scene | Summit ending scene is permanently past: J-shaped landing, giant sakura tree, cliff, sunset. Final platform/ground uses spring grass/soil tiles; tree is dominant and background mountain silhouettes remain behind it. The photo ending/camera path is existing gameplay. |

Additional correction history for *13: the suspended spiked wedge itself and attached spike strips were raised by 4 units (wedge bottom y=81, top y=88). The two higher ice blocks have increased vertical spacing by 1 unit per gap: lower remains, middle +1, upper +2, each upper block remains 0.5 units thick. Keep saved scene positions; do not infer dimensions from the original sketch after this correction.

### Wind visual cue standard (all 5-1 to 5-3)

Wind direction and strength must be easy to read at a glance. Use repeated lightweight particles, short streaks, drifting snow/petals, or small directional ribbons whose motion visibly travels in the force direction. Add a clear arrow or tapered streak at zone entrances where background detail could obscure particles. Use more/faster/longer streaks for stronger wind and fewer/slower/shorter streaks for weak wind; keep color distinct from both snow and sakura foliage. For opposite eras, cues must reverse direction when the filter switches. Do not draw hard borders around wind fields, imply collision, or obscure the goat, platform tops, signs, and hazards. Vertical wind acts immediately. Horizontal wind ramps up over 0.5 seconds. Match particle acceleration to those timings. Ground drift is intentionally very slight; do not visualize it as a strong shove.

## Texture and integration checklist for the art agent

1. Inspect the saved scene and use collider bounds as the source of truth. This handoff summarizes known placements but does not replace inspection of current transforms.
2. Map materials by semantic object name and era. In particular, distinguish `Present ledge 1/2` (thin one-way ice platforms) from `Mist ice`, `Present ice blocks`, `frozen waterfall`, `ice wall`, and `frozen river` (solid blocks/surfaces).
3. Use existing tile families from `GoatTerrainModules/Current/Sakura` for snow/grass banks and the current water animation assets for rivers/waterfalls. Keep any new art within existing palette and pixel scale.
4. Tile ends and fill to avoid seams at all camera positions. Test repeated joins, vertical edges, step corners and era toggles. Ensure background versions are darker and behind active playable terrain.
5. Keep current colliders, one-way platform components, hazard transforms, physics layers, camera limits, wind fields and object names intact. Decoration has no collider unless one already exists.
6. Preserve moving platform roots, animation scripts, sorting relationships and `ChapterEraGroup` appearance capture. After changing sprite children, refresh serialized artwork arrays only if required to keep the same era behavior.
7. Check 5-1, 5-2, both halves of 5-3 and summit ending in both eras where applicable. Verify no visible tile gaps, false walkable-looking surfaces, unreadable wind direction, or spikes hidden by texture.

## Current visual asset locations

- Snow/spring tile sets: `Assets/GoatTerrainModules/Current/Sakura/Snow/PNG/` and `.../Spring/PNG/`.
- Existing spike visual source sprite asset: `Assets/_OneMoreTime/Generated/SteelSpike.asset` (the PNG itself is imported as a texture; use the generated Sprite asset).
- Water prefab/features: `Assets/_OneMoreTime/Editor/ChapterOneExpansionBuilder.cs` helper `Fall(...)`; 5-2 helper `FrozenRiver(...)`; 5-3 river *15 uses `Past river 15` and `Past river 15 wall cascade`.
- Builders are generation references, but the **saved scene is authoritative** for latest manual corrections.

## Unknowns to resolve by scene inspection

Sketches are not pixel-perfect measurements. Where a prop’s exact artwork bounds are unspecified, fit the art to the existing collider and leave the collider untouched. The exact texture assignment for newly designed 5-3 platform art is intentionally left to this texture pass; preserve the material categories and geometry above. The user requested easy-to-read wind direction/strength cues; implementation should choose a legible visual scale using the existing zone strengths without changing them.
