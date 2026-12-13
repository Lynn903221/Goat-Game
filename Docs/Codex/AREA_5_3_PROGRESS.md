# 5-3 current layout — 2026-12-13

The [Area 5 art handoff](AREA_5_TEXTURE_ART_HANDOFF.md) has the current marker list, dimensions and valve states. The following notes supersede older layout entries.

- *6 is the vertical shuttle. *7 carries the goat through the past waterfall to *8. Its far endpoint is x=62.8 with a deck top of 44.9.
- *8 cuts the stream on contact and stays off until retry or rewind restores an earlier state. The opening in the present is filled by frozen water while the stream runs. The past stone bed above the shelf remains solid. Return to the present after shutoff and jump from the square ice step to the statue.
- The spring stays visible in the past after the water stops. The falling strands fade over 3.8 units. The separate ice gate has been removed.
- Statues require feet at or above the base. Vertical wind is immediate and horizontal wind ramps over 0.5 s. The green shelves at *11 and *17–20 are one-way ice decks.
- Older entries below document the development sequence.

# 2026-12-13 — Nine 5-3 playtest fixes

- Era switching enables the destination geometry, then pushes the goat to the nearest clear position; removed the collision rejection prompt. Recording still locks filter switching.
- Tall ice wall *2 now reaches y=-30, below the room. Era-matched mountain tiles and solid continuation fill the right side beyond camera bounds.
- Vertical mushrooms preserve horizontal momentum. The three *5 ice blocks have twice their previous width and thickness.
- *7 begins one unit farther right (center x=71.2), is 1.8 units wide, and travels toward (62.8,44.5 top). Its movement stops against the present waterfall ice; it resumes when the obstruction is removed. Removed the rectangular upper ice block and shortened *8's valve shelf to 1.2 units, retaining the square destination ice.
- Downward wind targets previously 1 / 0.5 units are now 1.6 / 0.8 units, including upper zones. Other jump targets are unchanged.
- Recording scope is the union of objects visible at any point while recording. Never-seen objects continue during fast rewind and the wait before replay. Pooled floating objects and their spawn clock are scoped independently; shared controllers restore visible child mechanisms without freezing unrelated children. Death/retry still performs its full reset.
- Saved scene: Assets/_OneMoreTime/Scenes/Campaign/Area05_Room03.unity. Targeted regeneration: Tools > One More Time > Apply Area 5 Room 3 Playtest Fixes. Full and upper builders preserve these changes. Start via Debug > 5-3, or open the scene and Play.
- Full route traversal, visual playtest and standalone build remain NOT RUN. No commit/push/publication.

---

# 5-3 implementation checkpoint — 2026-12-13

Both supplied halves are now saved in Area05_Room03, with the separate Area05_SummitEnding scene. No work depends on the computer staying open. Upper-only builder preserves lower scene content; full builder can regenerate the managed room. Unity compilation and scene saves passed. Full gameplay and ending sequence testing remain NOT RUN.

Latest specification and caveats: STATUS.md / ROOM_LAYOUTS.md / TEST_REPORT.md, upper-half entry dated 2026-12-13. Lower *6/*7 move only while held. Upper *12–23 now implemented, including cloud departure, locked-past ending, giant sakura, sunset pan and bound shutter final capture. No commit/push/publication.
