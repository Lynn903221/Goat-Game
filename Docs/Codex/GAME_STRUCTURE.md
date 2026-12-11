> 2026-12-11：五區配置已整合本機洞窟與宅邸，正式以 [FIVE_AREAS.md](FIVE_AREAS.md) 為準。下文保留 PR #3 的規劃來源，後九房皆 planned 的敘述已過時。

# Game structure - authoritative update, 2026-12-09

This structure supersedes the earlier single eight-room Chapter 1 plan. Five parts, three rooms each: 15 rooms total. Abilities accumulate in this order:

| Part | Setting | Introduced ability | Global rooms | Current source scenes |
|---|---|---|---|---|
| 1 | Forest | Shutter | 1-3 | Main_Room01, 02, 03 |
| 2 | Waterfall | Record & Replay | 4-6 | Main_Room05, 06, 08 |
| 3 | Cavern | Record & Replay+ | 7-9 | Planned; disabled |
| 4 | Mansion | Photoflash | 10-12 | Planned; disabled |
| 5 | Tundra / Sakura Forest | Filter | 13-15 | Planned; disabled |

Scene filenames are stable asset identifiers, not the new displayed room numbers. Old Main_Room04 and Main_Room07 remain archived in the project, outside the active sequence and Debug menu. Retain the opening cinematic. Future layouts have not been supplied.

Debug contains only: (1) five ability slots, with Photoflash disabled; (2) the 15 ordered main-level slots, with the last nine disabled; (3) the asset free space. Four live ability labs use cumulative shutter, then replay, then upgraded replay, then filter. Photoflash remains unavailable even in the Filter lab until implemented; no substitute flashlight is silently granted. Legacy tutorials and EchoFoothills remain on disk but are no longer Debug menu entries.

The asset free space starts in flight. Tab toggles walking/jumping and four-direction flight using configured movement bindings. F1 opens a searchable project asset inventory. Escape returns to the menu. Visual assets are shown with labels on traversable exhibition rows; nonvisual assets are inventoried.

Manual: output/pdf/Goat_Game_Manual.pdf. Explain usable abilities and controls, but do not expose the implicit copy-platform landing requirement in player-facing content.

## Area 5 landscape clarification

The present is tundra covered in everlasting snow and hail. The past is a warm sakura forest. Filter switches between these two eras of the same landscape. This replaces the previously undecided past-background direction. All three Area 5 rooms and final landscape assets remain planned; the existing Filter lab is a mechanism demonstration.
