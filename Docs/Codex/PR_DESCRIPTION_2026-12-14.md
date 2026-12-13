# Add Area 5, the summit ending and art handoffs for Areas 2 and 5

## Campaign

- Connect the mansion finale to three Tundra / Sakura Forest rooms and register the separate summit ending in Unity build settings.
- In 5-1, investigate the glimmer in the snow with E. Use the lens to restore the bridge in the past and wind to cross the final gap in the present.
- In 5-2, record a past pressure-plate action. The dam selects A while held and B on release. Its active channels become ice in the present. Use Photoflash to clear mist.
- In 5-3, hold *7 with a memory and ride through the past waterfall. Land on *8 to stop it. Switch back to the present to jump through the cleared shaft. Follow the upper route through the clouds and use the bound shutter key for the final photograph.

## Integration with the original project

- Retain the shared pause screen and music and effects controls. Add Traditional Chinese and English settings, translated guide text and saved keybindings. Some in-world dialogue remains in its original language.
- Keep the cave and mansion puzzle rules. A statue only activates when the goat’s feet reach its base and the room permits saving.
- Group the gallery into General, Areas 1–5 and Others. Tab switches between flight and platforming. F1 opens the searchable inventory.
- Keep the Area 2 and 3 art previews independent of the playable rooms. Preserve upstream materials, metadata and the source archive.

## Review points

- Cross-era recordings operate their own mechanisms. The aura shows the recorded era. Check that the goat can only stand on a replay in the same era.
- Try to activate a checkpoint from below, then reach its base. Check that retries return the goat to the present.
- Compare the spring in the [frozen](Evidence/Area5/frozen.png), [flowing](Evidence/Area5/past.png), [dry](Evidence/Area5/dry.png) and [open](Evidence/Area5/open.png) states. The mossy recess remains after shutoff in the past. Only the free-falling curtain uses the fading tail.

## Art handoffs

[Area 2](AREA_2_TEXTURE_ART_HANDOFF.md) covers bridge construction, water and the cave entrance. [Area 5](AREA_5_TEXTURE_ART_HANDOFF.md) maps the two eras, tile boundaries, wind cues and all 23 climb markers. Unity copies live under `Assets/_OneMoreTime/Art/Area2/` and `Area5/` as `AI_TEXTURE_HANDOFF.md`.

## Validation

Unity 6000.6.0f1 ran the following checks in isolated projects based on `cpcap1214/Goat-Game` at `02af8b31`.

| Check | Result |
| --- | --- |
| Settings and keybindings, Edit Mode | PASS · 7/7 |
| Focused Play Mode selection | PASS · 95/95 |
| Broader Play Mode selection, original main | FAIL · 93/100 |
| Broader Play Mode selection, PR | FAIL · 106/112 |
| Full manual playthrough, Web build and browser | NOT RUN |

The broader PR run includes 12 additional cases. All six failing names also fail on the original branch. The original Shutter replacement test now checks that Shutter preserves a stored replay. Tests that teleport the goat explicitly frame the camera for visibility-dependent rewind. The remote cave gate stores the timer for its pressure plate, so recording that plate also captures the timer.

See [merge checks](Evidence/2026-12-14-merge.md) for test names and commands.
