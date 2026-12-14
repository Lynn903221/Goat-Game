## 2026-12-14 · 瀑布 2-2 → 2-3 轉場與測試更新

基於 39729d3 的本機工作目錄，Unity 6000.6.0f1。先執行 `unity test --mode PlayMode --filter WaterfallLiftLoads`，修正前 FAIL，升降梯完成仍停留 Main_Room06。修正後 PASS，從梯口上車，進入 Main_Room08 並保留主線及錄影能力。

- PASS · `unity test --mode EditMode` 39/39。
- PASS · `unity test --mode PlayMode` 388/388，無跳過。原本通過的 350 項均通過，原 38 項失敗各有對應測試，其中 17 項更名。更新雙記憶、能力進度、選關與主線轉場、回溯取景、生成間隔及操作時機。岩層 alpha 基準採用 7d554ce 尖刺接地修訂後的三張遮罩。
- 本機 XML 與前後對照表在 `Artifacts/QA/Waterfall-20261214/`，各次命令另以 `-o` 指定輸出。Unity 自動移除 EditorBuildSettings.asset 內重複的 path 與 guid，測後已復原原檔。
- PASS · Unity WebGL 3C7EAC391DE331E2，0 errors、10 warnings。內建瀏覽器透過本機 HTTP 載入主選單與五區十五房選單，進入 2-2 Broken Bridges，按 Esc 暫停並返回主選單，再選取 2-3 The Grand Waterfall。未觀察到瀏覽器 console error。
- NOT RUN · 瀏覽器內從 2-2 連續玩到 2-3、全程人工通關。升降梯轉場由 PlayMode 驗證。

## 2026-12-14 · Area 5 integration on `codex/area-5-and-art-handoffs`

The PR branch starts from upstream `02af8b31`. It connects 4-3 to 5-1 through 5-3 and the summit ending. The shared settings panel now includes language alongside audio and keybindings. The cave and mansion retain their puzzle conditions plus the statue height check. The Area 2 and 3 preview entries and original materials remain intact. The rebuilt gallery includes 2,633 exhibits.

Unity 6000.6.0f1 ran the following checks in isolated projects based on `cpcap1214/Goat-Game` at `02af8b31`.

| Check | Result |
| --- | --- |
| Settings and keybindings, Edit Mode | PASS · 7/7 |
| Focused Play Mode selection | PASS · 95/95 |
| Broader Play Mode selection, original main | FAIL · 93/100 |
| Broader Play Mode selection, PR | FAIL · 106/112 |
| Full manual playthrough, Web build and browser | NOT RUN |

The broader PR run includes 12 additional cases. All six failing names also fail on the original branch. The original Shutter replacement test now checks that Shutter preserves a stored replay. Tests that teleport the goat explicitly frame the camera for visibility-dependent rewind. The remote cave gate stores the timer for its pressure plate, so recording that plate also captures the timer.

See [merge checks](Evidence/2026-12-14-merge.md), [Area 2 art](AREA_2_TEXTURE_ART_HANDOFF.md) and [Area 5 art](AREA_5_TEXTURE_ART_HANDOFF.md).

# 2026-12-13 — 5-3 waterfall source

The past waterfall starts inside a mossy rock spring beneath the checkpoint. The spring remains when *8 stops the water. Only this cascade uses the 3.8-unit fade. Collision and puzzle rules are unchanged.

PASS — Unity Play Mode 7/7 with `-testFilter "WaterfallPhotoTemp|SpillwayTests|WaterFeatureTests"` including a temporary capture run. Reviewed the flowing spring in the rendered frame. Evidence in `Docs/Codex/Evidence/2026-12-13-waterfall-spring.xml`. Full campaign NOT RUN.

# 2026-12-13 — Statue height and 5-3 waterfall

Statue proximity now requires feet at or above the base. This rule is independent of 5-3.

The waterfall occupies the only opening in the ridge. Ride *7 through the past flow and land on *8 to stop it. The old stream bed still blocks ascent in the past. Switch to the present on the matching square and jump through the cleared shaft. The valve latches until retry or rewind restores the prior state.

PASS — Unity Play Mode 4/4 with `-testFilter 'SpillwayTests|IceBlocksShuttleAndRemovalLetsItContinue'`. Covered shuttle collision, early era switch inside the fall, checkpoint height, state restoration, retry and the motor-driven route from *7 to the next statue. Evidence in `Docs/Codex/Evidence/2026-12-13-spillway.xml`. Full traversal and manual visual review NOT RUN.

---

# 2026-12-13 — 5-3 upper route, revised sketch 18

Updated the hollow river and ice basin, three signs, safe approach, five one-way ice decks and summit cloud bank with rising petals. Shared vertical wind applies immediately and horizontal wind reaches full strength in 0.5 seconds.

PASS — Unity batch command `unity run . -- -executeMethod OneMoreTime.EditorTools.ChapterOneExpansionBuilder.PolishUpperRoute` saved `Assets/_OneMoreTime/Scenes/Campaign/Area05_Room03.unity`. NOT RUN — Play Mode, visual traversal or automated tests.

---

# 2026-12-13 — Area 2 texture-art handoff

Documentation-only update: added the AI texture handoff in Docs/Codex and the Unity project art folder. No code, scene, or asset changes were made.

Tests: NOT RUN (no runtime or gameplay implementation changed).

---

# 2026-12-13 — Correct *11 to ice-skinned one-way platforms

The two present ledges at *11 now use the wooden platforms' 0.18-unit-thick top collision and OneWayPlatform behavior, including jump-through from below and down+jump drop-through. Pale-blue ice body and white frozen rim replace the solid 0.8-unit blocks. Widths, top heights and present-only availability remain unchanged. Full builder and targeted correction use the same setup.

PASS: Unity scene patch saved, scriptCompilationFailed=false. NOT RUN: gameplay test.

---

# 2026-12-13 — Restore river at 5-3 *15

Restored the missing L-shaped water beside the sakura hollow: a narrow cascade down the right wall (y=96 to 88) feeding the leftward river surface (x=91.2..93.2, y=88). Animated water is past-only; present retains the existing horizontal ice step and adds its vertical frozen counterpart. River art draws above the wall so it remains visible. Registered past-only drowning volume and preserved the addition in full/upper regeneration.

PASS: Unity targeted patch saved Area05_Room03, scriptCompilationFailed=false. NOT RUN: gameplay/visual test. No push/publication.

---

# 2026-12-13 — *11 ice platforms and *13 clearance

Replaced *11's two present grassy columns with present-only monochrome ice platforms, preserving their top positions and widths. Raised the lowest past wooden step by 1 unit (top 58.3). Raised *13's floating spike wedge and its attached hazard strips by 4 units (bottom 81, highest tip 88), opening the lower passage and raising the obstruction above the normal jump route. Increased each consecutive ice-block height gap by 1 unit: base unchanged, middle +1, upper +2; upper two remain 0.5 units thick. Full and targeted builders retain the revisions.

PASS: actual Unity targeted scene save, scriptCompilationFailed=false, git diff --check. NOT RUN: gameplay/reachability test. Scene: Assets/_OneMoreTime/Scenes/Campaign/Area05_Room03.unity; launch Debug > 5-3. No commit/push.

---

# 2026-12-13 — Visible 5-3 spikes

Fixed invisible spike strips: the builder loaded SteelSpike.png as a Sprite, but that asset is imported as a texture and returned null. It now uses the existing Generated/SteelSpike.asset. Applied the repair to all 161 spike visuals in Area05_Room03, with centered local transforms and the original rotation, size, sorting order and hazard collision preserved. Full/upper regeneration uses the corrected reference.

PASS: actual Unity patch saved, 161 sprites repaired, scriptCompilationFailed=false; git diff --check. NOT RUN: visual gameplay check. No build or publication.

---

# 2026-12-13 — 5-3 fixes and one-second wind startup

PASS — Unity PlayMode: 9/9 focused tests, 0 failed, 0.73 seconds. Command: `/Users/wesley/.unity/bin/unity command run_tests --mode playmode --filter FiveThreeFixTests --async_tests --format json`. Evidence: `Docs/Codex/Evidence/2026-12-13-five-three-fixes.json`.

Covered filter collision push-out, horizontal mushroom momentum, waterfall ice blocking/releasing *7, offscreen platforms and pooled floating objects remaining live through rewind/wait, newly visible objects entering recording scope, shared dam outlet restoration, full-strength 1.6/0.8 jump heights, and one-second wind startup with era-change reset. Earlier dam checks used incorrect era/assumed artwork coordinates; corrected the test to use the actual saved scene, then all passed.

PASS — real Unity compilation and targeted 5-3 scene save; git diff --check. NOT RUN — full route traversal, visual playtest, whole-game regression or standalone build. These focused tests do not establish complete route reachability.

---

# 2026-12-13 — Upper 5-3 and final photo scene

PASS — actual Unity `UpdateAreaFiveThreeUpper()` saved upper route and ending; Logs/Editor.log: “5-3 upper route and sakura summit ending saved.” `BuildSakuraSummitEnding()` returned saved=true, compilationFailed=false after final art/framing correction. Both scenes are build-registered.

PASS — temporary Editor camera render inspected at the sunset viewpoint; corrected the sun to explicit circular mesh geometry and raised mountain silhouettes into frame. Evidence: /private/tmp/sakura-ending-preview.png (temporary, not runtime content). This is a static render, not a cutscene playtest.

NOT RUN — full upper/lower traversal, timing/reachability, ability-assisted solutions, complete cloud transition / final input sequence, automated suites and standalone build. Existing lower route preserved using an upper-only patch.

---

# 2026-12-13 — 5-3 lower half

PASS — real Unity `ChapterOneExpansionBuilder.BuildAreaFiveThree()` saved Area05_Room03 and registered its build scene. Final eval also saved the targeted 5-2 onward reference and returned saved=true, compilationFailed=false. Logs/Editor.log contains “5-3 lower half saved. Upper half intentionally unfinished.” Unity generated asset metadata.

NOT RUN — full traversal, visual playtest, standalone build or automated suites. Jump targets use fixed-step builder calibration; practical route timing/reachability remains for playtesting. User confirmed *6/*7 move only while held. Upper half/*12 remain unspecified and unimplemented.

---

## 2026-12-12 — 5-2 dam platforming revision

A/B water pillars and corresponding solid ice pillars are now 1.5 units wide, with centers and heights preserved. The past plate now selects A while pressed and B while released (initially B), replacing the earlier toggle rule. Recorded-era replay/afterimage sources still count. Rewind preserves selected channel state. Updated both builder and existing scene through the targeted dam patch.

PASS: Unity UpdateAreaFiveTwoDam returned saved=true, compilationFailed=false. Stopped Play mode using existing authorization. Gameplay test NOT RUN.

## 2026-12-12 — Present-only 5-2 mist revision

Registered the mist in TundraLandscape.presentArt; switching eras hides it in the past. Photoflash skips inactive fog, preserving separation. PASS: targeted Unity scene save returned saved=true, compilationFailed=false. Gameplay NOT RUN.

# 2026-12-12 — 5-2 existing mist integration

PASS: Unity eval `ChapterOneExpansionBuilder.UpdateAreaFiveTwoMist()` returned saved=true, compilationFailed=false. Editor was not in Play mode. Existing FlashMist prefab is connected to the room photoflash fog array; no replacement mist implementation or room rebuild. NOT RUN: visual playtest and full regression.

---

# 2026-12-12 — Cross-era replay aura

- PASS: real Unity AssetDatabase.Refresh imported new runtime/shader and generated metadata. Eval returned compiling=false, compilationFailed=false, shaderLoaded=true, shaderSupported=true, shaderErrors=0.
- Physical support continues to require EchoSurface.ActiveInEra; the aura only overrides renderer visibility. Sprite copies contain no gameplay scripts or colliders; mechanism era checks remain unchanged.
- NOT RUN: visual/play-mode regression, full traversal, standalone build. No claim of visual validation.

---

# 2026-12-12 — Area 5-2 / cross-era replay interaction

- PASS — real Unity `ChapterOneExpansionBuilder.BuildAreaFiveTwo()` saved Area05_Room02. Evidence: Logs/Editor.log, “Area 5-2 saved. Wind drift present=-4.863636, past=0.8181819; full held-jump time=0.88”.
- PASS — targeted Unity scene API update saved 5-1 → 5-2 progression.
- PASS — `unity command eval` returned compiling=false and compilationFailed=false after runtime changes.
- Wind ranges are calibrated using the fixed-step jump model; no claim of a completed human traversal or measured final landing test.
- NOT RUN — full room traversal, visual camera/era review, automated suites, standalone build. No remote push.

---

# 2026-12-12 — Lower 5-1 exit and keep replay in its recorded era

- Lowered only the 5-1 exit bank from y=15 to y=12, including collision, present/past surface and fill art, exit sign and trigger. Updated AreaFiveBuilder to retain this on regeneration; final horizontal gap remains unchanged.
- RewindPlaytest captures the active era when recording begins. ChapterOneRoom and AbilityLab report era switches. Replay sprite, trace and player-support eligibility belong to that recorded era; switching away hides them without clearing memory, resetting playback time or stopping forward/reverse playback. Switching back displays the current replay pose (including a parked final frame).
- Echo Active remains the timeline state; ActiveInEra controls current-world support and pressure-plate interaction. Shutter remains independent. Existing one-recording limit and recording filter lock unchanged.
- PASS: Unity compiled with scriptCompilationFailed=false and saved the targeted scene change with exitFloor=12. NOT RUN: full gameplay and automated suites. No unrelated scene rebuild.

---

# 2026-12-12 — Block filter switching during recording

- Existing filter paths did not guard Recording. Added guards in ChapterOneRoom.TrySwitchEra (including 5-1), AbilityLab and legacy NostalgiaChapter.TrySwitch.
- Filter presses during recording are discarded, not delayed until recording ends. Existing rewind lock remains. No scene changes or UI explanation added.
- PASS: Unity script import and compilation (compiling=false, scriptCompilationFailed=false). Gameplay/full suites NOT RUN.

---

# 2026-12-11 — Replay landing, present respawn, wind cue and lens fixes

- Replay collision qualification now begins at completion of the fast world rewind, rather than restarting when playback begins. A real ground/platform contact while waiting to replay counts. Replay restart does not erase that contact; a new recording or respawn starts a new contact requirement. Shutter keeps its separate existing gate. No gameplay explanation added.
- Chapter rooms and filter practice reset era/lens presentation to present after retry/death, including death during recording followed by fast rewind. Ordinary recording rewind still restores the recorded era. Filter acquisition is retained.
- Present wind adds one collision-resolved 0.1-unit grounded nudge each second; the timer resets when outside the zone or in the past. Its timer participates in player snapshots. Existing airborne drift and 9-unit maximum held jump remain unchanged.
- Lens uses a canonical centered 768-pixel diameter (80% of 960-wide viewport), rotates around the upper-left off-screen hinge, seats briefly, then zooms to 1320 pixels to cover every corner. No early fade-out of the rim; transition duration 0.62 seconds. Reverse switches retrace this motion.
- PASS: actual Unity import/compilation confirmed with compiling=false, GroundWindSpeed property present, lens duration 0.62. NOT RUN: full gameplay, visual playtest and automated suites. Runtime-only changes; no scene regeneration.

---

# 2026-12-11 — Official Area 5-1: tundra / sakura filter discovery

- Implemented `Assets/_OneMoreTime/Scenes/Campaign/Area05_Room01.unity` using the supplied layout (one dot = one unit). New builder: `ChapterOneExpansionBuilder.BuildAreaFive`, Unity menu Tools > One More Time > Build Area 5 Room 1. It manages only the new scene's Area 5-1 Managed root.
- Orange layout markings now mean past/sakura objects for future drawings. The long bridge and wood branch decks collide only in the past. Present bridge art consists of broken hanging remnants with no usable crossing collision. Existing earlier-room orange conventions are not retroactively changed.
- E investigates the glimmer at the snow pile (20,-6), grants the Past Lens item and enables the configured Filter key. The unlock survives death/rewind within this room; direct scene entry starts with discovery uncollected. Brief item reveal and pickup prompt added. Snow banks/bare trees and pale-blue sky change to green/petal banks, low-poly sakura trees and sunset-orange sky.
- Present-only rightward airborne wind starts at x=67, turns off left of that boundary and in the past. Added collision-resolved AirDriftX to the existing fixed-clock motor; default zero preserves other rooms. Wind drift 4.227273 units/sec yields a 9-unit maximum held rightward jump at speed 6 on equal-height ground. Short jumps, leftward motion and differing landing heights naturally differ.
- User confirmed retaining the drawing's final spacing and requiring abilities: final pit spans x=78..89 (11 units), with exit floor y=15. No extra shortcut platforms added. Wind-threshold statue checkpoint at (66.4,8); invisible fall death at y=-14.5, below camera bounds. Upper camera boundary has no ceiling collider.
- Prior abilities remain available: Shutter, Record/Replay+, Photoflash. Filter becomes available after pickup. Era state and flash fog/cooldown state use the existing rewind participants and clock; wind displacement is included in recorded player positions.
- Campaign/debug now opens 5-1 after 4-3; 5-2/5-3 remain disabled. Completing 5-1 shows that 5-2 is not built yet. Original intro and earlier room layouts preserved.
- PASS: actual Unity script import and BuildAreaFive generation completed (Editor log: Area 5-1 saved). Actual motor calibration on an isolated temporary floor measured 8.999268 units over 44 steps (0.88 sec), landed=true. Temporary calibration objects removed.
- NOT RUN: full room traversal, novice playtesting, Web build and broad test suites. Requested simple tree artwork is temporary. PDFs not regenerated this turn.

---

# 2026-12-11 — Tileable pack gallery expansion

- Found `AssetPacks/Tileable/20261210`: Current 796 PNGs, Historical 99, Large 328. Imported all 1,223 PNGs and their original supplied metadata to `Assets/GoatTerrainModules/`; package scripts, validation scenes, and prefabs were not required for this sprite gallery and were not imported. Original PPU/pivots preserved.
- Gallery now has General, Areas 1–5, Others. General includes goat/character art, StoneGoat revive statue, UI and ability icons. Explicit pack family routing puts river/large waterfall in Area 2, cave in Area 3, manor in Area 4, Sakura/snow in Area 5. Historical and unassigned Summit variants remain Others. Campaign scene dependencies categorize the remaining existing assets.
- Seven section navigation buttons fit within the screen. Half-size exhibits and 24-unit/second flight retained. Area 5 gallery art does not unlock unfinished campaign rooms.
- PASS: Unity Pipeline import and gallery-only generation completed; Editor log reports 1,927 visual exhibits and 2,673 inventory entries. Saved `Assets/_OneMoreTime/Scenes/Debug_AssetSpace.unity` with seven section entries.
- Full package import was cancelled at Unity's unsigned-package prompts; used only image data and original metadata instead. Editor was taken out of Play mode under prior authorization; no unrelated scenes regenerated.
- NOT RUN: interactive gameplay or automated suites. Evidence: `Logs/Editor.log`, `Structured debug created; visual exhibits: 1927; asset inventory: 2673`.

---

# 2026-12-11 — Options menu, audio and language

- Replaced main/pause-menu Key Bindings entries with a shared Options menu, including legacy rooms and ability practice.
- Added master/music/effects sliders with immediate audio changes and PlayerPrefs persistence when Options closes. Keybindings remain a nested page; Escape returns to Options, then pause/menu without accidentally resuming gameplay.
- Added persistent Traditional Chinese / English selection. Main/pause/campaign labels and existing authored bilingual UI strings switch immediately through GameUI. This is UI localization, not a full story translation: Chinese-only narrative/tutorial prose and some custom-rendered debug text retain their existing language.
- Updated existing keybinding pause tests to navigate the new parent Options screen (not run).
- PASS: Unity Pipeline AssetDatabase.Refresh and subsequent eval resolved OneMoreTime.OptionsMenu with compiling=false and no diagnostics. Initial test-assembly type mismatches were corrected for the new wrapper.
- NOT RUN: gameplay, audio listening, full test suites or Web build. Existing gallery edits preserved. No scene regeneration needed for runtime-drawn menus.

---

# 2026-12-11 — Campaign gallery organization

- Grouped gallery exhibits by actual campaign scene asset dependencies: Forest, Waterfall, Cavern, Mansion, Tundra/Sakura (empty until assets exist), and Shared/Other. Assets used by multiple campaigns appear in each relevant section; character/UI and unused assets remain in Shared/Other.
- Exhibit maximum dimension reduced from 4 to 2 units, with tighter rows and columns. Flying speed increased from 12 to 24 units/second. Added campaign navigation buttons; Tab still toggles walking/flying, F1 opens the complete inventory.
- Added gallery-only builder so refreshing the gallery does not regenerate ability practice scenes.
- PASS: running Unity Editor imported scripts and completed `OneMoreTime.EditorTools.DebugStructureBuilder.BuildGallery()` via Unity Pipeline with result `Gallery saved`, no diagnostics. Scene: `Assets/_OneMoreTime/Scenes/Debug_AssetSpace.unity`.
- NOT RUN: interactive gameplay or automated suites (user will playtest). No campaign gameplay, source sprite sizes, or main-level movement speeds changed.

---
## 2026-12-14 Area04 切房工具修復

PASS：GameView 自動完整顯示；自有 GUI 狀態與可換行工具列；三房原生 GUI 點擊、原版切房、單一巡覽控制器、Input System PageUp／PageDown、窄直向視窗實際點擊。Unity 保持 Room01 巡覽。未重跑完整玩法；未改 Overlay／素材／正式關卡，未推送。詳見 AREA04_ART_PREVIEW.md 切房修正節。

## 2026-12-14 第四區美術預覽驗證

PASS Unity6000.6.0f1編譯／Native Prefab保存，10/10針對性PlayMode：三房原InputFrame完整路線及機關／回溯、狀態綁定、對齊、巡覽／切換。PASS 57必要PNG引用與零新增物理；3518檔基線Assets/Packages原件未變，BuildSettings僅增預覽入口（Unity自動VCS模式另列）。PASS手調guard拒絕試驗，最終guard匹配。32張同鏡位GPU圖＋雨窗，第三房視角1/2暫時顯影／隱霧已恢復。NOT RUN 長時間人工自由探索／所有另解／Web。詳Artifacts/Area04ArtPreview與AREA04_ART_PREVIEW.md。

## 2026-12-13 宅邸與遠端主線整合

Unity 6000.6.0f1 Pipeline EditMode 38/38 PASS，PlayMode 選測 107/107 PASS。涵蓋森林美術預覽與巡覽 10 項、洞窟及宅邸通關路線、黃晶回門、閃光練習房暫停與冷卻、技能顯示和舊場景排除。測試結果位於 Artifacts/QA/ManorMerge/edit.xml 和 play.xml。未執行全部歷史 PlayMode 測試。

Chrome 960×540 PASS。從選單開啟森林、瀑布、洞窟 9.1、宅邸 12.1、能力練習 4 和 5。驗證練習房驅霧、暫停教學與畫廊數字顯示。截圖及 check.log 位於 Artifacts/QA/ManorMerge。完整路線使用 PlayMode 模擬，瀏覽器僅做流程抽查。

## 2026-12-13 第四區宅邸

- PASS — Unity Pipeline 執行 `bash Artifacts/QA/Manor/regression final`，PlayMode 選測 96/96，無跳過。ManorStudy、ManorTheatre、ManorGallery 以固定步長跑完三場景，涵蓋滑輪、錄影分身觸發、附身門、綠階與交付。另測暫停、閃光與畫廊踏板順序。結果見 Artifacts/QA/Manor/final.xml。
- PASS — ManorGreenStairsRequirePlate 在未踩板前等待 10.8 秒，確認綠階保持隱藏，再確認踩板後階梯分段出現並消失。
- 初版 Chrome 測試發現 12.1 的 TextMesh 數字不可見。改用 GameUI 將畫框世界座標投影至畫面，讓文字與 HUD 共用字型。
- PASS — Chrome 960×540 以選關分別進入 4-1、4-2、4-3，測試閃光與暫停。12.1 輸入 I 後看到 3、1、2，等候 6.6 秒數字隱藏，再按 I 重新顯示。見 Artifacts/QA/Manor/check.log、light2.png、expired.png、again.png。瀏覽器未逐跳通關。
- NOT RUN — 新手實際通關時間與難度評估。

# 2026-12-11 — Updated upstream content in Debug

- Integrated upstream/main `67d5b3a` into local main; pre-integration backup: `codex/backup-before-dec11-debug-update` (`234a8a1`). Resolved divergent imported-history conflicts using the newer integrated upstream versions.
- Debug main-room list now exposes 12 rooms: three Forest, three Waterfall, three Cavern (`Campaign/Area03_Room01–03`) and three Mansion (`Campaign/Area04_Room01–03`). Area 5 remains unavailable.
- Dedicated `Debug_Ability4.unity` uses the established CaveExploration Photoflash and CaveFog implementation (6-second fog reveal, 1.2-second cooldown). Ability 5 includes Photoflash as well as all earlier abilities. Default flash binding: I / V depending on control preset.
- Rebuilt the five cumulative ability scenes and refreshed `Debug_AssetSpace.unity`: 572 visual exhibits, 1,450 asset inventory entries. New cavern/mansion artwork is included. Gallery walking/flying control remains Tab.
- WebBuilder now includes Debug_Ability4 in future builds; no Web build or remote push performed in this task.
- PASS: Unity 6000.6.0f1 batch compilation and DebugStructureBuilder.Build completed with exit 0. Evidence: `/tmp/goat-debug-refresh.log` (Structured debug created; visual exhibits: 572; asset inventory: 1450).
- Initial scene generation failed because batch Unity started with an untitled scene; builder now opens MainMenu in batch mode before additive generation, then rerun succeeded.
- NOT RUN: interactive gameplay, full automated suites, Web build. Existing PDF manuals were not regenerated and still describe the older availability state.

---
## 2026-12-13 暫停選單與技能教學

Unity Pipeline EditMode 38/38 PASS，PlayMode 選測 93/93 PASS。Chrome 960×540 實測森林、瀑布、洞窟、宅邸的暫停畫面。洞窟 3-3 點選五個教學頁，調整音量，將倒放從 Right Shift 改成 B，Esc 返回後教學與遊戲 HUD 均同步更新。可繼續遊戲並再次暫停。未逐房測試。證據見 Artifacts/QA/Pause 的 edit.xml、final.xml、check.log、areas.log 和截圖。

## 2026-12-13 音量設定

Unity Pipeline EditMode 37/37 PASS，PlayMode 選測 93/93 PASS。Chrome 主選單調至音樂 49%、音效 36%，重新載入後保留兩值。拖動音樂至 0% 後主選單、洞窟 Web Audio 峰值均為 0。洞窟暫停設定改為音樂 79%、音效 0% 後音樂峰值 0.0943。未單獨量測音效輸出。證據見 Artifacts/QA/Volume 的 edit.xml、final.xml、check.log 和截圖。

## 2026-12-13 洞窟配樂音量與水滴聲

Unity Pipeline PlayMode 21/21 PASS。音量斷言修正前實測 0.0726，修正後符合 MusicVolume 0.22。Chrome 逐一進入 3-1、3-2、3-3，待機 7.5 秒，Web Audio 均有 236.47 秒循環曲，音樂峰值 0.09686，未觸發 1 秒水滴音效。3-3 舊版峰值 0.03196，另有三次水滴聲。證據見 Artifacts/QA/CaveMix 的 red.xml、final.xml、baseline.log、scene0.log、scene1.log、after.log。未測使用者 Arc 的喇叭輸出。

## 2026-12-13 洞窟配樂 Deep Stone Pulse

PASS　Unity Pipeline PlayMode 21/21，含 CaveScenesLoopDeepStonePulse 檢查三場景載入、曲名、時長、循環及暫停音量。三份場景相對本次修改前僅 score 引用變動。MP3 原檔 SHA-256 比對通過。從本機 8793 取得 Web.data，解碼其中 AAC 與來源 MP3，對齊後全曲單聲道 8 kHz 波形相關係數 0.9992。證據在 Artifacts/QA/DeepStone/score.xml、web.log、verified.txt。未實聽瀏覽器輸出。

## 2026-12-13 洞穴鏡頭即時跟隨

PASS　Unity Pipeline PlayMode 92/92（Artifacts/QA/DirectCamera/final.xml）。CaveCameraTracksRenderedGoatWithoutLag 比對跳躍、折返、停下時每個模擬步的起點、中間幀及終點。FiveAreaRouteTests 在六房路線的每個非展示、非結算步驟檢查鏡頭位置及邊界。六房零死亡，星光 10/10。

瀏覽器 1280 × 720 抽測 9.1，起跳前與半空山羊腳底均在約 y=470，地面由 470 移至 585。首次壓板展示後回到左側邊界並顯示三階。未在瀏覽器跑完六房。

## 2026-12-13 逆流之晶石門修正

Unity Pipeline PlayMode 先重現右岸倒放到 (91.15, 24.00) 仍未開門（Artifacts/QA/GemDoor/red.xml）。修正後 FiveAreaCampaignTests 和 FiveAreaRouteTests 共 20/20 PASS（green.xml）。SunstoneReturnsToDoorFromRightBank 驗證正放與井底不開門、倒放帶回右岸開門及重試保留。SevenFullRoute 仍可從左岸送回並過關。

Chrome 載入 29525797F824B635，選關進入 7.1 成功（Artifacts/QA/GemDoor/cave.png）。7.2 開門驗證使用 Unity PlayMode，瀏覽器未跑到石門。

## 2026-12-12 洞窟鏡頭修正

Unity Pipeline PlayMode 91/91（Artifacts/QA/CaveCamera/final.xml），EditMode 36/36（edit.xml）。CaveCameraHoldsFloorAndFollowsLandings 驗證普通跳躍與急轉時的垂直穩定性、水平單步位移、重試定位及蘑菇登高。FiveAreaRouteTests 在每次模擬步進後確認玩家仍在視野內，略過機關展示和過關，三組六房零死亡並收齊星光。此輪未重跑舊七房。

PASS　WebGL 154CABA41130FD19 建置完成（0 errors，5 warnings）。Chrome 960 × 540 抽測 7.1，起跳前、半空與落地後，平台紋理邊緣六處取樣的垂直位置均未變動。截圖見 Artifacts/QA/CaveCamera/{idle,jump,land}.png。本版未在瀏覽器跑完六房。

## 2026-12-12 WebGL 與舊版回歸補充

- PASS　Chrome 以 960 × 540 載入版本 8B09CA81C0434F40。選關 3-1、3-2、3-3 皆可進入。以 K 錄製、儲存與重播，3-2、3-3 另以右 Shift 切換倒放及按住暫停。R 重試後仍有錄影。9.1 實際操作踩板、保存回溯、播放，橋面依序出現、收起、再出現。畫面在 Artifacts/QA/CavePolish 的 bridge.png、rewound.png、restored.png。瀏覽器未全程跑完六房。
- FAIL　額外執行 `unity test "$PWD" --mode PlayMode --filter OneMoreTime.Tests.CaveRoomTests`，legacy.xml 為 11/15。四項失敗名稱與 Artifacts/QA/CaveSix/baseline.xml 相同。既有正式場景 meta、舊七房、兩份 URP 設定與 Recovery 共 58 份檔案與本輪備份逐檔相同，詳 preserved.txt。

# 2026-12-12 洞穴六房第二版驗收

本節更新下方洞穴首版結果。證據位於 `Artifacts/QA/CavePolish/`。開工前備份為 `/Users/cpcap/Goat-Game-Backups/polish-kjUfdp/pre.tgz`。

| 場景 | 模擬時間 | 星光 | 結果 |
|---|---:|---:|---|
| 7.1 → 7.2 | 30.28 秒 | 4/4 | PASS，取得進階錄影、倒放暫停登高、送回黃晶，進入 8.1 |
| 8.1 → 8.2 | 41.96 秒 | 2/2 | PASS，倒放折返，回溯後晶階收起，分身踩板再展開，進入 9.1 |
| 9.1 → 9.2 | 54.64 秒 | 4/4 | PASS，倒放撤牆、分身踩板、本體定格登高、七秒門、閃光驅霧，進入宅邸 4-1 |

- PASS　Unity 6000.6.0f1 Pipeline 重建成功，見 releaseBuild.log。PlayMode 選定十組測試 90/90，見 releaseTests.xml。EditMode 36/36，見 releaseEdit.xml。
- PASS　新增檢查包含跳關後不能開啟重生點、暫停分身不會永久開門、碎台等待十秒不復原、倒放踏點減速、定格登高及全收集。初次全收集測試有兩處落差，見 stars.xml。修正 7.1 及 9.1 星光位置後通過。
- 三個路線測試各自從場景出生點開始，使用固定步進控制，未傳送玩家。拾取與閃光直接呼叫對應遊戲方法。統計含測試刻意等待和重播，未計跨場讀取。孤立機關測試另有直接設定位置。
- NOT RUN　真人初玩耗時與難度。下方舊版 CaveRoomTests 的 4 項既有失敗仍獨立記錄，未計入上述 PlayMode，也未更改舊場景來讓測試通過。

重現命令

```sh
unity run "$PWD" --timeout 180 --no-tail -- -executeMethod OneMoreTime.EditorTools.CaveRoomBuilder.BuildCavePairs
unity test "$PWD" --mode PlayMode --filter 'OneMoreTime.Tests.FiveAreaCampaignTests;OneMoreTime.Tests.FiveAreaRouteTests;OneMoreTime.Tests.MotorTests;OneMoreTime.Tests.RewindPlaytestTests;OneMoreTime.Tests.ShutterClearanceTests;OneMoreTime.Tests.KeyBindingTests;OneMoreTime.Tests.CameraEquipmentTests;OneMoreTime.Tests.InputTests;OneMoreTime.Tests.ConnectedJourneyTests;OneMoreTime.Tests.CaveExplorationTests' --timeout 300
unity test "$PWD" --mode EditMode --timeout 180
```

# 2026-12-12 洞穴 7.1–9.2

完成第三區三個雙段場景與第四區第一房的閃光繼承。入口為 Assets/_OneMoreTime/Scenes/MainMenu.unity → 五區選關 → 點洞窟區名連玩。詳見 FIVE_AREAS.md 最新段落。開工備份在 /Users/cpcap/Goat-Game-Backups/cavesix-4wzuYj/pre.tgz，含 Assets、Packages、ProjectSettings、Docs。URP 原修改、Recovery 與場景 GUID 已核對保留。

- PASS　Unity 6000.6.0f1 Pipeline 編譯及生成，證據 Artifacts/QA/CaveSix/final-build.log。
- PASS　FiveAreaCampaignTests 11/11、FiveAreaRouteTests 4/4。SevenFullRoute、EightFullRoute、NineFullRoute 各自從正式出生點使用固定步進輸入，零死亡到達出口，驗證下一場景載入。測試直接呼叫互動方法取得道具，另有鍵位測試。CampaignTransitionsAcrossAllSixNewRooms 的前三場直接呼叫 Advance，只驗證流程隔離。
- PASS　EditMode 36/36，edit.xml。相機畫面抽查見 index.html 和 room71.png 至 room92.png。已調整井口取景、黃晶辨識度與蘑菇落點。git diff --check 通過。
- FAIL　擴大 PlayMode 98/102，final.xml。單獨解壓修改前備份用 Unity 批次跑 CaveRoomTests 亦為 11/15，baseline.xml 的四個失敗名稱與本次相同。三項預期舊版單記憶，一項要求已停用的 Cave_Room01 能從建置清單載入。本次未改舊七房場景或啟用其入口。
- NOT RUN　真人完整流程、初玩耗時、完整 HUD 及瀏覽器驗收。本輪未重建 Web、推送或發布。下一步建議測試倒放暫停時機和左右分流提示。

驗證命令

```sh
D=Artifacts/QA/CaveSix
unity run "$PWD" --timeout 180 --log-file "$PWD/$D/final-build.log" --no-tail -- -executeMethod OneMoreTime.EditorTools.CaveRoomBuilder.BuildCavePairs
unity test "$PWD" --mode PlayMode --filter 'OneMoreTime.Tests.FiveAreaCampaignTests;OneMoreTime.Tests.FiveAreaRouteTests;OneMoreTime.Tests.MotorTests;OneMoreTime.Tests.RewindPlaytestTests;OneMoreTime.Tests.ShutterClearanceTests;OneMoreTime.Tests.KeyBindingTests;OneMoreTime.Tests.CameraEquipmentTests;OneMoreTime.Tests.InputTests;OneMoreTime.Tests.ConnectedJourneyTests;OneMoreTime.Tests.CaveRoomTests;OneMoreTime.Tests.CaveExplorationTests' --output "$PWD/$D/final.xml" --timeout 300 --format json
unity test "$PWD" --mode EditMode --output "$PWD/$D/edit.xml" --timeout 180 --format json
```

# 2026-12-11 — 五區 Web 重建與推送準備

使用者追加授權「先重新建置，然後再 push」。本段取代下方舊日期段落的本輪不建 Web／不推送狀態；未授權更新 itch.io。

- PASS：真實 Unity 6000.6.0f1 WebBuilder.Build，最終 BuildReport Succeeded、0 errors／3 warnings。明確包含 19 場景：MainMenu、十二正式房、Ending 與五個能力／素材 Debug 場景；第五區仍未開放。
- PASS：Arc 瀏覽器載入本機新版 Web，主選單／五區列表、3-1 與 4-1 場景入口、3-1 移動／定格／錄影畫面／保存後播放提示、R 重試及 Esc 暫停／返回選單。此為限定操作抽查，未在瀏覽器完整通關十二房；未宣稱瀏覽器 Console 全無錯誤。
- PASS：ZIP CRC、全檔內容與 Web 目錄一致、載入檔案存在。交付 `Artifacts/itch-release/Goat-Tower-Again-Five-Areas-Web-20261211.zip`，79,907,197 bytes；SHA-256 `f823b1e788ac807bd1b88142e9a71fe36d05e05b433b6d3092c46d5520f0bc40`；版本 `FCB24457DC3A1388`。
- 原五區整合測試：PlayMode 79/79、EditMode 36/36；本次 Web 場景清單修正後再由真實 Editor 編譯建置。未重跑完整測試集。
- Git 已整合 origin/main 的地形素材包，.gitignore 保留雙方規則。提交僅含此次整合所需來源／場景／素材／文件；Recovery、既有 URP 全域設定變動、其他稽核文件與 ROOM_LAYOUTS 刪除保持本機原狀。

證據：`Artifacts/Logs/web-build.txt`、`Artifacts/QA/FiveAreasWeb-20261211/scenes.txt`、`package-validation.json`、`browser-smoke.json`、`staging-audit.json`。建置命令使用 Unity Pipeline `eval --detach` 執行 `OneMoreTime.EditorTools.WebBuilder.Build()`；打包命令 `python3 Tools/omt.py package-web`。預覽 `http://127.0.0.1:8775/`（本機伺服器需保持執行）。Web 產物放在本機 Artifacts，不納入 Git；公開網站維持原已發布版本。

---

# 2026-12-11 — 五區整合驗證

範圍：使用者授權備份後整合 PR #3，洞窟／宅邸重分六房、第三區進階回放、第四區閃光、定格與錄影共存；不建 Web、不推送、不發布。實際 Unity 6000.6.0f1 / Input System 1.20.0 / Pipeline 0.7.0-exp.1，CLI 由 1.0.1 更新為 1.3.0；Editor 與套件版本未升級。使用 unity-cli 的 projects-templates.md、build-run-test.md、integration-advanced.md 工作流程。

| 檢查 | 狀態與證據 |
|---|---|
| 開工備份 | PASS，3,950 個檔案逐檔校驗；外部 project-before.tgz 686,189,286 bytes，manifest.json／working.patch／git-status.txt |
| 真實編譯與六房生成 | PASS，`generate-2.log`、`generate-3.log`、`generate-idempotent.log`、`validation.log`；產出真實 .unity／.meta |
| PlayMode 整合與受影響回歸 | PASS **79/79**，`regression-verified.xml`；FiveAreaCampaignTests、FiveAreaRouteTests、MotorTests、RewindPlaytestTests、ShutterClearanceTests、KeyBindingTests、CameraEquipmentTests、InputTests、ConnectedJourneyTests |
| EditMode | PASS **36/36**，`editmode.xml` |
| 新六房從出生點完整通關 | PASS，四條 FiveAreaRouteTests 及 FiveAreaCampaignTests 的 FirstManorRoute／SecondManorRoute；不傳送至中途、不清危險物、不預開門。使用真實 InputFrame，零死亡為已知解法結果，不能當新手驗收 |
| 第一、二區到第三區的順序 | PASS，ForestAndWaterfallUseTheFiveAreaSequence 檢查六個來源場景的真正轉場設定；WaterfallFinaleEntersThirdArea 呼叫實際結束入口；不是十二房完整走跳路線 |
| 新六房跨區轉場／記憶隔離 | PASS，CampaignTransitionsAcrossAllSixNewRooms；此 fixture 直接設定 goal 位置，只證明真實換場／能力繼承，不計完整路線 |
| 雙記憶與機關 | PASS，定格／錄影共存與 R 保留、Pause bridge、倒播感應台、閃光與裝備保留、落石快照；新區實際 Keyboard 事件也驗證自訂錄影／Shift 手勢 |
| 生成冪等與資產保護 | PASS，`generation-validation.txt`，重建六房的物件分類數與 scene GUID 一致；額外非管理根物件保留，驗證後移除 probe |
| 場景引用 | PASS，`static-references.json`；18 場景無遺失 m_Script、Assets 無重複 meta GUID。MainMenu 的 UniversalAdditionalCameraData 解析至實際 URP PackageCache，不誤報缺腳本。六個新場景另以 Unity API 檢查無 Missing Script／Sprite |
| 視覺抽查 | PASS 限定範圍，Play 中 Camera.Render 的 area3-1.png～area4-3.png；抽查角色、地形、吊燈及場景入口。相機畫面不含完整 IMGUI，非全 HUD／人工遊玩驗收 |
| 格式 | PASS，`diff-check.txt` 空檔 |
| 即時 Pipeline Console 最終查詢 | NOT RUN，批次 Editor 已退出；`unity command console status --caller plugin --skill unity-cli --project-path ... --format json` 回傳 EDITOR_NOT_RUNNING，不冒稱即時 Console 無錯。CLI 提示可安裝 Pipeline 技能，本輪未加裝；實際編譯／測試以上述 Unity 結果為準 |
| 原網頁交付檔保護 | PASS，`protection-final.json`：40 個原 Web／發布檔 SHA-256 保持；僅刪除已授權的 Main_Room04／07 及各自 meta |
| 真人全流程／新手節奏／聲音 | NOT RUN |
| Web／ZIP／瀏覽器 | NOT RUN（本輪明確排除）；原包雜湊另核對保持 |
| 遠端合併／推送／發布 | NOT RUN（未授權此輪執行） |

## 實際命令

```
unity run "/Users/cpcap/Goat Game" --timeout 180 --log-file "Artifacts/QA/FiveAreas-20261211/generate-idempotent.log" --no-tail -- -executeMethod OneMoreTime.EditorTools.CaveRoomBuilder.BuildFiveAreas
unity run "/Users/cpcap/Goat Game" --timeout 180 --log-file "Artifacts/QA/FiveAreas-20261211/validation.log" --no-tail -- -executeMethod OneMoreTime.EditorTools.FiveAreaValidation.Validate
unity test "/Users/cpcap/Goat Game" --mode PlayMode --filter 'OneMoreTime.Tests.FiveAreaCampaignTests;OneMoreTime.Tests.FiveAreaRouteTests;OneMoreTime.Tests.MotorTests;OneMoreTime.Tests.RewindPlaytestTests;OneMoreTime.Tests.ShutterClearanceTests;OneMoreTime.Tests.KeyBindingTests;OneMoreTime.Tests.CameraEquipmentTests;OneMoreTime.Tests.InputTests;OneMoreTime.Tests.ConnectedJourneyTests' --output "Artifacts/QA/FiveAreas-20261211/regression-verified.xml" --timeout 300 --format json
unity test "/Users/cpcap/Goat Game" --mode EditMode --output "Artifacts/QA/FiveAreas-20261211/editmode.xml" --timeout 180 --format json
```

## 過程失敗與修正

- GUI `unity open` 回報啟動後沒有持續 Editor／Pipeline；不視為成功。改用 CLI 批次入口後真正取得授權、完成編譯／生成／測試，未停止任何使用者 Editor。
- 首次編譯 FAIL：PR motor 不含本機蘑菇 Launch；整合蘑菇運動／青苔／快照欄位後編譯通過。
- 首次生成 FAIL：批次啟動的未命名場景不能 additive 建場；先開 MainMenu 解決。第二次 FAIL：裁切宅邸來源誤刪新 player；加入角色／echo／camera 保護並成功重建。
- 首輪四條新路線 1/4 PASS。兩項為 fixture 未允許站在錄影分身及垂直原地跳躍，已修測試；第三項為宅邸最後 4.2 高差不可達，已補 2 單位踏階。最後六條新房完整路線全 PASS，未放寬通關判定。
- 初次共用回歸 67/77：舊測試仍期待原八房／單記憶／主線濾鏡，依新五區與實際落地規則更新測試。鍵盤 fixture 原本強制開實驗性 read-value cache，與手動 Update／場景載入組合產生過期快取錯誤；測試恢復專案實際的 uncached 設定，沒有忽略 Error log，產品 Input System 設定未改。
- 追加新區 Keyboard 事件測試首次發現手勢用渲染 unscaledDeltaTime 與模擬步不一致；CaveRoom Shift 短／長按改用共享 dt。最終 **79/79 + 36/36**，未以零測試或先前通過數冒充本輪結果。

第五區仍是後續規劃，沒有產生假的正式關卡。舊七房來源仍在磁碟但停用正式入口；舊教學規則未改。本輪不宣稱全歷史 suite／十二房真人／所有 HUD／其他瀏覽器或裝置完成驗收。

---

# 2026-11-24 — 玩法測試改為兩大關入口

玩法測試選單只顯示「第一大關」「第二大關」與返回主選單。第一大關沿用現有開場劇情後進 Main_Room01；第二大關直接開始 CaveChapter 的七房流程；兩者使用正式旅程規則及共用按鍵。舊 Debug 場景保留但不列出。本次只修改 MenuScreen，不改關卡機制。真實 Unity 編譯與 Web 建置 PASS（0 errors / 5 warnings，46.28 秒）；ZIP 根目錄 index.html 與 CRC PASS。交付 Artifacts/itch-release/Goat-Tower-Again-Two-Chapters.zip。此次未重跑完整玩法測試，未更新 itch.io。

---

# 2026-11-24 — PR #2 與第二大關整合（Web 建置完成）

已匯入 W35L3YL0/Goat-Game PR #2，head 08ab07a2e048a264836641b775bd78ed63f404cf。保留本機洞窟七房、Adventure 素材、蘑菇移動與尚未提交的其他修改。復原第一章／開場必要的已刪除資產，未推送遠端。

主線：MainMenu 現有攝影大賽劇情 → Main_Room01–08 → Cave_Room01–07。正式旅程第八房離場自動進入 CaveChapter.Start；Debug 仍獨立。SceneFlow.CampaignScenePaths 統一 Editor 與 Web 主線清單。

洞窟共用 ShutterAbility / RewindPlaytest / KeyBindings：原地定格及替換；長按選定錄影鍵 0.25 秒開始，短按保存、可見回溯到錄影起點、播放與重播；R 保留記憶，錄影中 R／死亡沿 PR 保存回溯。洞窟落石、蘑菇、崩塌平台、吊燈、霧、限時門狀態隨錄影回溯；石像／已取得裝備／已啟動支架屬持久進度。按鍵設定跨章節沿用，閃光使用獨立 Flashlight 綁定（預設 I / V），互動使用 W / Up。

驗證：真實 Unity 6000.6.0f1 編譯及 Editor Build Settings 配置成功。首次 PlayMode 300 項 288 PASS / 12 FAIL，包含三個新串接 fixture 通過；已修整合後三個舊測試的狀態／時序預期、Input System release callback 快取讀取錯誤，並更新 PR 本身三個過時的場景值測試。使用者要求停止進一步測試並立即出包，最後修改未重跑完整 suite，不宣稱全通過。

Unity CLI / Pipeline 的 localhost 呼叫被本工作階段 socket 權限拒絕（127.0.0.1:7800，EPERM）；未修改沙箱或擴大權限。使用專案既有 EditorBridge 執行真實 Editor 編譯／測試／WebBuilder。備份：Artifacts/Integration-20261124/before-integration.tgz。沒有重裝 Editor、升級套件或停止使用者 Editor。

使用者已授權上傳 itch.io 並要求立即交付。Web build Succeeded，errors=0，warnings=9，耗時 101.19 秒。產物 Artifacts/itch-release/Goat-Tower-Again-Web-20261124.zip，57,195,903 bytes，SHA256 563f48ad1972ed0c75d1bd74ad4ed124164e3f654badd795caf9140531af9f75。正在更新現有 itch.io 頁面。未宣稱最終版完整回歸或真人通關通過。

---

# 2026-11-23 — 第六、七房（目前）

| 項目 | 結果 | 證據／範圍 |
|---|---|---|
| 真實編譯 | PASS | compile-final.json，Unity 6000.6.0f1；CLI 更新至 1.0.1，UPM 套件未升級 |
| PlayMode | PASS 104/104 | all-play-final.json，非零／無 skipped；包含新8項與原96項 |
| EditMode | PASS 24/24 | edit-final.json |
| 第六房完整路線 | PASS | RoomSixRouteFromSpawnReachesFlashAndExit；從 spawn 連蘑菇到井頂、取閃光燈、走霧中踏階至出口，沒有中途傳送／關閉危險物 |
| 第七房完整路線 | PASS | RoomSevenRouteFromSpawnCrossesAllThreeSections；由 spawn 經吊燈／霧／殘骸上方，到最後出口，零死亡 |
| 1→7 串接 | PASS（fixture） | ChapterRunsSevenScenesAndClearsRoomLocalMemories；房間終點位置 fixture，不算整章自然通關 |
| 新機關／共享輸入 | PASS | 閃光取得、與記憶獨立、霧復原、暫停、死亡／R、真實落地啟動吊燈、延遲掉落／恢復、殘骸不可站立；真實 Esc edge／失焦不阻塞 DeathReview |
| 幾何回歸 | PASS | ManorWallCollidersMatchVisibleArchitecture；首輪測出牆體重複尺寸，已修正並重跑路線與完整 suite |
| 19 場景／21 Prefab | PASS | assets-validation-final.json；沒有 Missing Script／壞掉的序列化 MonoBehaviour 引用，Build Settings 路徑有效 |
| 畫面 | PASS（抽查） | room6-manor.png、room6-fog-before.png、room6-fog-after.png、room7-lamps.png，均為位置 fixture；最終將殘霧調淡、相機箱保持金色，非美術整章人工驗收 |
| Web | PASS | web-job.txt、Artifacts/Logs/web-build.txt：Succeeded，0 errors／1 warning，83,545,634 bytes，1:09.937749；版本5C8C855E6306A8FD。web-final.json 為同步工具逾時，不代表 Editor build 失敗 |
| 瀏覽器 | PASS（smoke） | 本機8765，MainMenu→Debug09→七房選關→6／7；D 移動／蘑菇自動彈射、F 快門、Q REC及保存後「Q播放錄影」。web-seven-room-selection.jpg；不是全兩房瀏覽器通關 |
| Console | PASS errors=0；保留 warning | console-final.json groundTruth compilationFailed=false，errors=0、warnings=1。瀏覽器有既有 FSR shader warning，無捕獲 error，記錄 browser-smoke.json |
| 格式／原有設定 | PASS | git diff --check；settings-restoration.json；既有未提交工作保留 |
| 真人完整七房／效能／發布 | NOT RUN | 不將自動解法當新手試玩；沒有 push／發布 |

細節見 [ROOMS_06_07.md](ROOMS_06_07.md)。同步工具 timeout 和最終成品結果分開紀錄，沒有清除歷史 Console。證據 `Artifacts/QA/Rooms67-20261123/`。

---

# 2026-11-22 — Technical debt audit（目前）

詳細缺陷、檔案行號、重現與修復驗收見 [TECHNICAL_DEBT_AUDIT_2026-11-22.md](TECHNICAL_DEBT_AUDIT_2026-11-22.md)。證據 `Artifacts/QA/TechnicalDebt-20261122/`。

| 項目 | 結果 | 範圍 |
|---|---|---|
| Unity 編譯 | PASS | 真實 Editor 6000.6.0f1；compile.json |
| PlayMode | PASS 96/96 | play-reload-tests.json；初次 0 項不算 PASS |
| EditMode | PASS 24/24 | edit-tests.json |
| 資產／場景引用 | PASS | 17 場景、19 Prefab；assets-validation.json |
| 洞窟死亡檢視 Esc → Q/R | FAIL | 現有 Web 實際操作；隱藏 Paused 阻塞，Esc 再按可恢復 |
| 第一大關完成 Enter | FAIL | 設 Complete 的 UI fixture，實際 Keyboard edge／Update，結果 MainMenu |
| Debug_Rewind 失焦 | FAIL（probe） | 發送失焦回呼後仍錄影；未宣稱 OS 背景測試 |
| 最終 Console | PASS（本輪增量） | cursor 419→455 無新增 warn/error；groundTruth 0/0；未清除舊紀錄 |
| 濾鏡初始化 | MEASURED | 五次 8.382–8.732 ms，非 Web frame time |
| 全五房真人／目標機效能／新 Web build | NOT RUN | 本輪只審查 |
| 格式／基線保留 | PASS | git diff --check；source-hash-check.json；測試改動 PlayerSettings 後已精確還原 |

本輪新增報告與證據，沒有修復產品程式；沒有提交／推送／發布。舊「開始旅程」移除已再次驗證，以下歷史段落中 ShutterAbility 等名稱不代表現行檔案。

---

# 2026-11-22 — Cave capture feedback（最新）

| 項目 | 結果 | 範圍／證據 |
|---|---|---|
| 真實編譯 | PASS | Artifacts/QA/CaveCapture-20261121/compile-final.json |
| Cave PlayMode | PASS 14/14 | cave-tests.json；原13項加CaptureFeedbackTracksOnlySuccessfulActionsAndPauses，涵蓋成功／拒絕／清除、開始／保存、Pause、R及快門期間下一個Q仍被處理 |
| 原生Game View | PASS，抽查 | freeze-shutter.png、record-shutter.png、record-film.png、save-shutter.png；visual-*-final.json。透過實際Step觸發，AutoTick=false固定動畫時間，非人工遊玩 |
| 格式／Console | PASS | git diff --check，最終groundTruth consoleErrors=0、compilationFailed=false；未清除Console |
| 真人聲音／完整鍵盤／Web | NOT RUN | 相機聲使用與ShutterAbility相同的合成參數和EffectsVolume，但未宣稱已人工聽感驗收；本輪不重建或發布Web |

成功E定格、Q開始與保存均有0.32秒上下快門。錄影有膠片、淡暖色與顆粒、REC秒數；暫停時顯示時鐘停住，R／清除時移除效果。呈現不改物理、Recorder或E/Q按次規則，不插入額外遊戲時間。14項通過後只調低顆粒／暖色強度、頂欄改不透明，已再編譯／抽查，不為純視覺變更重跑玩法測試。

詳 [CAVE_CAPTURE.md](CAVE_CAPTURE.md)。沒有修改第一大關或Debug_Rewind來源。既有修改備份於上述目錄baseline/；未提交／推送／發布。

---

# 2026-11-21 — Chapter Two Flow Audit（最新）

本次從正式章節入口連續驗證五房，修正第三／四房落石時序與彈射衝突、視野／提示、顯示補間。詳 [CHAPTER_TWO_FLOW_REVIEW.md](CHAPTER_TWO_FLOW_REVIEW.md)。

| 檢查 | 結果 | 證據與範圍 |
|---|---|---|
| 編譯／Console | PASS | compile-final.json；最終groundTruth errors=0，compilationFailed=false |
| Cave PlayMode suite | PASS 13/13 | cave-tests-final.json；原11項加安全等待／閃紅／相機可見性、純顯示補間與重生歷史 |
| 正式入口1→5連續路線 | PASS，零死亡 | chapter-start、chapter-room1至5、chapter-transition1至4、chapter-complete.json；所有移動／E/Q／等待都經Step，無中途ResetAt／預清危險物。第五房門剩2.06秒 |
| 生成／引用 | PASS | generation.json / generation.txt；五房missing=0，生成重跑物件數不變；第四、五房生成與調整一致 |
| 原生Game View／frame前進 | PASS，抽查 | stone-warning-final.png、chapter-complete.png；視覺fixture與真正連續路線分開。frame6→18 |
| 格式／變更保護 | PASS | git diff --check；baseline/cave-before.tgz、tracked.patch，既有修改保留 |
| 真人完整鍵盤／新手節奏／實機效能 | NOT RUN | 自動輸入模擬不代表真人反應；未宣稱新手時間或FPS |
| Web／瀏覽器 | NOT RUN | 本輪不重建、不發布、不推送 |

證據：Artifacts/QA/ChapterTwoFlow-20261121/。初次第三房(54.07,21.53)與第四房(73.39,39.52)落石碰撞，在初次json保留；最終修正後完整通過。最後相機純呈現修改後重跑13項suite和可見性畫面，沒有重跑整章。舊37項跨模組結果仍為歷史，本輪未重跑其他suite。

---

# 2026-11-21 — Chapter Two 五房（最新）

本輪新增第四、五房及第二大關流程；詳 [CHAPTER_TWO.md](CHAPTER_TWO.md)。證據 `Artifacts/QA/ChapterTwo-20261121/`，原有修改備份在其 baseline/。

| 項目 | 結果 | 證據／限制 |
|---|---|---|
| Unity 真實編譯 | PASS | compile-final.json，Unity 6000.6.0f1 |
| Cave PlayMode suite | PASS 11/11 | cave-tests-final.json；五房、單一記憶、支架、搭乘、門的固定六秒／防夾／已穿門／暫停／R、實際 Scene 轉場 |
| 第四房核心連續操作 | PASS | room4-route.txt；從上層石像 seed 後實際輸入，5.78 秒錄影，29.24 秒模擬到出口 |
| 第五房核心連續操作 | PASS | finale-route.txt；從分流石像 seed 後實際輸入，7.06 秒錄影，固定六秒門剩 2.06 秒，22.32 秒模擬到出口；未清落石 |
| 普通段 probe | PASS | route-room4/5.txt；26／21 普通段；每房各兩個 no-memory FAIL 為預期記憶門檻，另以上述連續段驗證。分段 seed，落石先引落，並非全關 |
| 生成重跑與引用 | PASS | generation.txt / generation-final.json；五房 missing=0，物件數319/335/445/357/330；只重建4/5/選關，前三房配置保留 |
| 原生 Game View | PASS 抽查 | room4-memory.png、room5-stone-gate.png、chapter-selection.png；設定位置的畫面 fixture |
| 完整五房人工／新手節奏 | NOT RUN | 轉場測試設定終點，不是全路線通關；模擬時長不是初玩時長 |
| Web／瀏覽器 | NOT RUN | 已補明確場景清單，未重建或發布 |

命令在 Tools/Cave/README.md。最後提示／鏡頭／不透明底欄屬呈現修改，重新編譯並檢查實際畫面；沒有重跑玩法 suite。先前 MotorTests 20/20、RewindPlaytestTests 10/10 為前一輪歷史結果，本輪未重跑。零項探索結果不列 PASS。沒有關閉使用者 Editor、推送、部署或發布。

---

# 2026-11-21 — Designer Cave Rooms

環境：Unity 6000.6.0f1、Input System 1.20、現有 Rigidbody2D/Physics2D kinematic motor、Pipeline 0.7.0-exp.1，CLI 1.0.0。新增獨立場景，不重建原本主線。開始時既有 STATUS / TEST_REPORT 的未提交變更與 TECHNICAL_DEBT_AUDIT 均保留；基準備份在 Artifacts/QA/CaveRooms-20261121/baseline/。

| 項目 | 狀態 | 證據／範圍 |
|---|---|---|
| 真實編譯與場景生成 | PASS | Pipeline script recompile_status completed / failed=false；CaveRoomBuilder.Build 經 eval 執行，Unity API 生成實際場景、Prefab、metadata |
| 新關卡測試 | PASS 7/7 | cave-tests.json：三場景／所有 checkpoint、單一記憶／10 秒／錄影死亡選擇、蘑菇不受 Space 放開削弱、尖刺重生、青苔煞停、崩塌與 R、分身引落石／最後尖刺固定、暫停、兩處定格跳台 |
| 角色移動回歸 | PASS 20/20 | motor-tests.json：跳躍、牆頂、單向平台／下穿、寬限與緩衝、殘影承載與阻擋、30/60/120 渲染節奏 fixture |
| 既有倒帶回歸 | PASS 10/10 | rewind-tests.json：既有基礎／進階 debug 能力、方向切換、暫停／重播、移動物件、opt-out、踏板／門 |
| 路線分段檢查 | PASS 92 普通段 + 2 定格段 | route-room1.txt：普通段 29；room2：31；room3：32。兩個 no-memory FAIL 是 Room 1 的預期記憶門檻，另以 BothRoomOneFreezeGapsCanBeClimbed 實際輸入通過。probe*-final.json。每段 seed 起點；Room 3 先用 echo 接口引落石並跑完墜落，不代表無分身可直接通過或整關連續通關 |
| 生成器重跑／引用 | PASS | generation-final.json / generation.txt，三關 object/mechanism 數一致，Missing Script=0，player/echo/camera 必要引用存在 |
| 實際畫面 | PASS（抽查） | room1-start.png、room2-crystals.png、room3-corridor.png、selection.png，關卡使用 Pipeline source=screen；選關以原生 ScreenCapture 的實際 Game View 驗證（selection-native-frame.png）。中後段為畫面檢查而設定角色位置，不作完整遊玩證據 |
| 原有來源保護／格式 | PASS | git diff --check；既有 docs 內容原樣保留，原主線場景、角色 tuning、原素材無修改 |
| 人工完整通關／新手節奏 | NOT RUN | 沒有把逐段 fixture 當作人工完整通關或宣稱初玩時長 |
| Web 成品／瀏覽器 | NOT RUN | 只更新 WebBuilder 的明確場景清單；本次沒有重建 Artifacts/Web 或發布 |

命令（專案根目錄）：

```sh
unity command script recompile
unity command script recompile_status
unity command eval --code 'OneMoreTime.EditorTools.CaveRoomBuilder.Build(); return "done";'
unity command run_tests --mode playmode --filter CaveRoomTests --async_tests
unity command test_status
unity command run_tests --mode playmode --filter MotorTests --async_tests
unity command run_tests --mode playmode --filter RewindPlaytestTests --async_tests
unity command run_script --file Tools/Cave/CaveBuildValidation.cs --entry CaveBuildValidation.Run
# Play Mode，已載入要檢查的 Cave_Room：
unity command run_script --file Tools/Cave/CaveRouteProbe.cs --entry CaveProbe.Inspect
```

過程中曾修正同名 water 變數的編譯錯誤、Sprite Full Rect 設定、蘑菇側下方提前觸發、上下層危險池交疊、懸掛蘑菇被腳下平台阻擋。定格段第二落點本身是蘑菇，測試以實際觸發其彈射作抵達判定；保留真實碰撞／危險判定。

舊 Pipeline 在同一 Editor session 換測試 filter 時，多次回傳 completed/0 tests。這些零項結果不列 PASS；只對本次 agent 啟動、確認沒有未儲存場景的 Editor 使用 unity close --if-saved 優雅關閉，再重新啟動並取得有效 20/20 與 10/10。沒有終止原本使用者 Editor，也沒有更新 CLI／Pipeline。最後的生成器修改僅新增提示星光及水晶平台 Prefab；已重新編譯／生成／驗證引用和重跑一致性，沒有為純視覺修改重跑玩法 suite。

選關的 Pipeline source=screen 擷取曾出現遞迴拼接；同一場景的原生 ScreenCapture.CaptureScreenshot 確認為正常完整 UI，selection.png 使用原生結果，沒有將拼接畫面列為通過。舊 screenshot 命令只擷取 Camera、不含 IMGUI，該張空背景也不是 UI 驗收證據。

詳 Docs/Codex/CAVE_ROOMS.md。易碎地板採死亡／重試重置；regrowDelay>0 可選延時再生。最後交接為 Cave_Select；三個 Room 仍各自獨立。沒有遠端推送、部署或發布。

---

# 2026-11-17 技術債與順暢度檢查

依使用者最新範圍，不審查舊四關玩法，檢查新主線房間、回聲山麓、新版回放、World 1 美術與共用系統。來源 dcc9128。完整結果：TECHNICAL_DEBT_AUDIT_2026-11-17.md。

真實 Unity Editor PlayMode 共 64 項：62 PASS、2 FAIL。失敗為 Room 3 平台場景值 15 秒／生成器與測試 20 秒不一致，以及鍵盤 fixture 未產生 E 的 pressed edge，後者尚不能認定為真人輸入故障。零測試探索嘗試不算通過，script reload 後相關組別才成功執行。

濾鏡首次貼圖生成實測 35.75–39.22 ms。主線／回放同步模擬微量測成本低，但不代表 Player／瀏覽器總幀率。確認缺少回放／平台視覺補間、主線／回放失焦暫停，以及 Web build 遺漏新增 debug scenes。另記錄貼圖可讀副本、DPR、載入、UI、快照配置及維護風險。GetAllocatedBytesForCurrentThread 的 1 MB sanity check 仍回傳 0，未採用零 GC 結論。

證據：Artifacts/QA/TechnicalDebt-20261117/。NOT RUN：新版 Web 建置、瀏覽器 GPU／GC 幀時間、冷啟動、完整新手試玩。未修改玩法、場景、角色數值，未提交、推送或發布本次審查。下一步依報告順序修正並驗證，沒有自動改玩法。

---

# 2026-11-16 Q restarts active replay

Tap Q during playback to restart from time zero in the forward direction, preserving the saved recording and live player/world. Holding Q still records a replacement after 0.5 seconds. Both debug tiers supported. PASS: Unity compilation; replay suite 10/10 including mid-forward/backward restart, preserved memory/player and existing hold behavior; git diff --check. First runner returned stale running status after exiting; retry passed. Evidence: Artifacts/Logs/replay-restart-tests.json. Manual keyboard playtest NOT RUN.

# 2026-11-16 Replay playhead marker

Added a warm cream circular playhead with a dark amber outline at the timeline cursor. It follows existing clamped progress in forward/backward playback and fast rewind, and stays still while held/paused. Both debug tiers use it. Display-only indicator; no drag seeking added. PASS: Unity compilation, git diff --check. No gameplay tests rerun for this drawing-only change; manual visual playtest NOT RUN.

# 2026-11-16 Replay bar placement

Replay timeline thickness increased from 4 to 10 UI pixels; y moved from 458 to 486, leaving 7 pixels above the gameplay viewport bottom/footer. Applies to both debug replay tiers; amber styling and width retained. PASS: git diff --check. Layout-only change; no gameplay tests rerun.

# 2026-11-16 Fast-rewind tint fix

RewindPlaytest.Pose now uses the shared amber ReplayColor during the fast world rewind instead of the leftover cyan tint. Live goat returns to white after rewind. Applies to both basic/upgraded debug entries. PASS: Unity compilation, git diff --check, replay suite 9/9 including rewind tint and restored normal color assertions. Initial targeted test runner failed to report completion; full-suite retry passed. Evidence: Artifacts/Logs/rewind-tint-test.json. NOT RUN: manual visual playtest.

# 2026-11-16 Faster recording and warm minimal replay UI

Both replay tiers now charge in 0.5 seconds. Recording film strips are 42 UI pixels high (was 24), travel at 180 pixels/second (was 28), and reveal with a soft left-to-right fade over 0.16 seconds. Header shifted down to avoid the thicker strips. Timeline reduced to only a warm amber track/fill, matching the thin trace and afterimage. Past lens unchanged per clarification.

PASS: Unity compilation; RewindPlaytestTests 9/9 including 24-tick/25-tick hold boundary and warm ghost/trace assertions; git diff --check. First runner attempt hit an Editor Play mode state error; retry from Edit mode passed. Evidence: Artifacts/Logs/replay-warm-ui-tests.json. Recording and playback screenshots inspected in Artifacts/Logs/replay-warm-captures. Final strip seam cleanup compiled. NOT RUN: human full-speed input/animation playtest. Playtest entries: Debug Mode 06 Basic Replay / 07 Upgraded Replay.

# 2026-11-16 Past lens presentation

EchoFoothills F era switching now triggers a 0.36-second circular glass lens animation (expanding into past, contracting into present). Past view has subtle warm tint, fine grain and edge darkening beneath the HUD. Collision switches remain immediate; blocked switches do not trigger the effect. Respawn clears the effect; pause freezes its fixed-step clock.

PASS: Unity compilation (zero errors/warnings), PastLensTransitionAndRespawn 1/1, git diff --check. Evidence: Artifacts/Logs/past-lens-tests.json. Keyboard regression filter returned zero tests, so NOT RUN. Captured game-view images in Artifacts/Logs/past-filter-captures; static visuals inspected, full-speed human animation/keyboard playtest NOT RUN. Final rim-opacity correction compiled successfully. Try Main Menu > Debug Mode > 05 EchoFoothills, collect the lens and press F.

# 2026-11-16 Separate basic and upgraded replay

Main Menu > Debug Mode now offers 06 Basic Replay and 07 Upgraded Replay. Both use Debug_Rewind with separate ability tiers; basic supports forward playback and endpoint persistence, while upgraded adds Left Shift reversal/hold pause. `ReplayUpgradeUnlocked` defaults false; `UnlockReplayUpgrade()` is the explicit later-pickup hook. No later-game pickup location or cross-room progression persistence was assigned.

PASS: Unity compilation, 9/9 live RewindPlaytestTests, git diff --check. New tests exercise both real SceneFlow entry routes, basic ignoring Shift, unlocking on the existing recording, and no upgrade leakage on reload. Evidence: Artifacts/Logs/replay-tier-tests.json. NOT RUN: manual menu/keyboard playtest. Next: user playtest of entries 06 and 07.

# 2026-11-16 Hold Left Shift to pause replay

In Debug_Rewind, Left Shift immediately stops the replay cursor while held; the player/world keep simulating and the echo stays active. Release a hold to resume the same direction. A quick tap under 0.25 seconds toggles direction on release. HUD/timeline show PAUSED.

PASS: Unity compilation with zero errors/warnings; live Pipeline RewindPlaytestTests 7/7 passed, including held cursor/pose, continued moving-platform simulation, and resuming both directions. Evidence: Artifacts/Logs/rewind-hold-tests.json. PASS: git diff --check. NOT RUN: human keyboard playtest. The initial test-launch permission review timed out; the permitted retry succeeded. Next: user playtest via Main Menu > Debug Mode > 06 Rewind.

# 2026-11-16 Persistent bidirectional replay

Debug_Rewind afterimages now stay active at the final frame, including support and pressure-plate interaction. Left Shift toggles forward/backward from the current cursor and resumes from a held endpoint; it never loops automatically. The timeline shows direction/HELD. Hold Q still overwrites after 1 second. Entry: Main Menu > Debug Mode > 06 Rewind.

PASS: live Unity compilation (0 errors/warnings); `unity command run_tests --mode playmode --filter RewindPlaytestTests --async_tests` plus `test_status`: 6/6 passed. Coverage includes mid-playback reversal, both exact endpoints, persistent plate/gate, pause, overwrite and world rewind. Evidence: Artifacts/Logs/rewind-direction-tests.json. PASS: git diff --check. NOT RUN: human keyboard playtest or Web build. Next: user playtest.

# 2026-11-15 Rewind presentation validation

PASS: live Unity Pipeline `run_tests --mode playmode --filter RewindPlaytestTests --async_tests`, followed by `test_status`: 5 total, 5 passed. Updated checks cover the 1-second threshold, charge state, hidden ghost support renderer, and replay progress freezing during pause and reaching 1 at completion. Evidence: Artifacts/Logs/rewind-presentation-tests.json.

PASS: final `recompile_status` completed with failed=false and errors=[] after a domain-reload connection interruption. PASS: live Game view inspection at 1280x720 of charge circle, recording film strips/filter, subtle trace and mid-playback timeline. Fixed ring placement and stale footer rendering found during inspection. Captures: Artifacts/Logs/rewind-presentation-captures/captured-assets/Logs/rewind-{charge,recording,playback}.png. Visual checks use scripted simulation steps, not human keyboard playtesting. NOT RUN: Web build/browser validation.

# 2026-11-14 Rewind playtest

PASS: `unity run /Users/wesley/Documents/GitHub/Goat-Game --editor-version 6000.6.0f1 --no-tail --log-file Artifacts/Logs/rewind-debug-build.log -- -executeMethod OneMoreTime.EditorTools.RewindPlaytestBuilder.Build` completed with exit 0 after handling batch mode's initial untitled scene. The real Editor produced Debug_Rewind.unity, its material/metadata and enabled Build Settings entry.

PASS: `unity test /Users/wesley/Documents/GitHub/Goat-Game --editor-version 6000.6.0f1 --mode PlayMode --filter OneMoreTime.Tests.RewindPlaytestTests --output Artifacts/Logs/rewind-debug-tests.xml --format json`: 5 executed, 5 passed. Tests exercise the 1.5-second threshold, release of the initiating hold, overwrite during playback, persistent path, multi-tick reverse, restoration at the current recording start, crate/platform reversal, `affectedByRewind=false`, paused clock, 501-frame/10-second cap, playback expiration, and ghost-operated plate/gate without live-player teleporting.

PASS: same command with filter `OneMoreTime.Tests.MotorTests` and output `Artifacts/Logs/rewind-motor-regression.xml`: 20 executed, 20 passed. PASS: git diff --check. NOT RUN: manual keyboard playtesting, rendered UI inspection, Web build/browser validation. These results do not supersede the older unrelated Room 3 regression failures.

---

# 2026-11-03 Open upper boundary regression

PASS: `unity run ... -executeMethod OneMoreTime.EditorTools.MainRoomContentBuilder.RemoveMainRoomCeilings` saved all four main scenes using Unity 6000.6.0f1. PASS: `unity test ... --mode PlayMode --filter OneMoreTime.Tests.MainRoomTests` executed 2 tests, 2 passed, 0 failed. `EveryMainRoomHasOpenTopAndBoundedCamera` loaded Main_Room01, Main_Room02, Main_Room03 and Main_LiftLanding, confirmed no ceiling object, placed the goat above the visible frame, and confirmed the camera top stayed at or below `roomBounds.yMax`. `RoomOneRouteCheckpointPitAndExit` also passed. Evidence: `Artifacts/Logs/open-top-main-room-tests.xml`. NOT RUN: human playtest or Web build.

---

# 2026-11-03 Upstream PR validation

Target: cpcap1214/Goat-Game main, from W35L3YL0/Goat-Game. Includes existing commit ee84146 plus the explicit EchoFoothills debug-menu label and current documentation updates. Original tutorial/EchoFoothills scenes remain preserved.

Latest real Unity VerticalRoomTests: 7 executed, 5 PASS, 2 FAIL (Artifacts/Logs/room3-pr-tests.json). HeldKeyboardMovementSurvivesShutter failed at line 23 (expected Snapping=true). SharedPlateControlsIndependentThreeAndTwentySecondTimers expected 20 but the current serialized scene has releaseDelay=15. UpperRouteExceedsDirectSingleFreezeJumpReach PASS. Preserve the current scene state for review; do not claim all tests pass. Earlier entries describe previous validation snapshots. No full-route/manual/Web validation in this PR preparation.

---

# 2026-11-03 EchoFoothills visible in Debug Mode

Renamed the existing fifth Debug Mode entry to `05 EchoFoothills / 回聲山麓`. It continues to call SceneFlow.LoadChapter and load Chapter01_EchoFoothills. Original scene is retained in Build Settings; its F filter toggle, E/Q memory and X interaction logic remain intact. PASS: Unity recompile_status completed, no errors, compilationFailed=false. PASS: static routing/build-settings inspection and git diff --check. NOT RUN: clicking the menu in a manual playtest.

Prior Room 3 黑板 9 update is saved: high grass y=31/32, new left wood step x=3..5 at y=27.5, upper timed platform y=35 with 20 seconds, right step y=36. Lift remains y=39. Lower objects preserved (Artifacts/Logs/room3-board9-preservation.json). Initial tests: 6 PASS, 1 FAIL because the new geometry assertion read empty bounds from a disabled collider. Assertion corrected to use transform/size; compiled, but rerun pending after conversation interruption. No claim of completed full-route or shortcut playtest. Evidence: Artifacts/Logs/room3-board9-tests.json.

---

# 2026-11-03 itch.io first-half Chapter One release

User explicitly authorized packaging and publishing the currently pulled fork version. Source HEAD: ee84146713fbd4ff13828d4376572330e7769dc6 (W35L3YL0/Goat-Game main). Built with Unity CLI using OneMoreTime.EditorTools.WebBuilder.Build, Unity 6000.6.0f1. Includes MainMenu, legacy levels, Chapter01_EchoFoothills, Main_Room01/02/03 and Main_LiftLanding.

PASS: Web build Succeeded, 0 errors, 1 warning, 78,011,615 output bytes. ZIP root index.html, four Build resources, ThirdPartyNotices.txt, CRC and byte-for-byte comparison passed. Package: Artifacts/itch-release/Goat-Tower-Again-Web-20261103.zip, 40,182,500 bytes, SHA-256 328b19029f69c021e012ff1efac432c4ff60250c8c3b7e2f58f2cbe89a74bd85. Local browser verified main menu -> opening skip -> Main_Room01 and keyboard movement. Full new-room traversal NOT RUN.

Uploaded to existing public https://cpcap.itch.io/goat-tower-again, selected the new ZIP for browser play and hid the September ZIP as a recoverable backup. PASS: logged-out public-browser Run game, menu, opening skip, new Main_Room01 and keyboard movement. Screenshot: Artifacts/Logs/itch-live-20261103.png. Updated page description to first-half Chapter One demo and status to In development. Evidence: Artifacts/Logs/itch-build-20261103.log, itch-package-20261103.json. No Git push.

---

# 2026-11-03 Room 3 upper route — 黑板 8.png

Updated only the route above the y=22 timer/checkpoint terrace. Existing terrace, plate, statues, lower platforms, shuttle, pit/death threshold and entrance remain intact. One dot spacing is one unit. Added grass ledges x=2..4/y=25, x=9..11/y=25, x=5..8/y=29 and x=12..14/y=30. The existing plate controls both the relocated 3-second platform x=16..18/y=25 and new 15-second platform x=18..20/y=33. Pressure holds each at its own full time; release counts down independently. Counters remain small, centered and hidden at zero. No red lines or tips were added.

Upper right step is x=23..24/y=35; exit floor and gate plate rise to y=39; room ceiling rises to y=44. Lift dock is (31,39), retaining the user's previous +2 horizontal shift. Original cliff collider remains unchanged; a 6-unit extension adds the new top. Grass remains one-way with decorative dirt pillars. Existing upward lift transition retained.

The scoped Unity builder UpdateRoomThreeUpperSection saves only Main_Room03 and is safe to rerun; full generation shares UpperRoute. ApplyRoomThreePolish now preserves the lift height. Open Assets/_OneMoreTime/Scenes/Main_Room03.unity and press Play. Editor menu: Tools > One More Time > Update Room 3 Upper Section.

PASS: actual Unity compilation and saved scene generation. Recompile polling briefly lost transport during domain reload; scene eval and PlayMode tests subsequently executed successfully. PASS: VerticalRoomTests 6/6, including independent 3/15-second timers, shutter keyboard continuity, lower shuttle, checkpoints/death and raised lift transfer. Evidence: Artifacts/Logs/room3-upper-tests.json. PASS: serialized comparison confirms 12 existing objects and all their own components unchanged, including original cliff collider (room3-upper-preservation.json). PASS: git diff --check. NOT RUN: complete new-route traversal, manual playtest or Web rebuild. No runtime gameplay scripts changed in this update; no push/publication.

---

# 2026-11-03 Room 3 cleanup and shutter input fix

Removed Room 3's red control cables and all gameplay tip boxes (including checkpoint/drop-through/ability hints). Plate links still function. Moved the entire lift and gate/rails exactly +2 X, dock (29,33) → (31,33), leaving its plate in place. Countdown is centered over the wooden platform's visible middle, character size .13 → .065, and its text object is hidden with empty text at zero. Updated both the scene and generator; ApplyRoomThreePolish patches only the requested objects/settings without regenerating the layout.

Fixed main-game shutter movement interruption: MainRoom no longer calls the release-all-keys reset suppression during a shutter. KeyboardPlayerInput polls held movement/Space continuously while discarding action edges during the pause. Held movement resumes, direction changes/releases during the shutter are honored, and held E does not retrigger. Legacy reset/pause/death suppression remains unchanged.

PASS: Unity compile verified through recompile_status (completed, no errors, compilationFailed=false); initial polling disconnected during domain reload. PASS: real Editor ApplyRoomThreePolish saved Main_Room03 with backups. PASS: VerticalRoomTests 5/5, including Input System keyboard events through MainRoom.Update/FixedUpdate for hold/reverse/release/E-no-repeat, presentation assertions (no tips/cables, lift x=31, centered smaller hidden-zero counter), countdown, shuttle, statues/death and lift transition. Evidence Artifacts/Logs/room3-polish-tests.json. PASS: git diff --check. NOT RUN: new Web build, full-layout traversal or manual keyboard playtest.

Scene: Assets/_OneMoreTime/Scenes/Main_Room03.unity. Runtime: PlayerInput.cs, MainRoom.cs, RoomPlatform.cs. Builder: MainRoomContentBuilder.cs. No publish/push.

---

# 2026-11-03 Room 3 replaced with IMG_8884.jpg

Replaced the draft with the user's dot-grid drawing: width 32, upper cliff y=33, pit x=19..24, four grass ledges, two grayscale goat checkpoint statues, wood steps, a plate-driven vertical shuttle (top y=5↔10), a 3-second release-delay platform at y=24.5 and the plate-gated upward lift. Red control cables and pale yellow track indicate connections. Grass remains textured/one-way/drop-through with decorative, non-colliding dirt pillars. Death areas remain invisible; Room 1/2/3 thresholds are now -8.5/-4.5/-6.5 so the player falls out of view before respawning.

RoomPlatform advances on MainRoom's fixed clock. PlayerMotor2D owns all rider displacement, including rising/descending relative landings, jump-off without inherited speed and Down+Space. Plate pressure from player or grounded frozen goat holds the timed platform at 3.0; release counts down, re-press refills, zero disables collision and dims art. Shutter/pause stop both motion and countdown. Retry/death retain the copy and reset mechanism state before reevaluating pressure. Both statues illuminate green and respawn uses the newest activated checkpoint. Lift/arrival transition retained.

PASS: real Unity compile (`recompile_status`: completed, failed=false, compilationFailed=false). Initial status transport dropped during domain reload; subsequent status verified success. PASS: `unity command eval 'OneMoreTime.EditorTools.MainRoomContentBuilder.BuildRoomThreeLayout(); return "Room 3 reference layout saved";' --timeout 120000 --format json`. Scene generation uses Unity APIs and backs up managed scenes. PASS: VerticalRoomTests 4/4: shuttle both directions/jump/drop/retry, timer hold/release/recharge/shutter pause/expiry, two statues/offscreen death/respawn, final plate/lift/upward arrival. PASS: MotorTests 20/20, including legacy echo carrying, collision, jumping and one-way/drop-through. Total 24 PASS. The first MotorTests attempt discovered zero tests; requesting EditorUtility.RequestScriptReload refreshed discovery and the final 20 tests executed.

Evidence: Artifacts/Logs/room3-layout-tests.json, room3-motor-regression.json, room3-preview.png. PASS: one rendered layout review and git diff --check. NOT RUN: full traversal of the new sketch, manual keyboard playtest, Web/browser rebuild. Mechanism tests use explicit starting-position fixtures; do not treat the draft room's previous full-route success as validation of this layout. No gaps were silently shortened.

Play: Assets/_OneMoreTime/Scenes/Main_Room03.unity. Full geometry/legend in ROOM_LAYOUTS.md. New runtime files: RoomPlatform.cs, RoomCheckpoint.cs; updated MainRoom, RoomMechanisms, PlayerMotor2D and MainRoomContentBuilder. Existing opening/tutorials preserved. No publish/push. Next action is user playtesting this actual layout; the next room remains an empty lift arrival.

---

# 2026-11-03 Shared backgrounds, lift/wood art, grass blades, Room 3

Completed all five requested items, including the optional-last vertical room. Rooms 1–3 and the arrival landing share the tutorial mountain/forest artwork with vertical/horizontal scenery motion. Room 1 grass platforms use tiled grass/roots and irregular individual grass blades; collision dimensions and decorative dirt pillars are preserved. Original pixel PNGs and reusable OldMountainLift/WoodenPlatform prefabs were generated through Unity APIs.

Room 3 connects from Room 2: checkpoint at y=5, frozen-goat plate activates a y=7.5 shelf, a frozen-copy jump bridges y=10 to y=14.5, upper shelves lead to y=19.5. Final plate opens the lift entrance; a frozen goat can keep it open. Boarding latches the ride, locks movement, closes the gate and moves cabin/passenger upward 7 units before fading into Main_LiftLanding. Arrival animates upward from below and releases the goat onto an empty safe floor awaiting the next layout. Shutter is already unlocked in Room 3. Existing intro/tutorial scenes were not regenerated.

PASS: final `unity recompile --format json` returned zero errors/warnings and compilationFailed=false. PASS: `unity command eval 'OneMoreTime.EditorTools.MainRoomContentBuilder.Build(); return "Final art and rooms saved";' --timeout 120000 --format json` saved sprites, prefabs, real scenes and Build Settings. PASS: `run_tests --mode playmode --filter VerticalRoomTests --async_tests` 2/2 (full input-driven climb and upward scene transfer; plate/gate and replacement-release check). PASS: MainRoomTests 1/1, full Room 1 route/camera/checkpoint/pit/exit regression. PASS: rendered art review, git diff --check. Evidence: Artifacts/Logs/vertical-room-tests.json, main-room-art-regression.json, room3-preview.png, lift-landing-preview.png.

NOT RUN: separate ShutterTests regression attempts returned zero tests; recorded in shutter-art-regression.json, not a pass. Previous shutter tests remain historical evidence. No new Web/browser build, human keyboard/audio playtest, or Room 2 pit crossing test. Its exact 9-unit layout is retained.

An automatic approval review briefly rejected editor_stop as if it terminated Unity. Source inspection of Pipeline PlayModeCommands.cs:28–38 proved it only sets EditorApplication.isPlaying=false; retry with that evidence was approved. Editor was never terminated. No remaining approval block, remote push or publication.

Play directly: Assets/_OneMoreTime/Scenes/Main_Room03.unity. Regenerate: Tools > One More Time > Build Main Room Art and Room 3. Art: Assets/_OneMoreTime/Art/MainRooms; reusable prefabs: Assets/_OneMoreTime/Prefabs/OldMountainLift.prefab and WoodenPlatform.prefab. Detailed dimensions/design notes: ROOM_LAYOUTS.md. Next room remains an empty arrival landing pending user layout.

---

# 2026-11-02 Room 2 dot-grid layout and Shutter

Implemented Main_Room02 with 1 unit per adjacent dot: 5-unit rise, 8-unit checkpoint plateau, 9-unit invisible pit, purple pickup and gray goat checkpoint. Room 1 transitions to Room 2; opening and independent tutorials preserved. Camera width remains 20 units.

Latest user correction: every E immediately replaces the old frozen goat at the current position/pose, without resetting player, velocity, checkpoint or level. A 0.32-second dark shutter blink and click pauses room simulation; white flash removed. Frozen goat remains visible; its support marker is invisible. Death/R retain the snapshot and unlock.

PASS: `unity recompile --format json`, zero errors/warnings. PASS: `unity command eval 'OneMoreTime.EditorTools.RoomTwoBuilder.Build(); return "Room 2 updated";' --timeout 120000 --format json`; saved scene and build entry through real Editor. PASS: `unity command run_tests --mode playmode --filter ShutterTests --async_tests --format json`, 2/2. Tests verify lock/pickup, exact immediate replacement, pause position/velocity, first 5-unit rise, checkpoint, death/R persistence, invisible support and Room 1 transition. Evidence: Artifacts/Logs/shutter-tests.json, room2-generation.txt, room2-preview.png.

NOT RUN: full Room 2 pit traversal (9-unit gap and low ceiling raise a reachability concern; exact layout preserved pending user preference). Exit animation test deliberately starts on the far bank, not a full solution. NOT RUN: additional MainRoomTests filter returned zero tests; evidence room1-shutter-regression.json. NOT RUN: new Web build, browser and manual keyboard/audio playtest. No publish or push.

Open Assets/_OneMoreTime/Scenes/Main_Room02.unity and press Play, or proceed from Room 1. Details: ROOM_LAYOUTS.md. Room 3 remains unspecified.

---

# 2026-11-02 下方向鍵＋跳躍穿下草平台

KeyboardPlayerInput 新增 DownArrow＋Space 單次 drop 事件；PlayerMotor2D 僅在站立於 OneWayPlatform 時暫時忽略該 Collider、清空起跳緩衝與 coyote，不向上跳。下降仍碰撞其他平台／地面，離開原平台或 ResetAt 後恢復碰撞。不修改世界 Collider 的 enabled，避免影響其他角色。草平台上新增對應按鍵提示，README 與 ROOM_LAYOUTS 同步。

PASS：Unity CLI recompile，0編譯錯誤。PASS：Pipeline `run_tests --mode playmode --filter MotorTests --async_tests`，20/20（含穿下後落到下一平台、跳回原平台、重置恢復、實體地板與既有承載回歸）。結果 Artifacts/Logs/drop-through-motor.json。NOT RUN：Pipeline 個別方法與 InputTests 類別篩選均回傳 total=0，不視為通過；新按鍵測試已加入，保留 Artifacts/Logs/drop-through-input.json。
NOT RUN：Web 建置與人工按鍵試玩。無場景布局或資產引用變更，不需重建房間。未推送或發布。

---

# 2026-11-02 待處理布局已套用，鏡頭寬20單位

先前 automatic approval usage limit 阻擋已解除。Unity 真實 Editor 已重新生成並保存 Main_Room01，包含全部待處理布局：場寬76.4、坑寬4.4、平台5.3/7.3/9.8、出口12.4、主線跳高3、草平台由下可穿越、教學式跟隨鏡頭。最新鏡頭水平寬20單位取代先前10單位要求。

PASS：`unity run . --no-tail --log-file Artifacts/Logs/room1-resize.log -- -executeMethod OneMoreTime.EditorTools.MainRoomBuilder.Build`。PASS：`unity test . --mode PlayMode --filter 'OneMoreTime.Tests.MainRoomTests;OneMoreTime.Tests.MotorTests' --output Artifacts/Logs/room1-resize-tests.xml --format json`，19/19、0失敗。包含新版整關真正馬達通關、坑死亡／存檔、出口動畫、20單位視寬斷言、單向平台由下穿越與下降著地，以及既有角色碰撞／承載測試。

PASS：Unity 渲染入口預覽 Artifacts/Logs/room1-preview.png 與 git diff --check。新 MainRoomPlayerTuning 資產與 meta 由 Unity 生成，教學共用 PlayerTuning 保持原數值。
NOT RUN：Web重建／瀏覽器與人工整關試玩。沒有推送或發布。

---

# 2026-11-02 Room 1 尺寸／鏡頭／單向平台修訂（來源完成，場景待生成）

最新使用者修訂取代上一輪高度要求：跳高3單位、三草平台依前一層 +2.5/+2/+2.5、全場寬度2倍、鏡頭水平10單位。使用者已確認坑寬維持4.4、出口y=12.4。場寬76.4、地面第二層y=2.8、草平台y=5.3/7.3/9.8；入口／石像／提示／出口與邊界同步更新。

MainRoom 改為教學式固定步插值、前視跟隨、邊界限制與入出場鎖鏡；主線獨立 PlayerTuning（jumpSpeed=14.178182），不改教學共享資產。OneWayPlatform marker 由 PlayerMotor2D BoxCast 過濾，僅下降且腳底原在平台頂上時碰撞；普通實體地形及舊關不加此 marker。新增單向平台驗證案例，更新主線路線測試。

PASS：Python 以相同0.02秒半隱式積分計算，最高3.000000、同高度落地跑動5.28／靜止起跳5.04單位、滯空0.88秒。碰撞尺寸0.7寬×1高。PASS：git diff --check。
BLOCKED：Unity Pipeline 已找到 running Editor，但後續命令被 automatic approval review 以 usage limit 拒絕；沒有繞過拒絕。最新場景生成、Unity編譯／PlayMode／渲染全部 NOT RUN。現有 Main_Room01.unity 尚為前一次布局，不宣稱已更新。待工具可用或使用者在 Editor 執行 Tools > One More Time > Build Main Room 1，再跑 MainRoomTests 與 OneWayPlatformPassesUpwardAndSupportsDescendingFeet。未推送／未發布。

---

# 2026-11-02 隱藏坑底死亡區

依使用者要求，從 Room 1 生成器移除 Pit danger 紅色條與 Pit ember 裝飾。MainRoom 的 deathY 與死亡／檢查點重生邏輯不變。

PASS：Unity CLI 真實 Editor 重新生成與保存；場景不再包含 Pit danger／Pit ember，deathY 仍為 -3.1。命令：`unity run . --no-tail --log-file Artifacts/Logs/room1-invisible-pit.log -- -executeMethod OneMoreTime.EditorTools.MainRoomBuilder.Build`。PASS：git diff --check。NOT RUN：此次純視覺移除，未重跑玩法測試或 Web 建置。

---

# 2026-11-02 檢查點石像改為灰階玩家

依使用者要求，Room 1 石像改用現有玩家 idle 第 0 幀、同一縮放與腳底 pivot，移除積木造型與底座。專用 CheckpointGrayscale shader 即時轉灰階，原玩家圖檔不變。綠眼仍由既有檢查點狀態控制，位置對齊 idle sprite 的眼睛。

PASS：Unity CLI 真實 Editor 生成／編譯與 RenderPipeline 渲染，目視 room1-preview.png 確認石像為玩家灰階圖。命令：`unity run . --no-tail --log-file Artifacts/Logs/room1-statue.log -- -executeMethod OneMoreTime.EditorTools.MainRoomBuilder.Build`。PASS：git diff --check。NOT RUN：此次僅視覺替換，未重跑關卡路線或 Web 建置。

---

# 2026-11-02 主線 Room 1：使用者手繪布局

已實作 `Assets/_OneMoreTime/Scenes/Main_Room01.unity`，開始旅程保留攝影大賽開場，完成／略過後接入新房間。Tutorials 五個既有關卡保持獨立且可進入。

Room 1：固定全房鏡頭／等比留邊、淡入與自動走入、A/D／方向鍵移動提示、Space 跳躍提示、山羊石像接近存檔與綠眼、落坑死亡回檢查點、三個草平台與無碰撞背景土柱、上層出口走出鏡頭並淡出。沿用原 PlayerMotor2D 與數值，沒有改記憶玩法。Room 2 未指定，淡出後顯示 To be continued；`nextRoomScene` 留空，供之後銜接。

生成器 `Assets/_OneMoreTime/Editor/MainRoomBuilder.cs` 使用 Unity API 保存真正 Scene／meta，僅管理 Room 1 Managed 根物件。新房間使用獨立 unlit sprite 材質，修正預設 lit 材質預覽出現錯誤貼圖的問題；沒有改使用者原 URP 設定。Build Settings 加入遊戲入口、教學及 Room 1，保留 SampleScene；WebBuilder 也包含新房間。

PASS：Unity CLI `unity run . --no-tail --log-file Artifacts/Logs/room1-build.log -- -executeMethod OneMoreTime.EditorTools.MainRoomBuilder.Build` 真實 Editor 編譯／生成。
PASS：`unity test . --mode PlayMode --filter 'RoomOneRouteCheckpointPitAndExit;MainJourneyKeepsIntroAndLoadsRoomOne;TutorialMenuLoadsAllFiveExistingLevels' --output Artifacts/Logs/room1-tests.xml --format json`，3/3。含實際 motor 輸入走完整路線、綠眼、落坑重生、淡出走出邊界，無傳送到終點；主選單開場接 Room 1、五個教學入口也通過。最終材質修正後重做生成／渲染，未重複無關機關測試。
PASS：目視 `Artifacts/Logs/room1-preview.png`（Unity RenderPipeline 渲染，非手繪模擬）。PASS：`git diff --check`。

初次生成因 batch 啟動的未命名場景不能加法建場而失敗，已限定 batch 模式先開 MainMenu 解決。初次路線測試從中層平台正下方起跳被頂住，改為由最低平台右側跳上後正常通過；沒有為測試降低碰撞或更改角色能力。
NOT RUN：人工鍵盤整關試玩、遊戲 HUD 視覺檢查、Web 建置／瀏覽器。此次依使用者要求僅進行必要路線驗證，不做完整舊關回歸。

標記 0–6 的後續共用規則及配置見 `Docs/Codex/ROOM_LAYOUTS.md`。下一步等待 Room 2 布局。未推送或發布。

---

# 2026-11-02 教學區與主線分離

使用者要求現有關卡移至主選單獨立教學區；新主線暫留空，等待後續布局指示。MainMenu 新增「教學關卡 / Tutorials」，可個別進入 L01–L04 與 Chapter01_EchoFoothills。原場景路徑、生成器、機關及關卡串接保留；沒有搬動資產或重建關卡。

「開始旅程」保留完整攝影大賽 OpeningCinematic。自然播完、逐句完成或略過後，顯示無關卡的主線等待畫面，可按 Esc／按鈕返回主選單；不再自動載入回聲山麓。等待畫面使用 MenuScreen 狀態，沒有新建主線關卡或擅自設計布局。主選單手冊顯示時停用背後按鈕，避免點穿。

PASS：Unity CLI 真實 Editor 編譯與 PlayMode 2/2（`unity test . --mode PlayMode --filter 'MainJourneyKeepsIntroAndEndsWithoutLoadingATutorial;TutorialMenuLoadsAllFiveExistingLevels' --output Artifacts/Logs/tutorial-menu.xml --format json`）。驗證開場建立、主線等待畫面無場景跳轉、回選單可重新播放，以及五個教學選項各自載入原場景與相應控制器、最後返回 MainMenu。PASS：`git diff --check`；原五個關卡及開場腳本無修改。

先前誤把新流程測試放在 EditMode，因執行期 cinematic 的 Destroy 呼叫而 FAIL；已將該測試移到 PlayMode 後通過，沒有更動開場內容。該次既有四項 OpeningTests（27秒、逐句推進、略過、素材）全部 PASS；歷史失敗報告 Artifacts/Logs/tutorial-opening.xml 保留。

NOT RUN：本次未手動目視新版選單、未重跑完整機關回歸或 Web 建置。互動 Editor 的 Pipeline server 未連上；改用 Unity CLI batch 真實 Editor 執行測試成功，不將其當作人工試玩。下一步：等待使用者提供主線布局。沒有推送或發布。

---

# 2026-11-01 修正啟動需求：先顯示開始畫面

使用者澄清要先顯示開始畫面，不要自動進攝影大賽。已撤回 MenuScreen.Awake 的自動 StartJourney，恢復按「開始旅程」／Enter 才播劇情；本機 playModeStartScene 仍指向 MainMenu，避免從第一大關直接啟動。下方上一輪自動播放紀錄已被本修訂取代。

PASS：Unity CLI recompile 完成、0編譯錯誤；真實 Editor 進 Play 後 MainMenu 存在、ending=false、opening=null，確認等待開始操作。Unity 留在開始畫面供使用者操作。NOT RUN：本輪未重跑完整劇情／關卡回歸或 Web 建置；未推送。

---

# 2026-11-01 啟動直接播放劇情

原因：Editor 目前開啟 Chapter01_EchoFoothills 且 playModeStartScene 為空，按 Play 直接進關卡；MainMenu 原先還需按開始旅程才播劇情。

修改：MenuScreen.Awake 在非結尾入口自動 StartJourney，直接播攝影大賽，結束後沿用 LoadChapter。透過 Unity CLI／Pipeline 將本機 Editor 的 playModeStartScene 設為 MainMenu 並開啟該場景；此覆寫是本機 Editor 設定，不是新機 Clone 的預設，其他協作者開 MainMenu 按 Play 即可。直接試玩關卡時需清除本機覆寫。未改角色／記憶／關卡數值。

PASS：`unity recompile --format json` 0 errors、0 compilation warnings；真實 Editor Play 後 wait_for 確認 frameCount 前進，讀取 opening 非空且自動播放到 5.57 秒，攝影大賽截圖已目視（Artifacts/Logs/start-opening.png）。不輸入略過／下一句，自動播放後 wait_for 找到 NostalgiaChapter，active scene 確認 Chapter01_EchoFoothills；證據 Artifacts/Logs/opening-auto-transition.json。測完停止 Play，回到 MainMenu 待使用者按 Play，runInBackground 還原 false。

工具限制：CLI 回報現有 Pipeline 使用舊指令名稱；重編譯時出現工具相容性 console 記錄，本次不升級套件。不將其當成遊戲例外或宣稱 Console 全空。NOT RUN：全玩法回歸、Web 重建、瀏覽器測試；未 commit／push 本輪改動。

---

# 2026-11-01 GitHub 公開協作交接

使用者授權同步目前專案到 GitHub，並改為 public，不需邀請協作者。新增根目錄 CONTRIBUTING.md 與 README 入口，提供 Unity 6000.6.0f1、從零 Clone／Fork、關卡分工與 PR 流程。保留既有玩法、場景及全部未提交的第一大關成果；不在本輪改寫關卡編輯器。

PASS（本機交付檢查）：`git ls-files -co --exclude-standard` 檔案清單與 Python 檢查顯示資產 .meta 完整、無被追蹤的快取／建置輸出、無本機路徑套件依賴；最大檔案約11.4 MiB。以 `git rev-list --objects --all`／`git cat-file --batch` 掃描既有1599個歷史blob及目前檔案，常見私鑰與token樣式未命中；此為有限樣式檢查，不宣稱全面安全稽核。Unity 原有 Force Text 與 Visible Meta Files 設定已確認。

NOT RUN：本輪未重新執行 Unity 編譯、PlayMode 或新手試玩；歷史測試結果不代表全新電腦驗證。關卡生成器重建會覆蓋 managed 內容，且機關含硬編碼座標，已明列於交接教學。下一步由協作者首次匯入／試玩並在 Fork 提交設計；GitHub 遠端與全新 Clone 檢查結果見下。

PASS（遠端交付）：`a316ef9` 已推送至 `origin/main`；`gh repo edit --visibility public` 後遠端為 PUBLIC。停用 Git 全域設定與 credential helper 的全新 `git clone --depth 1` 成功，1584個追蹤檔案 SHA-256 與工作區逐檔一致；無憑證 `curl` 查詢 GitHub API 回傳 `private: false`。Python urllib 的 API 檢查曾因本機 CA 憑證失敗，改以保留 TLS 驗證的 curl 完成，未停用憑證驗證。全新 Clone 未開啟 Unity，不代表已通過新機匯入／編譯。

---

# 2026-10-31 踏板出口鏡頭與晴空背景

使用者回報第一個踏板拉遠後，通過障礙會看不到山羊，且背景與主角顏色接近。

已修正：NostalgiaChapter 的定格庭院／錄影機關鏡頭，以連續權重進出廣角構圖；離開機關時逐漸回到跟隨，並依相機實際 aspect 限制角色在畫面中央安全區。原先第一區固定 x=92 直到玩家 x=121，導致出口前出框。現在不再固定到出口。

已生成並匯入 PresentClearSky.png、PastClearSky.png，現在／過去皆採明亮藍天，移除原灰暗背景染色；兩張原始 Valley 素材保留。第一大關場景以 Unity plugin 重新生成。

PASS：Unity 編譯；PlayMode 63/63（Artifacts/Logs/chapter-camera-sky-tests.json），含正常完整通關與新增兩機關區出口逐段視野／鏡頭連續性測試。測試範圍 x69–131、193–255，每0.25單位檢查腳底在安全區及相鄰鏡頭變化。已檢視現在出口 x116 與過去踏板 x80 的 Game view；圖片在 Artifacts/ChapterCaptures/CameraSkyRevision/UnityCaptureOutput/CameraSky/。

仍待整體新版實際試玩時間，未宣稱4–5分鐘已驗收。沒有推送或發布。Unity 重新開在第一區教學預覽，按 Enter 可繼續。

---

# 2026-10-31 清楚教學與連續岩土（完成實作）

依使用者「操作或提示不清楚」與「下方方塊要連在一起」回饋，加入三段首次進入教學、H重看、依狀態顯示下一步與E/Q動態鍵名。保存／回起點／清除前一份記憶均明確說明；末段錄製和搭乘拆兩頁。教學時固定模擬暫停、關閉清除殘留按鍵，進入同區不重複跳出。

新大關非橋地形與碰撞向下連到y=-22；土層使用世界座標對齊的連續岩層與草緣，取代一格格土塊重複圖。保留解謎必需的橋與斷口。正式資產Art/ChapterOne/Terrain、生成器ChapterTerrainArt；舊四關不變。

PASS：Unity plugin編譯／場景生成，PlayMode62/62，含完整新地形通關及教學暫停／重開；定格教學、接力第二頁與連續地面截圖目視。證據Artifacts/Logs/chapter-guidance-terrain-tests.json。最後岩土色調與提示位置為純視覺微調，另檢查編譯與畫面。

仍待新版首次遊玩時長與理解度回饋，不將程式測試等同趣味或4–5分鐘驗收。未推送或發布。

最終畫面：Artifacts/ChapterCaptures/TerrainRevision/UnityCaptureOutput/Logs/terrain-connected-final.png。Unity 留在定格庭院教學預覽，AutoTick=true；Enter 關閉教學後可操作，H 重看。已恢復 runInBackground=false。

---

# 2026-10-31 記憶機關邊界驗證

PASS：Unity plugin編譯；PlayMode61/61，包含新版完整錄製／回放／接力路線、B→A反向訊號拒絕、中途離開本體控制台中斷序列，以及12種跳躍時點的定格無法代替末段移動回放。修正過去踏板必須由站立在踏板上的殘影觸發，不把本體站在踏板且遠處有任意殘影誤算為完成。證據 Artifacts/Logs/chapter-memory-boundaries.json。

新版首次通關時長及解謎體驗待使用者回饋；原版2分7秒已確認不達時間與趣味要求，不能用舊結果驗收新版。沒有為湊時間降低走速或強制等待。此輪僅規則判定與測試改動，場景幾何不變。

---

# 2026-10-31 記憶解謎改版（新主線）

使用者回饋原版2分7秒且過多跳台無聊。已將樹冠、河道、峰頂三段重複跳台替換為：過去年代定格壓門、錄影A→B搭配本體控制台、搭乘錄下的兩段跳躍登高。E定格、Q錄影／保存／播放／清除、F年代、X互動拍照。沿用單一記憶、最近10秒、等待保留、R保留、錄影死亡選擇；新ChapterMemory重用原Recorder／MemorySnapshot／EchoSurface與唯一PlayerMotor2D承載。

PASS：Unity plugin編譯／場景生成；PlayMode58/58，含整關正常馬達路線（真正錄製、回放、乘坐，無瞬移）、單一定格無法解雙訊號、過去踏板來源、防單跳高崖、10秒與死亡保存。證據 Artifacts/Logs/chapter-memory-tests.json。定格庭院與雙影水閘實際Unity截圖已目視（Artifacts/ChapterCaptures/MemoryRevision/UnityCaptureOutput/Logs）；最後鏡頭／背景填滿與文字微調另經編譯與目視，未再重跑58項玩法測試；局部截圖定位不算手動通關。鏡頭在機關室拉遠，讓本體與殘影能同時看見。

時長：新熟練解法模擬101.0351秒，不宣稱已達首次4–5分鐘；本次先修正缺乏解謎的核心問題，原版2分7秒不再代表新版。原四關保留；未更新Web／未推送。下一步為記憶版遊玩節奏與理解度回饋。

---

# 2026-10-31 實際輸入路徑補驗

PASS：`KeyboardTutorialSimultaneousJumpFilterAndPause` 透過 Unity Input System KeyboardState，呼叫正式 Update／FixedUpdate，驗證教學 Enter、D拾取、D+Space+F同時起跳切換、長按F僅一次、暫停期間位置與時鐘不變、R回旗幟與E啟動過去機關。整體54/54 PlayMode通過，證據 Artifacts/Logs/chapter-input-playmode.json。

原生視窗工具僅支援單一非修飾鍵；D+Space組合會回 keyPressIncludedMultipleNonModifierKeys，並行單鍵呼叫實際序列化。原生試走到古橋後，在第一段跳躍死亡並回到旗幟，因此不能宣稱原生鍵盤完整通關或使用該次時間證明4–5分鐘。Input System測試補足同時按鍵功能，但不代替新手時長驗證。

---

# 2026-10-31 第一大關：回聲山麓（可玩，時長待試玩）

現行主線改為戶外大賽開場→第一大關。實作懷舊濾鏡 F、現在／過去兩套實際碰撞地形與 AI 背景、六區連續平台跳躍、兩機關、三照片及11重生旗幟。舊四小關保留。水車轉動、鐘樓拉繩、取景點出口保護及另一年代平台輪廓已加入。

PASS：Unity plugin 編譯／場景生成；PlayMode 54/54（含完整正常馬達路線）；原生鍵盤拾取、年代切換、跳躍、重生與暫停；各區Unity畫面檢查。完整馬達路線103.9546秒、26切換、0死亡。詳細證據見 CHAPTER_ONE.md。

工具紀錄：最新 Console 仍含 Unity Temp/FSTimeGet 檔案時間斷言及 Pipeline 的 editor status 不存在錯誤；編譯結果無 C# 錯誤，不能宣稱 Console 全空。完整摘錄 Artifacts/Logs/chapter-console.json。最新輸入層與玩法回歸54/54通過，涵蓋最後的輪廓調整。

NOT RUN：新手4–5分鐘時長驗收、整關真實鍵盤通關、新Web建置。已請使用者試玩回報節奏。未推送此輪變更。下一步為首次遊玩節奏調整。

---

# 2026-10-31 Unity 戶外大賽與角色對話（最新）

改為戶外舞台與主持人、觀眾、主角的8段對話框，保留27秒自動播放、Enter/Space下一句及Esc略過。使用 Unity plugin 的 CLI/Pipeline 連線編輯器驗證；使用者登入後授權阻礙已解決，新素材及腳本 metadata 由 Unity 產生。

PASS：Unity 編譯、28/28 EditMode、六場景與字型驗證、實際 Play Mode 畫格前進、自動播放後進 L01、戶外主持人畫面目視檢查。證據 Artifacts/Logs/opening-plugin-tests.json、Artifacts/OpeningCaptures/Logs/opening-outdoor-final.png。NOT RUN：完整四關回歸、Web新版建置、逐鍵互動。詳細範圍及工具錯誤見 OPENING_CINEMATIC.md。Unity 留在第一句暫停以供預覽。

---

# 2026-10-31 攝影大賽前導劇情

已實作 27 秒開場：山羊攝影大賽、旋轉 GTA7 獎品、登山、魔法相機；替換舊三頁對話，保留略過並自動進第一關。附可攜式 HTML 畫面預覽。詳 OPENING_CINEMATIC.md。

PASS：預覽 JavaScript 語法、13 個分鏡時間點 mock canvas 檢查、diff 空白檢查。BLOCKED：Unity 無有效授權（exit 198），編譯／測試／建置均未完成；自動瀏覽器政策拒絕 file://，未進行畫面驗收。NOT RUN：真實播放／略過／進關驗證。新 metadata 待 Unity 正常匯入產生；既有 Web／ZIP 未更新。

---

# 2026-10-31 Git 儲存庫整理

依使用者本次授權整理、提交並推送既有遊戲專案至 origin/main；不發布遊戲網站。加入 README、忽略本機快取與 Artifacts，保留既有素材 metadata、套件設定及既有刪除。未重寫歷史。

PASS：Git 納入檔案檢查、Assets 檔案對應 metadata 檢查、常見秘密金鑰格式掃描（未發現）、單檔大小檢查（無 >=50 MiB）。原生 Unity YAML 的空值行保留，由 .gitattributes 設定空白檢查；僅移除 AbilityDemo.cs 一行尾端空白。

NOT RUN：此次沒有重新執行 Unity 編譯、EditMode、PlayMode、Web 建置或瀏覽器驗證。以下皆為歷史結果，包含既有 InputTests.HeldKeysAndResetSuppression 失敗紀錄。Artifacts 中測試證據與建置包仍保留本機，但不納入 Git。

---

# 2026-09-22 itch.io 上傳包與封面（完成）

交付 Artifacts/itch-release/Goat-Tower-Again-Web.zip、Goat-Tower-Again-Cover-630x500.png、itch-upload-guide.md。使用現有最新Web打包，未改玩法。ZIP 6檔、根目錄index.html、CRC及與Web逐檔一致驗證PASS，約30MiB；未解壓超過itch HTML5限制。封面由內建image_gen依主畫面截圖移除兩按鈕、調整比例，保留生成原圖並以sips輸出630×500，已目視確認。生成提示保存在cover-generation.txt。

NOT RUN：itch.io實站上傳與嵌入測試。本次未上傳或發布；提供欄位填寫、AI揭露與Draft預覽指引。

---

# 2026-09-22 尖刺下方補土地方塊（完成）

SpikeArtBuilder.Create 為前三關共7處坑底尖刺增加1單位高、與尖刺列同寬的土地方塊，頂面貼齊尖刺底部。使用既有 EarthFillSeamless。L04已有地形支撐，未填塞下層通道。基座為視覺地形，不改尖刺傷害區或碰撞。產生器重跑保留此效果；場景备份 Artifacts/SceneBackups/before-spike-foundation。

PASS：正式 Web build 0 errors / 1 warning，ZIP CRC／逐檔一致；四關場景檢查基座數量2/3/2/0。瀏覽器正式Web第一關兩處坑底尖刺與土塊接合顯示確認；截圖Artifacts/spike-foundations.png，Logs/spike-foundation-build.txt。NOT RUN：本輪EditMode/PlayMode及四關完整通關（僅新增視覺基座）。

---

# 2026-09-22 底部操作列不再遮擋尖刺（完成）

RunManager 相機使用 GameUI.GameplayViewport，底部37 UI單位專供不透明操作列，上方503單位顯示世界。沿用相機 orthographicSize，因此原本上下世界範圍仍可見，寬度隨新 viewport 比例調整。依視窗比例置中，其他場景不受影響。玩法、碰撞、尖刺位置不變。

PASS：EditMode24/24，含960×540、1920×1080、1280×800、800×1000分區邊界檢查；正式Web建置成功與ZIP CRC／逐檔一致。Logs/viewport-editmode.xml、viewport-build.txt。瀏覽器正式Web第一關確認兩處坑底尖刺完整顯示於操作列上方；截圖Artifacts/viewport-spikes-visible.png。NOT RUN：本輪PlayMode、全四關通關與其他比例的瀏覽器實測。

---

# 2026-09-22 AI 尖刺與錄製提示刪除（完成）

刪除時間軸未錄製狀態的「移動、跳躍與等待都會錄下來」，其餘教學文案不變。使用內建 image_gen 生成透明銀白金屬尖刺 SteelSpike.png，Unity alpha 包圍框取圖，以單顆重複排列替換四關 9 排舊素材及紅色色調。sortingOrder=6；不改 LevelConfig、傷害判定、平台或動畫。更新 DemoBuilder 的關卡生成流程及 SpikeArtBuilder，避免重建恢復舊素材。素材、提示與重建方式：SPIKE_ART.md。

PASS：EditMode20/20、正式 Web build 0 errors / 1 warning、ZIP CRC／逐檔一致、來源副本一致；四關 LevelConfig 位元組一致。證據 Logs/ai-spike-editmode.xml、ai-spike-web-build.txt、ai-spike-spikes.txt。瀏覽器實際第四關預覽確認銀白三角尖刺清晰顯示，Q 開始錄製與 0.0 / 10.0 秒仍在，指定說明已消失；截圖 Artifacts/ai-spikes-l04.png。正式遊戲 Artifacts/Web、OneMoreTime-Web.zip 已更新。

NOT RUN：本輪 PlayMode 與四關完整瀏覽器通關，玩法及碰撞未改。原 Editor 未派發測試；誤在原目錄啟動的測試 wrapper 在編譯保護等待期間中止，實際測試來自隔離副本。保存場景備份 Artifacts/SceneBackups/before-ai-spikes。

---

# 2026-09-22 恢復原始 6 格走路動畫（完成）

依使用者要求，AnimationLibrary.run 恢復原始 Goat_06–Goat_11 六張 Sprite，RunCycleFrames=6、RunFramesPerSecond=12。GoatArtBuilder 重建預設保留原始動作，不再呼叫 GoatGaitBuilder。正式 Web 的角色、技能示範及結尾共用此動畫庫；保留此前位置補間與腳底對齊修正。

PASS：EditMode 20/20（含原始六張素材順序、循環、示範/結尾定位），正式 Web build 0 errors / 1 warning、ZIP CRC 與逐檔一致。瀏覽器啟動至 L01、拾取懷錶、對話及示範確認原始姿勢。Logs/restore-original-editmode.xml、restore-original-build.txt。NOT RUN：本輪 PlayMode、四關完整瀏覽器通關與結尾播放；既有 PlayMode 首次 E edge 測試問題未處理。QA/gait.html 與 EndingPreview 為上輪歷史預覽，非此次正式 Web。

---

# 2026-09-22 連續山羊步態重做（完成）

以固定身體及四肢部件烘焙 24 格循環，取代獨立生成姿勢及相似度排序。對角四肢交替，接地／抬腳位置及速度連續，固定 Sprite pivot。GoatArtBuilder 重建亦會使用新版本；遊戲、技能示範及結尾共用。原素材保留。實作與重建方式：GOAT_GAIT.md。

PASS：EditMode 20/20；PlayMode 47/48，唯一既有 FAIL 為 InputTests.HeldKeysAndResetSuppression Initial E edge，四關模擬通過。Web build 0 errors / 1 warning；ZIP CRC 與逐檔一致；C# 來源與隔離建置副本一致。Logs/gait-editmode.xml、gait-playmode.xml、gait-web-build.txt。

PASS：瀏覽器預覽播放／逐格首尾銜接、新 Web 懷錶示範、第一關移動／跳躍／定格通關；新 EndingPreview 行走至塔門及進門。截圖 Artifacts/gait-demo-0.png、gait-demo-1.png、gait-ending-1.png、gait-ending-2.png。預覽 http://127.0.0.1:8765/QA/gait.html 。NOT RUN：本次瀏覽器 L02–L04 全程與沙漏示範；未實測 FPS，步態改善不代表效能問題全部解決。

---

# 2026-09-22 技能示範對齊與播放時鐘修正（完成）

AbilityDemo改共用PlayerVisual.SpriteGUIRect按Sprite.pivot對齊，修正24格素材留白造成的換格跳動。展示時鐘由Update/unscaledDeltaTime逐畫面推進，FixedUpdate不再推進，實際世界仍凍結。腳步跟移動距離同步，Trace16秒停步後不空轉，Freeze定格姿勢固定。結尾改用同一對齊函式，行為不變。

PASS：EditMode17/17含示範尺寸對齊；PlayMode47/48，新增展示時鐘不受固定步長推進、120Hz展示dt可前進且不改實際世界之驗證通過。唯一FAIL仍為既有InputTests.HeldKeysAndResetSuppression Initial E edge。報告Logs/ability-smooth-editmode.xml、ability-smooth-playmode.xml。最後的Freeze固定姿勢一行調整於PlayMode之後，經EditMode編譯與Web實際示範驗證。

PASS：Web build 0 errors／1 warning、ZIP CRC／逐檔內容一致、全部C#與建置副本一致。Logs/ability-smooth-build.txt。瀏覽器實際L01懷錶示範播放至結束、回遊戲、L01/L02通關；L03沙漏對話、示範錄製／搭乘／停步／消失、重播及Enter返回未錄製遊戲均確認。截圖Artifacts/ability-smooth-freeze-0.png至2.png、ability-smooth-trace-0.png至2.png。

未以截圖宣稱實測FPS提升；本次未完成L03/L04全關卡瀏覽器通關。原Editor未操作，使用獨立副本建置。

---

# 2026-09-22 結尾24格山羊對齊與步速修正（完成）

修正EndingCinematic以整張圖格固定矩形繪製而忽略Sprite.pivot的錯誤。現在以各Sprite校正的腳底中心計算GUI矩形，消除新素材留白偏移造成的角色跳動。跑步相位隨移動距離推進，接近塔門減速時同步放慢脚步，進門保持連續相位。保留24格素材、原結尾流程與略過操作。

PASS：EditMode17/17（含全部跑步／待機姿勢在進門前後尺寸均對齊指定腳底）；正式Web build 0 errors／1 warning；ZIP CRC及逐檔一致，修改來源與建置副本一致。Logs/ending-anchor-editmode.xml、ending-anchor-build.txt。獨立EndingPreview瀏覽器連續擷取確認沿草地行走、抵達門口、縮小淡出進門及通關畫面；Artifacts/ending-anchor-1.png至4.png。未量測實際FPS，不把對齊修正宣稱為效能提升；本輪未重跑四關玩法。

---

# 2026-09-22 山羊24格跑步（完成）

新增透明GoatRun24.png與24個Sprite資產；修正生成圖格偏移，排列相鄰腿部輪廓形成循環。跑步由6格改為24格，最高48格／秒維持2循環／秒；依實際水平速度調整播放節奏。狐狸保留6格並按邏輯相位映射。示範、結尾與Gallery同步；其餘動作維持原素材，完整動作庫42張。生成說明與來源詳GOAT_RUN24.md。

PASS：EditMode 16/16，含24格引用、循環、總素材42張與狐狸相位檢查；PlayMode 47/48，唯一FAIL仍為既有InputTests.HeldKeysAndResetSuppression的Initial E edge。四關玩法與畫面補間測試PASS。Logs/run24-editmode.xml、run24-playmode.xml。素材24個圖格像素雜湊均不同，沒有重複原6格湊數。

PASS：正式Web build 0 errors／1 warning（Logs/run24-build.txt）；ZIP CRC／逐檔一致及全部C#與建置副本一致。瀏覽器新舊動畫比較頁確認透明背景、大小、腳底對齊與不同姿勢；新版Web拾取、教學、示範、L01移動／跳躍／定格通關。QA/run24.html可播放與逐格查看，截圖Artifacts/run24-comparison.png。NOT RUN：本輪Web完整L02–L04與結尾；循環動作品質仍可透過比較頁由使用者評估。

使用同版本獨立副本建置。原專案的測試命令被既有來源未編譯保護阻擋，未派發Editor測試；實際測試與報告來自獨立副本。

---

# 2026-09-22 移動顯示補間（完成）

角色與殘影在固定模擬位置間進行逐影格補間，相機跟隨相同顯示位置；背景視差明確在相機之後更新。保留50Hz物理／錄製／承載與所有原始座標；回起點重設補間歷史，暫停和對話時呈現當前位置。詳ARCHITECTURE.md。

PASS：PlayMode 48項中47項通過，含新增PresentationInterpolatesWithoutChangingSimulation及四關玩法回歸。唯一FAIL為既有InputTests.HeldKeysAndResetSuppression的Initial E edge，與前次結果相同。報告Artifacts/Logs/movement-interpolation-playmode.xml。正式Web建置0 errors／1 warning，ZIP CRC及逐檔內容一致、修改來源與建置副本一致。報告Artifacts/Logs/movement-interpolation-build.txt。

PASS：瀏覽器開場、L01撿取教學、略過能力示範，鍵盤輸入完成移動／跳躍／定格至通關；證據Artifacts/movement-interpolation-l01.png。NOT RUN：此輪瀏覽器L02–L04、實際GPU／CPU影格耗時分析；不能將補間修正宣稱為實測FPS提升。原Editor未操作，使用同版本獨立副本建置。

---

# 2026-09-22 結尾天空接縫修正（完成）

將 EndingCinematic 的48片半透明遮罩改成單張雙線性連續漸層，消除畫面縮放後的垂直接縫；退出選單時釋放執行期紋理。

PASS：正式Web建置0 errors／1 warning；獨立EndingPreview建置成功，瀏覽器全螢幕1512×949實際完成畫面無原有垂直細線。截圖Artifacts/tower-ending-no-seams.png。ZIP CRC與逐檔內容一致、修改來源與建置副本一致。建置報告Artifacts/Logs/ending-no-seams-build.txt。

本次只驗證結尾顯示，未重跑四關遊玩或完整測試套件。沿用獨立副本建置，未操作原Editor。

---

# 2026-09-22 回到魔法塔結尾動畫（完成）

Ending改為11秒回塔動畫：現有山羊走到魔法塔、停留、縮小淡出入門，門前魔法光點亮起，淡入恭喜通關與再玩一次。Esc／略過動畫跳到已入塔結尾；再玩一次返回MainMenu。背景由內建imagegen生成，資產與完整提示詞見ENDING_CINEMATIC.md。

PASS：15/15 EditMode（含新增3項結尾時間順序、略過與素材引用）；正式Web build 0 errors／1 warning，ZIP CRC／逐檔一致。工作區C#與實際建置副本一致。EndingPreview瀏覽器確認魔法塔背景、完成畫面、魔法光點，點再玩一次回主選單。Artifacts/tower-ending.png；Logs/tower-ending-build.txt、tower-ending-editmode.xml。

驗證界線：本次正式Web通過L01/L02；L03途中瀏覽器尺寸／焦點改變，未完成四關到結尾的完整端到端驗證，不列PASS。動畫逐幀走路／入門對齊尚未完整視覺擷取；時間狀態與資產引用測試PASS。結尾預覽為獨立Ending+MainMenu build，只供驗證，不包含正式ZIP。原Editor暫存檔問題仍未處理，沿用同版本獨立副本建置。

檔案：Runtime/EndingSequence.cs、EndingCinematic.cs、EndingAssets.cs、MenuScreen.cs；Editor/EndingAssetBuilder.cs；Resources/Ending/；Tests/EditMode/EndingTests.cs。沒有改動四關幾何或記憶玩法。

---

# 2026-09-22 拾取後能力自動示範（完成）

對話後新增懷錶16秒／沙漏22秒的遊戲內動畫示範，沿用山羊動畫，顯示按鍵、回起點、定格支撐與軌跡搭乘。可重播、Esc略過、結束後按Enter或換我試試；保留拾取位置。詳ABILITY_DEMO.md。

PASS：新版Web建置0 errors／1 warning、ZIP CRC與逐檔一致、工作區與建置副本來源一致。瀏覽器實際拾取兩道具、對話後進示範、懷錶完整播放／重播／Esc略過、L01／L02通關、沙漏播放結束並點換我試試，Q成功開始玩家自己的錄製。截圖Artifacts/ability-demo-freeze.png、ability-demo-trace.png；Logs/ability-demo-build.txt。

PlayMode：47項中46 PASS、1 FAIL（既有InputTests.HeldKeysAndResetSuppression的Initial E edge）；独立副本重跑結果相同，未修改該鍵盤測試。新增DemonstrationPausesWorldCanReplayAndSkip以及四關玩法測試PASS。完整結果Artifacts/Logs/ability-demo-playmode.xml。NOT RUN：本次Web完整L03/L04通關。

環境：原Editor的Temp/UnityLockfile遺失，工具誤走batch路徑後發現原Editor仍開啟且報暫存檔遺失；未強制關閉。改用/tmp/goat-ability-demo-validation獨立副本完成建置並更新原Web。Tools/omt.py增加macOS程序檢查，避免只靠lockfile再次開啟同專案。原Editor暫存檔提示尚未解決，後續需重啟Editor；Web可正常遊玩。

---

# 2026-09-22 道具教學文案更新（完成）

AbilityTutorial 已替換為使用者提供的懷錶3段／沙漏4段；「阿如果想重來一次就按 R」納入懷錶第3段。保留換行、口吻與原對話框。

PASS：Unity編譯、Web建置／字型驗證、ZIP CRC與逐檔一致；最長23字的行在20字級下保守估算小於584寬。NOT RUN：此次未重新進行瀏覽器畫面與玩法回歸。建置證據Artifacts/Logs/relic-copy-build.txt。

---

# 2026-09-22 道具教學改用開場對話樣式（完成）

GameUI.Dialogue 共用淡紫框、山羊頭像、小山羊名牌、繼續提示及下一句按鈕；開場與兩類道具教學均使用。道具文案保持不變，三行文案使用20字級；結尾頁按鈕為試試看。圖像與原meta移到Resources/Dialogue，保留GUID並更新PresentationBuilder來源路徑。

PASS：Unity編譯、Web建置／場景／字型驗證、ZIP CRC與逐檔一致；瀏覽器開場及L01實際拾取、三段教學、Enter及滑鼠推進、完成後關閉回遊戲。截圖Artifacts/pickup-dialogue.png，建置Artifacts/Logs/dialogue-style-build.txt。NOT RUN：L03道具瀏覽器流程、四關完整回歸；兩道具共用同一繪製函式，玩法狀態與文案未改。

---

# 2026-09-22 結尾補上恭喜通關（完成）

MenuScreen 在結尾左側、再玩一次按鈕上方加入「恭喜通關！」。

PASS：Unity 編譯、Web build、場景與字型驗證；Editor 實際顯示標題與按鈕無重疊，截圖 Artifacts/ending-congratulations.png。Web 與 ZIP 已更新，ZIP CRC／逐檔一致 PASS。NOT RUN：此次未重跑瀏覽器四關流程或玩法回歸。建置紀錄 Artifacts/Logs/ending-congratulations-build.txt。

---

# 2026-09-22 結尾畫面精簡（完成）

MenuScreen 移除結尾標語、謝謝標題、英文副標與分隔線、兩行介紹、04旅程完成框、底部署名列；結尾按鈕改「再玩一次」，刪除結尾旅人手冊，主選單手冊保留。按鈕維持回主選單功能。

PASS：Unity 編譯／Web build／場景與字型驗證；Unity Editor 實際執行 Ending 場景確認僅背景與再玩一次按鈕，點擊後返回主選單，logo 和手冊正常。驗證後停止 Play 並恢復原 SampleScene。ZIP CRC／逐檔一致 PASS；證據 Artifacts/Logs/ending-clean-build.txt、ending-clean-package.json 與本次 CUA Unity 畫面。NOT RUN：本次未重跑 Web 四關至結尾或玩法回歸。

---

# 2026-09-22 主選單使用新版 logo（完成）

主選單以使用者確認的 goat-tower-again-logo-v2.png 取代 GTA／Goat Tower Again 文字標題及分隔線。原圖無修改複製至 Assets/_OneMoreTime/Resources/Branding/GoatTowerAgain.png，SHA-256 一致。LogoMask.shader 在 UI 繪製時將黑色轉為透明遮罩，白色字形與錯位排列保留；兩次 AI 去背輸出有字形缺損，未採用。MenuScreen Awake 載入圖與材質，OnDestroy 釋放材質，位置為原960x540介面的(38,10,340,340)。結尾文案保留。

PASS：Unity 編譯、Web build／字型與場景驗證、瀏覽器主選單實際白字透明顯示及操作說明遮罩層級；ZIP CRC 與逐檔一致。證據 Artifacts/Logs/menu-logo-build.txt、menu-logo-package.json、本次瀏覽器畫面。NOT RUN：本次未重跑玩法回歸（視覺替換）。

---

# 2026-09-22 能力道具、拾取教學與獨立錄製時間軸（完成）

- L01 起點前方加入定格懷錶，拾取解鎖 E；L03 加入回溯沙漏，拾取解鎖 Q。L02/L04 沿用前關能力；直接進場亦可使用相應能力。新旅程重置拾取，當關 R／死亡／清除記憶不要求重撿。
- AI 透明像素道具原圖存放 Assets/_OneMoreTime/Resources/Relics/；固定模擬 Clock 控制上下浮動，僅玩家能拾取。拾取後消失並暫停模擬，顯示小山羊三頁／四頁能力說明，支援 Enter、Space 與滑鼠按鈕。
- L03/L04 獨立頂部時間軸：錄製秒數、10 秒上限與滾動窗口提示、已保存長度、播放進度、播放結束。未恢复被移除的三塊 HUD。
- 開場第三段改為找回掉落的時間道具。既有 E/Q 狀態次序、單一記憶、最近10秒、R 保留及四關地形不變。

PASS：46/46 PlayMode +12/12 EditMode（共58項）；含四關正常解法與新增4項拾取／解鎖／對話停表／持續錄製窗口／播放／重試／殘影不能拾取／新旅程測試。命令 python3 Tools/omt.py test --mode play/edit。Unity Web build Succeeded、0 errors、1既有warning；場景／字型驗證 PASS。

PASS：瀏覽器 L01 起點懷錶、拾取、三頁教學與正常通關；L02 沿用能力並通關；L03 起點沙漏、拾取、四頁教學，實按 Q 觀察 0.2→10.0秒、滿窗提示、保存10秒與播放0.3/10秒。圖像透明且文字不裁切，底部按鍵隨解鎖更新。所有瀏覽器輸入經鍵盤或畫面按鈕，不注入遊戲狀態。NOT RUN：本次 Web 未重新通過 L03/L04（兩關 PlayMode 通關 PASS），未測 Safari/Firefox。證據為本次 CUA 畫面、Artifacts/QA/relics.html、Artifacts/Logs/relic-playmode.xml、relic-editmode.xml、relic-build.txt、relic-package.json。

ZIP 已更新且 CRC／逐檔一致 PASS。素材生成提示與來源：Docs/Codex/RELIC_ART.md；Runtime/AbilityPickup.cs、AbilityTutorial.cs、RunManager.cs；Tests/PlayMode/AbilityTests.cs。無發布或遠端推送。

---

# 2026-09-22 刪除序章標示（完成）

移除 MenuScreen.DrawStory 左上「序章 / 山會記得」。開場三段共用此畫面；對話及略過按鈕保留。

PASS：Unity 編譯、Web build、瀏覽器開場畫面確認文字消失、ZIP CRC 與逐檔一致。證據 Artifacts/Logs/prologue-label-build.txt、prologue-label-package.json 與本次瀏覽器畫面。NOT RUN：玩法回歸（僅移除文字）。

---

# 2026-09-22 遊戲顯示名稱 GTA（完成）

主選單標題改為 GTA、副標題 Goat Tower Again；同步結尾署名、瀏覽器分頁、載入畫面、canvas 無障礙名稱與 Web productName。來源 MenuScreen.cs、Tools/web-shell.html。

PASS：Unity 編譯與 Web build；瀏覽器確認載入名稱、分頁與主選單標題完整顯示；ZIP CRC／逐檔一致。證據 Artifacts/Logs/gta-title-build.txt、gta-title-package.json 與本次瀏覽器畫面。NOT RUN：玩法回歸（僅顯示名稱變更）。

---

# 2026-09-22 移除三塊 HUD（完成）

依最新使用者要求，移除左上關卡資訊、右上記憶狀態（含軌跡進度）與下方教學提示框。四關共用 RunManager.OnGUI，遊玩及暫停均不再繪製。底部按鍵列保留。此要求取代舊規格的三塊 HUD 顯示要求；玩法與記憶機制不變。檔案：Assets/_OneMoreTime/Runtime/RunManager.cs。

PASS：Unity 編譯、Web build、靜態區塊檢查、ZIP CRC 與逐檔一致；瀏覽器 L01 遊玩與暫停畫面確認三框及文字均消失。證據 Artifacts/Logs/hud-clean-build.txt、hud-clean-package.json 與本次瀏覽器畫面。NOT RUN：四關玩法回歸（本次僅刪除顯示區塊）。

---

# 2026-09-22 暫停標題精簡（完成）

RunManager.DrawPause 標題改為「暫停」，刪除上方「ONE MORE TIME / 旅途小歇」。檔案：Assets/_OneMoreTime/Runtime/RunManager.cs。

PASS：Unity 編譯與 Web build、瀏覽器進入 L01 按 Esc 確認暫停標題和移除上方文字、ZIP CRC 與逐檔一致。證據 Artifacts/Logs/pause-copy-build.txt、pause-copy-package.json 與本次瀏覽器畫面。NOT RUN：玩法回歸（此次僅修改文字）。

---

# 2026-09-21 通關文案精簡（完成）

四關共用 RunManager.Completed 視窗標題改為「通關！」，移除 CHAPTER／記憶已抵達與「你與上一輪的自己，一起走到了這裡。」；保留下一段旅程／走向結尾按鈕及 Enter 行為。檔案：Assets/_OneMoreTime/Runtime/RunManager.cs。

PASS：Unity 編譯、Web build、ZIP CRC 與逐檔一致；瀏覽器以既有正常按鍵錄影通過 L01，確認精簡後通關視窗。證據 Artifacts/Logs/completion-copy-build.txt、completion-copy-package.json 與本次瀏覽器畫面。NOT RUN：本次未重跑四關玩法回歸；四關使用同一顯示分支。

---

# 2026-09-21 操作說明與角色名稱微調（完成）

刪除操作說明「先留下記憶，再與過去的自己合作。」；底部按鈕改為「繼續」；對話框「小山羊」文字下移 10 個介面單位。修改 Assets/_OneMoreTime/Runtime/MenuScreen.cs。

PASS：Unity 編譯、場景與字型驗證、Web build；瀏覽器確認提示已移除、繼續按鈕可返回、角色名稱下移且完整顯示。ZIP CRC 及逐檔一致 PASS。證據 Artifacts/Logs/ui-labels-build.txt、ui-labels-package.json 與本次瀏覽器畫面。NOT RUN：玩法回歸測試（本次僅文字與位置調整）。

---

# 2026-09-21 主選單四塊內容移除（完成）

依使用者四张截图，移除主選單左上標語與菱形、右上 04 個記憶篇章與外框、中段兩行介紹、底部署名文字與底條。標題、英文副標、按鈕、插畫及位置保留。變更僅限主選單，結尾畫面及來源授權檔保留。

PASS：Unity 編譯／場景與字型驗證／Web build；瀏覽器重新載入確認四塊均消失。Web/ZIP 已更新、CRC 與逐檔一致 PASS，證據 menu-clean-build.txt、menu-clean-package.json 及本次瀏覽器畫面。僅 UI 文字顯示變更，未重跑玩法測試。

---

# 2026-09-21 開場改為三段指定文案（完成）

MenuScreen.story 使用使用者提供的三段原文，保留換行及標點；刪除舊五段和頁碼。保留 Enter/空白鍵提示、下一句、出發吧及略過操作。

PASS：Unity 編譯／六場景與字形驗證／Web build；瀏覽器逐頁確認三段完整顯示、沒有頁碼、第三段顯示出發吧，Enter 後直接載入 L01。Web 與 ZIP 更新且 CRC/逐檔比對 PASS，證據 Artifacts/Logs/story-three-*、本次瀏覽器畫面工具輸出。僅修改文案，未新增测试或重跑玩法回歸；先前 54 項為歷史結果。

---

# 2026-09-21 後段地形消失：裁切回歸

- 根因：重新設計加長 Texture，但原 Sprite rect/UV/mesh 沒有更新。這是上一輪交付漏驗的顯示錯誤，與角色碰撞或關卡解法無關。
- 重現 PASS：新增四關完整範圍測試，修正前 8 PASS / 4 FAIL，terrain-crop-before.xml；舊裁切 L01 368×224、L02 384×224、L03 384×256、L04 640×224。
- 修正：TerrainArtBuilder 在尺寸變更時更新 Sprite 的原生資料，CopySerialized 保留原資產 GUID；SceneValidator 阻止裁切不完整的場景建置。
- PASS：重新生成後 12/12 EditMode、42/42 PlayMode；四關範圍 496×240、624×240、608×272、704×240；四份 Sprite metadata 未改動。證據 terrain-crop-editmode.xml、terrain-crop-playmode.xml、terrain-crop-scene-validation.txt、terrain-crop-guids-before.json。
- PASS：Web 重新建置、ZIP CRC 與逐檔比對；terrain-crop-build.txt、terrain-crop-package.json。
- 瀏覽器 PASS：透過 terrain-inspect.html 正常鍵盤輸入走到四關終點前，直接確認未被通關面板遮住的地形。四關出口岸皆有完整草皮／土層／邊界，L04 上下層末端及天花板完整；繼續向右後四關各出現通關面板。此頁只刪除時間軸最後 20 個輸入步，不注入遊戲狀態。畫面證據為本次 cua_repl 工具輸出；結果 terrain-crop-browser.json。

---

# 2026-09-21 四關挑戰版驗證

| 項目 | 結果與證據 |
|---|---|
| 真實環境／编譯 | PASS，Unity 6000.6.0f1、Input System 1.20.0、Web 模組存在。透過現有 EditorBridge，未終止 Editor 或啟動第二個 Editor。 |
| PlayMode | PASS 42/42，`python3 Tools/omt.py test --mode play`；redesign-playmode.xml。四關正常解均是真實 InputFrame；單元重置／死亡 fixture 的 ResetAt 不用於正常通關。 |
| EditMode | PASS 8/8，`python3 Tools/omt.py test --mode edit`；redesign-editmode.xml。 |
| 場景與字型 | PASS，`python3 Tools/omt.py validate`；redesign-scene-validation.txt、redesign-font-validation.txt。四關皆一玩家／一殘影／一相機；L04 兩踏板三門；出口落地 gap=0。 |
| 防繞關 | PASS 已測路徑：無記憶、地面／過高定格、懸空壓板、L03 12 組定格時機、L04 單板定格／無等待／未回 A／下層借殘影撞天花板。不是全連續輸入的形式化證明。 |
| Web build | PASS，`python3 Tools/omt.py build-web`；redesign-web-build.txt，0 errors、1 既有 URP warning。其後僅更新 Web 外框及 Editor 建置雜湊算法，遊戲二進位與測試過的 Runtime/Config/Scenes 相同。 |
| 瀏覽器四關流程 | PASS，Codex In-app Browser / Chrome 153，完整 MainMenu→開場略過→L01→L02→L03→L04→Ending；四關各觀察到 CHAPTER 完成畫面。`Artifacts/QA/browser.html` 只派送正常鍵盤事件，無遊戲狀態注入、傳送或通關呼叫。紀錄 redesign-browser-validation.json；截图在本次任務工具輸出，沒有聲稱本機 PNG。 |
| ZIP | PASS，`python3 Tools/omt.py package-web`，CRC、root index、4 引用、WASM magic、6 檔與 Web 逐檔一致；redesign-package-validation.json。 |
| 視窗與錯誤邊界 | 正常窄視窗以 16:9 canvas 留邊，沒有裁掉起點；第四關上下路線及 A/B/A 可見。尺寸 override 造成擷取拼接，重設後驗證，960×540/1920×1080 精確尺寸本次 NOT RUN。首輪舊資源混用發生 Unity 錯誤；完整 bundle hash 刷新後最終通關無新增 Unity 錯誤，無來源 MutationObserver 仍留在主控台。 |
| 新手難度／跨瀏覽器 | NOT RUN，沒有獨立新手測試者；未測 Safari/Firefox。參考解法時間不是初玩時長。 |

首輪 PlayMode 37/39：L01 原落點 x12 太遠，將高台起點調至 x11 後正向解通過；L02 負向測試原在落回踏板後檢查門，修正為離地時觀察，不改門規則。新增地面/過高定格與未回 A 反例後最終 42/42。

本次生成由 ChallengeLayouts 明確更新四 Config 並備份，不以初始化旗標靜默覆寫既有設定；一般 Generate 繼續沿用 Config。未改全局 PlayerTuning、Sunny Land 來源、無關場景或使用者既有刪除。

---

# 2026-09-21 開場劇情

實作：MainMenu 的開始旅程先顯示五段山羊獨白，再進 L01。沿用使用者 SVG 淡紫對話框，新增 AI 像素山羊透明胸像。Enter／Space／下一句推進，Esc／略過劇情直接開始。關卡重試不重播開場，E/Q 手動流程保留。生成器已配置兩個貼圖並驗證引用。

驗證：8 EditMode＋39 PlayMode 全數 PASS；六場景／繁中字形 PASS。Web 實測逐句閱讀、空白鍵／Enter／滑鼠推進、完成後進 L01。最終版滑鼠／Esc 略過均進 L01，略過按鈕單行顯示 PASS，Web／ZIP CRC 與資源一致性 PASS。瀏覽器尺寸覆寫產生擷取異常，重設後以原視窗確認；未將該次異常截圖當成 960×540 驗收。四關通關本次沒有重跑，上一版 controls-* 是歷史證據。最後僅加寬略過按鈕，未重跑玩法測試；已重新編譯、驗證及建置。

證據：Artifacts/Logs/opening-*；本機網址 http://127.0.0.1:8765/Web/ 。Unity 起始場景 Assets/_OneMoreTime/Scenes/MainMenu.unity。

---

# 2026-09-21 E/Q 手動操作版驗證

PASS：8 EditMode、39 PlayMode，共47項，failed=0、skipped=0，退出碼0。證據controls-editmode.xml、controls-playmode.xml。更新舊按鍵語意測試，新增手動起錄／短錄製／Q保存與播放／Q播放中清除／Q結束後清除／未起錄死亡／錄製中E定格／E再次清除回起點，並保留四關正常解、反例與單一記憶回歸。

PASS：實際Web E保存→再次E清除、Q手動開始→保存→播放→清除後等待，HUD及移除重錄按鈕的暫停選單已檢查。controls-pause.png、controls-recording.png、controls-cleared-idle.png。首次Web曾出現function signature mismatch；資源URL加入WASM雜湊版本後載入成功，後續流程以新資源執行。建置／打包已成功，ZIP解壓及逐檔一致性見package-validation.json。PASS：最終Web已從主選單完成四關至結尾，controls-L01-complete.png至controls-L04-complete.png、controls-ending.png；第三關首次第二跳偏早，R保留原手動錄製重試成功。未注入位置、快照或通關方法。

以下為歷史版本驗證，確認視窗／自動錄製舊描述不適用本版。

---

# 2026-09-21 連續地形美術版（最新驗證）

- PASS：生成器／六場景引用檢查；四關Continuous landscape存在，四個出口Sprite底部與地面差值均0.000000。`landscape-scene-validation.txt`。
- PASS：8/8 EditMode、38/38 PlayMode，failed=0、skipped=0，命令退出碼0；`landscape-editmode.xml`、`landscape-playmode.xml`。包含四关正常解法、反例、軌跡承載及重試回歸。
- PASS：Web建置Succeeded，0 errors、1既有URP warning，5.306秒增量；`landscape-web-build.txt`。
- PASS：新版ZIP實際解壓、CRC、index根目錄、四項資源引用、WASM magic、逐檔內容等於Web輸出；`package-validation.json`。
- 最新效能樣本：50次重試2.027ms，物件44固定，Unity allocated memory +25,600 bytes；不宣稱零配置。
- PASS：最終Web逐關畫面與完整按鍵流程：landscape-L01.png至landscape-L04.png、landscape-L03-cliff.png、各關landscape-L0x-complete.png、landscape-ending.png。第三關首次第二跳偏早，R保留同錄製重試成功；沒有位置注入或直接通關。下方舊結果屬歷史版本。

---

# 2026-09-19 地板接縫修正（最新）

已修正圖集取樣造成的透明細線，以及草皮逐塊非等比縮放。PresentationBuilder將土塊／草皮切為獨立16×16 Texture資產，Point、Clamp、無mipmap；草皮用連續Tiled renderer，取消逐片壓扁與末端拉伸。原Sunny Land PNG不變，碰撞體與關卡幾何不變。

PASS：generate／六場景validate／8 EditMode／Web build（0 errors、1既有warning）／ZIP解壓與逐檔比對。瀏覽器960×540及1920×1080畫面已檢查，原本水平透明線消失；第一關正常按鍵通關。證據Artifacts/Logs/terrain-seams-fixed-960.png、terrain-seams-fixed-1920.png、terrain-seams-L01-complete.png。此次未重新跑完整38項PlayMode與四關端到端，上一版結果保留為歷史證據。最新ZIP25,796,460 bytes，雜湊見BUILD.md。

---

# 山羊美術版回歸（2026-09-19，最新）

- PASS：`python3 Tools/omt.py generate`、`validate`，退出碼0；六個正式場景0 Missing Script、每關1 player/camera/echo。證據 `Artifacts/Logs/art-v2-scene-validation.txt`。
- PASS：`python3 Tools/omt.py test --mode edit`，8/8；`--mode play`，38/38；退出碼0，無略過。證據 `art-v2-editmode.xml`、`art-v2-playmode.xml`。新增24幀素材／狐狸保留、動畫序列邊界、動作轉換與定格姿態測試；原四關正常解及防繞關回歸均通過。
- PASS：Unity動畫展示場景實際渲染五種山羊動作與狐狸；`goat-animation-gallery.png`。透明合成、腳底對齊與不同腿部姿勢已觀察。
- PASS：主選單960×540及1920×1080實際畫面（art-v2-mainmenu-960.png／art-v2-mainmenu-1920.png），手冊art-v2-instructions.png。
- PASS：新版Web暫停、兩個音量滑桿拖曳、重新錄製取消／確認；`art-v2-audio-pause.png`、`art-v2-gameplay.png`。不代表主觀音質評估。
- PASS：最終Web增量建置，0 errors／1 warning；重新打包後實際解壓、CRC、根目錄index、4個引用、WASM magic及逐檔比對；`web-build.txt`、`package-validation.json`。
- PASS：新版Web主選單→L01→L02→L03（原軌跡R重試）→L04→Ending，全部僅玩家按鍵；`art-v2-L01-complete.png`至`art-v2-L04-complete.png`、`art-v2-ending.png`。第三關第一趟第二跳較早落下，保留原錄製重試成功，沒有修改玩法或注入快照。
- 效能最新樣本：50次重試2.119ms，物件73固定，配置記憶體532,911,331→532,936,931（+25,600）；30.01/60.01/120.00 FPS下100固定步均x11.75999。
- 已修復：MechanismSignal原先與另一MonoBehaviour同檔，重載場景出現missing reference；已拆成獨立腳本、重新生成，建置前強制驗證場景。背景森林恢復原圖比例。

以下為原玩法基準矩陣與證據；舊畫面／43項測試數屬升級前版本。新版仍保留同一套核心玩法，UI-05獨立新手試玩仍NOT RUN。

---

# 最終驗收紀錄

2026-09-19。P＝真實 Unity PlayMode，E＝EditMode，W＝實際 Chromium Web 操作。下表 PASS 依列出的測試範圍與證據；有限防繞關測試不等於所有連續輸入的形式化證明。只有 UI-05 無獨立新手測試者，維持 NOT RUN。

最終 **37 PlayMode + 6 EditMode = 43 項測試通過，0 failed、0 skipped**。證據 `Artifacts/Logs/final-playmode.xml`、`final-editmode.xml`；其他 stage XML 是歷史，不能代替最終結果。

環境：Apple M4 Pro、macOS 27.0 (26A428)，Unity 6000.6.0f1，URP 17.6.0，Input System 1.20.0；Codex IAB Chromium 153。Safari／Firefox／其他裝置未測。瀏覽器 UA 的 Intel Mac10_15_7 為相容字串，非實際硬體。

執行：`python3 Tools/omt.py test --mode edit`、`test --mode play`、`validate`、`build-web`、`package-web` 最终退出碼皆0。測試在已開啟 Editor 透過 TestRunnerApi 執行，wrapper 依XML summary判定，不把派送成功或0個測試當通過。最後補充測試一度等待編譯逾時（exit1）；透過Unity Refresh後重新執行37項全過。Web runtime未修改，補充案例只在Tests assembly。

所有下列證據檔均位於 `Artifacts/Logs/`，文件位於 `Docs/Codex/`。

| ID | 狀態 | 實際證據與範圍 |
|---|---|---|
| S0-01 | PASS | AUDIT.md、ASSET_INVENTORY.md、LICENSES.md；實際 Editor／素材 metadata／作者授權頁及本地指示比對。 |
| S0-02 | PASS | AUDIT.md、ASSET_INVENTORY.md、LICENSES.md；實際 Editor／素材 metadata／作者授權頁及本地指示比對。 |
| S0-03 | PASS | AUDIT.md、ASSET_INVENTORY.md、LICENSES.md；實際 Editor／素材 metadata／作者授權頁及本地指示比對。 |
| S0-04 | PASS | AUDIT.md、ASSET_INVENTORY.md、LICENSES.md；實際 Editor／素材 metadata／作者授權頁及本地指示比對。 |
| GEN-01 | PASS | idempotence-before.txt 與 idempotence-after.txt 完全一致；生成兩次無重複角色／機關。 |
| GEN-02 | PASS | scene-validation.txt、font-validation.txt、validate.txt；六場景缺脚本 0、引用有效；真實測試與 Web 編譯成功。 |
| GEN-03 | PASS | git diff 與 AUDIT.md；Sunny Land 原素材及 SampleScene 未改；使用第 8 空圖層；Unity Web 的 URP 序列化差異已記錄。 |
| GEN-04 | PASS | scene-validation.txt、font-validation.txt、validate.txt；六場景缺脚本 0、引用有效；真實測試與 Web 編譯成功。 |
| BASE-01 | PASS | P: WallsCeilingAndDeceleration、LongShortAndNoDoubleJump；W: 四關正常按鍵與可見角色位置。 |
| BASE-02 | PASS | P: WallsCeilingAndDeceleration、LongShortAndNoDoubleJump；W: 四關正常按鍵與可見角色位置。 |
| BASE-03 | PASS | P: WallsCeilingAndDeceleration、LongShortAndNoDoubleJump；W: 四關正常按鍵與可見角色位置。 |
| BASE-04 | PASS | P: CoyoteAndBufferWindows、HeldKeysAndResetSuppression；窗口內外與重試舊按鍵。 |
| BASE-05 | PASS | jump-measurement.txt；H=2.92320、D=5.16000、B=.90，固定步 .02。 |
| BASE-06 | PASS | P: ActualRenderRates 與 RenderCadenceDoesNotAlterSimulation；render-rates.txt，位移容差 .015。 |
| BASE-07 | PASS | P: DeathReviewKeepsOnlyLivingFrames、PreparationResetAndDeathDiscard、FreezeCannotOverwriteAndPauseStopsClock；危險與 R/E/Q 同步時只合法轉移。 |
| FREEZE-01 | PASS | P: FreezeNormalSolution、FreezeCannotOverwriteAndPauseStopsClock、HeldKeysAndResetSuppression；保存後立即回出生點，不連續覆寫。 |
| FREEZE-02 | PASS | P: FreezeNormalSolution、FreezeCannotOverwriteAndPauseStopsClock、HeldKeysAndResetSuppression；保存後立即回出生點，不連續覆寫。 |
| FREEZE-03 | PASS | P: EchoDisappearsAndDoesNotPullFromBelow、EchoCeilingAndWalkOff、FreezeNormalSolution；底下不吸附、上方承載、走離失效。 |
| FREEZE-04 | PASS | W: L01 空中／L02 站立定格畫面；生成頂面亮線與 PlayerTuning 固定背寬／背高一致，不隨 sprite 外形。 |
| FREEZE-05 | PASS | P: FreezeNormalSolution、FreezeCannotOverwriteAndPauseStopsClock、HeldKeysAndResetSuppression；保存後立即回出生點，不連續覆寫。 |
| RESET-01 | PASS | P: LongPreparationAndFiftyRetries（50 次 R）、FreezeCannotOverwriteAndPauseStopsClock（10 次死亡）；同一快照／物件數不變。 |
| RESET-02 | PASS | P: PreparationResetAndDeathDiscard；準備 R 清 recorder／Clock，Memory 仍 null。 |
| RESET-03 | PASS | W: E→暫停→重新錄製→保留記憶→仍為利用輪；再確認清除→準備輪；web-rerecord-confirm.png。P: Rerecord 後門板關閉。 |
| RESET-04 | PASS | P: DeathReviewKeepsOnlyLivingFrames、PreparationResetAndDeathDiscard、FreezeCannotOverwriteAndPauseStopsClock；危險與 R/E/Q 同步時只合法轉移。 |
| RESET-05 | PASS | P: HeldKeysAndResetSuppression；W: 失焦／暫停後恢復未自動移動，Q 必須新按。 |
| L01-01 | PASS | P: FreezeNormalSolution；W: web-L01-complete.png，方向／Space／E 真實輸入。 |
| L01-02 | PASS | P: NoMemoryCannotClimb，x=8/10/11.5/12.5；高台4.5>H；LEVELS.md。 |
| TRACE-01 | PASS | E: LatestWindow(3/10/15/60)，固定容量501、最近窗口含端點。 |
| TRACE-02 | PASS | E: ImmutableAndWaiting、LatestWindow；保存後覆寫 ring 不改快照，原世界 x=12 與2秒等待保留。P: TraceNormalSolution。 |
| TRACE-03 | PASS | E: ImmutableAndWaiting、LatestWindow；保存後覆寫 ring 不改快照，原世界 x=12 與2秒等待保留。P: TraceNormalSolution。 |
| TRACE-04 | PASS | E: ImmutableAndWaiting、LatestWindow；保存後覆寫 ring 不改快照，原世界 x=12 與2秒等待保留。P: TraceNormalSolution。 |
| TRACE-05 | PASS | E: InvalidInput；0/1、.2秒、NaN、Infinity、重複時間拒絕。 |
| TRACE-06 | PASS | P: TraceNormalSolution、TraceCannotOverwriteAfterDeathAndRepeatedQ；Ready 不支撐、Q 一次、重試復位。 |
| TRACE-07 | PASS | P: TraceNormalSolution、TraceCannotOverwriteAfterDeathAndRepeatedQ；Ready 不支撐、Q 一次、重試復位。 |
| TRACE-08 | PASS | P: TraceNormalSolution 結束作用停用 + EchoDisappearsAndDoesNotPullFromBelow 承載失效後下落；W: Finished 文字與殘影消散。 |
| TRACE-09 | PASS | P: TraceNormalSolution、TraceCannotOverwriteAfterDeathAndRepeatedQ；Ready 不支撐、Q 一次、重試復位。 |
| TRACE-10 | PASS | P: DeathReviewKeepsOnlyLivingFrames（停留2秒不追加）、PreparationResetAndDeathDiscard；Q保存活著窗口、R丟棄。 |
| TRACE-11 | PASS | P: TraceCannotOverwriteAfterDeathAndRepeatedQ；Trace 利用輪死亡10次仍相同快照。 |
| TRACE-12 | PASS | P: PreparationResetAndDeathDiscard、DeathReviewKeepsOnlyLivingFrames；錄製／播放暫停的 Clock／PlaybackTime 不變。 |
| CARRY-01 | PASS | P: EchoCarry 四組水平／上升／下降／斜向；相對誤差<.005；起跳 v.y=13.36，不繼承平台速度。 |
| CARRY-02 | PASS | P: EchoCarry 四組水平／上升／下降／斜向；相對誤差<.005；起跳 v.y=13.36，不繼承平台速度。 |
| CARRY-03 | PASS | P: EchoDisappearsAndDoesNotPullFromBelow、EchoCeilingAndWalkOff；底下接近、頂面、走離、消失、ResetAt。 |
| CARRY-04 | PASS | P: EchoCarry 四組水平／上升／下降／斜向；相對誤差<.005；起跳 v.y=13.36，不繼承平台速度。 |
| CARRY-05 | PASS | P: EchoDisappearsAndDoesNotPullFromBelow、EchoCeilingAndWalkOff；底下接近、頂面、走離、消失、ResetAt。 |
| CARRY-06 | PASS | P: EchoCannotCarryThroughWorld、EchoCeilingAndWalkOff、LowerRouteCannotRideThroughSeparation；牆與天花板阻擋承載。 |
| L03-01 | PASS | P: TraceNormalSolution；W: web-L03-complete.png，同一記憶 R 重試調整第二跳後通關。 |
| L03-02 | PASS | P: TraceLevelFreezeSweepCannotReachExit；12組上升高度freezeTick=2,4,…24；幾何2H<6.3<2H+B，詳 LEVELS.md。 |
| PLATE-01 | PASS | P: LegalSourcesOnly、PressureNormalSolutionAndReset、TimingNormalSolution；合法grounded來源OR；空中／inactive排除。 |
| PLATE-02 | PASS | P: LegalSourcesOnly、PressureNormalSolutionAndReset、TimingNormalSolution；合法grounded來源OR；空中／inactive排除。 |
| PLATE-03 | PASS | P: LegalSourcesOnly、PressureNormalSolutionAndReset、TimingNormalSolution；合法grounded來源OR；空中／inactive排除。 |
| DOOR-01 | PASS | P: PressureSoloAndAirborneFreezeFail；離板立即關門，空中定格無作用；頂門接天花板。有限路徑測試與幾何，不是全操作窮舉。 |
| DOOR-02 | PASS | P: DoorProtectsOnlyActualOccupant；門洞內保護，離開即關。 |
| DOOR-03 | PASS | P: PressureNormalSolutionAndReset、DoorProtectsOnlyActualOccupant；重置先關，再按保留合法記憶重算。 |
| L02-01 | PASS | P: PressureNormalSolutionAndReset；W: web-L02-complete.png。 |
| L02-02 | PASS | P: PressureSoloAndAirborneFreezeFail；離板立即關門，空中定格無作用；頂門接天花板。有限路徑測試與幾何，不是全操作窮舉。 |
| CRUMBLE-01 | PASS | P: CrumbleIgnoresSideAndEcho、CrumbleTimerResetsWithoutOldCallbacks；只有活角色頂面ground支撐啟動。 |
| CRUMBLE-02 | PASS | P: CrumbleTimerResetsWithoutOldCallbacks、TimingNoMemoryAndCrumblePauseSafePoint；暫停／完成崩塌／R及超過舊倒數無殘留回呼。 |
| CRUMBLE-03 | PASS | P: CrumbleTimerResetsWithoutOldCallbacks、TimingNoMemoryAndCrumblePauseSafePoint；暫停／完成崩塌／R及超過舊倒數無殘留回呼。 |
| L04-01 | PASS | P: TimingNormalSolution；W: web-L04-complete.png，實際保存9.4秒，A/B等待由按鍵產生。 |
| L04-02 | PASS | P: TimingFreezeCannotOpenBothDoors（A/B各一次）、TimingNoMemoryAndCrumblePauseSafePoint（無記憶）。 |
| L04-03 | PASS | P: TimingWithoutWaitingFailsAtRequiredDoors 對照 TimingNormalSolution；初版失敗已藉上層幾何修正。 |
| L04-04 | PASS | P: LowerRouteCannotRideThroughSeparation，腳底<=2.52；門接頂、崩塌下危險帶、外牆；幾何及針對性路徑。 |
| L04-05 | PASS | P: TimingNoMemoryAndCrumblePauseSafePoint；安全區 x25 等4秒仍 y5、Playing。此為隔離fixture，非通關證據。 |
| FLOW-01 | PASS | W: 同一最終建置，主選單→L01→L02→L03（R重試）→L04→Ending；web-L01/02/03/04-complete.png、web-ending.png。 |
| FLOW-02 | PASS | P: 四個 LevelTests 各直接載入正式場景；W: Enter 逐關切換與暫停回主選單；無跨場景記憶。 |
| UI-01 | PASS | W: web-mainmenu-960.png、web-mainmenu-1920.png、web-instructions-1920.png、web-audio-pause-1920.png，四關／結尾截圖；font-validation.txt 掃描全部 runtime 非ASCII 字元。 |
| UI-02 | PASS | W: Freeze 可踩、Trace 僅預覽／可踩／已消散 HUD，加亮線／虛線；四關實際錄製與回放觀察。 |
| UI-03 | PASS | P: 暫停時鐘與输入suppression；W: Esc、P、確認取消、點 QA header 引發失焦暫停、回復無舊輸入。 |
| UI-04 | PASS | W: web-L04-layout.png 與最終 web-L04-complete.png；上／下層、A/B標號連線、固定安全區可辨識。前者為同幾何較早截圖。 |
| UI-05 | NOT RUN | 無獨立新手測試者；未宣稱10–15分鐘首次遊玩時長或理解率。 |
| PERF-01 | PASS | P: LongPreparationAndFiftyRetries；60秒ring=501；50次重試物件22固定，retry-performance.txt。 |
| PERF-02 | PASS | render-rates.txt、retry-performance.txt、browser-cadence.txt；裝置與測量限制見下方。 |
| BUILD-01 | PASS | web-build.txt：Succeeded，0 errors、1 warning；真實data/framework/loader/wasm。 |
| BUILD-02 | PASS | package-validation.json；實際解壓、CRC、全部index引用、WASM magic、逐檔相同；ZIP根目錄index.html。 |
| WEB-01 | PASS | W: HTTP /Web/ 成功載入真實Unity runtime；四關完整運行，無遊戲載入阻塞。主控台警告與無來源例外見下方，沒有隱藏。 |
| WEB-02 | PASS | W: E/Q/R、P/Esc、焦點、逐關切換及兩個音量滑桿操作；web-audio-pause-1920.png。未做外接音訊設備或主觀聽感評估。 |
| WEB-03 | PASS | W: 同一最終建置，主選單→L01→L02→L03（R重試）→L04→Ending；web-L01/02/03/04-complete.png、web-ending.png。 |
| HANDOFF-01 | PASS | STATUS／ARCHITECTURE／LEVELS／TEST_REPORT／BUILD／LICENSES；Artifacts/Web 與實際ZIP，沒有發布或push。 |

## Web 端到端方法與限制

HTTP server：`python3 -m http.server 8765 --bind 127.0.0.1 --directory Artifacts`。外部 `Artifacts/QA/browser.html` iframe 載入不修改的 final Web；只發送 DOM keydown/keyup，從準備輪實際錄製，不讀寫Unity狀態、不傳送角色、不注入快照、不呼叫完成。各關的實際通關畫面及最後Ending已核對。

第三關最初的自動時間軸曾跳太早而失敗，保留原錄製，透過R重試、延後第二跳約 .16秒後成功。成功重試輸入保存於 `solution-L03-retry-browser.json`；當時暫以第一關輸入按鈕載入，因此第三關完成截圖上方寫L01 inputs，遊戲HUD與場景仍是03。原本第一關JSON已還原，QA新增明確Retry L03按鈕。此結果證明可操作解法及重試保留，不代表不熟悉解法的玩家都能立即通關。

機制隔離測試允許 ResetAt 安排牆壁／危險／安全點fixture；四關正常通關與Web解法均只靠玩家輸入，沒有把fixture位置安排冒充通關。

## 效能量測

- 真實Editor渲染目標30/60/120，實測30.01/60.00/119.99 FPS；每次100固定步，x=11.75999，容差.015。不是跨平台位元一致宣稱。
- 50次同步重試合計2.077ms；物件數22固定。Unity allocated memory 528,854,499→528,880,099 bytes（+25,600，單次樣本，不能宣稱零配置或已排除所有長時間洩漏）。
- 瀏覽器結尾畫面5秒RAF：中位16.70ms，p95 18.30ms，298樣本。這是頁面渲染回呼間隔，不冒充Unity Profiler CPU/GPU frame time，也不代表所有裝置。

## 已知非阻塞項與未測項

- Web build 1 warning；瀏覽器提示URP的Edge Adaptive Spatial Upsampling shader被剝除／不支援，PostProcessing pass不執行。本demo不使用該效果，實際場景正常渲染並通關。
- `browser-console.json` 保留幾次載入時無source URL的MutationObserver.observe TypeError。已查本專案HTML／loader／framework無MutationObserver字串，推測屬瀏覽器附加環境，來源仍未確認；不能把它說成已修復或主控台零錯誤。未造成遊戲載入／輸入／四關流程阻塞，未觀察到Unity NullReference或Missing Script。
- UI-05新手試玩NOT RUN；Safari／Firefox、手機觸控、外接音訊設備未测。本規格為鍵盤桌面demo，無需帳號或伺服器。
- 無公開發布、無Git commit/push。後續若要發布，使用者可自行上傳已驗證ZIP。

## 2026-11-17 — Forest and Grand Waterfall art
- PASS — Unity real Editor asset generation (`unity command eval 'OneMoreTime.EditorTools.WorldOneArtBuilder.Build(); ...'`); PNG imports, sprites, TileBase assets, prefabs and gallery scene saved with Unity APIs.
- PASS — `unity command run_tests --mode playmode --filter WorldOneArtTests --async_tests --format json`: 2/2 passed, 0 failed (0.23 s reported by runner).
  - ArtLoopsBackgroundAndCheckpoint: 4 frames per tile, transparent water air, drowning progression/final frame, stone activation/idle, background covers view at low/middle/high elevations.
  - DeepWaterDrownsThenRespawnsWithoutReload: live sprite hidden during sequence, one death, restored at start, same scene remains loaded.
- PASS — camera-render inspection for water transparency, background, goat/stone relative size, drowning frame; screenshots in `Artifacts/Logs/worldone-*.png` (local evidence, not runtime assets).
- Initial compile caught unsupported NUnit `Is.AnyOf`; replaced with supported assertion and reran successfully. CLI recompile wrapper dropped its connection during domain reload; subsequent Editor eval/test execution confirmed compilation rather than assuming wrapper success.
- Initial water sheet had opaque white air; regenerated transparency with imagegen and verified alpha=0 in Unity. Impact foam adjusted to meet waterfall body in final prefab.
- NOT RUN — full game regression, standalone player build, and human playthrough of a new World 1 level. This task delivers reusable art and a debug gallery; no new room layout was requested.

### 2026-11-17 — Redrawn drowning sequence
- PASS: revised sprite sheet imported and existing six Sprite assets updated through Unity `WorldOneArtBuilder.BuildDrowning()`; frame pivots measured from opaque turquoise surface rows.
- PASS: inspected actual camera render of all six frames, including the three opening poses; horizontal silhouette, hidden submerged limbs, aligned surface. Evidence: `Artifacts/Logs/drowning-redraw.png`.
- PASS: `unity command run_tests --mode playmode --filter WorldOneArtTests --async_tests --format json`, 2/2 passed, 0 failed, runner duration 0.3 s. Sequence completion and same-room drowning respawn preserved.

### 2026-11-17 — Looping background
- PASS: Unity builder saved updated background sprite/material/prefab/gallery, shader supported by Editor renderer.
- PASS: `unity command run_tests --mode playmode --filter WorldOneArtTests --async_tests --format json`: 3 passed / 0 failed, duration 0.35s. Checks full-repeat phase equivalence on both axes, negative/high travel (-1000 to 2000), camera coverage and existing animation/respawn behaviors.
- PASS: actual camera render inspected with both wrap boundaries centered (`Artifacts/Logs/background-loop-wrap.png`). Edge overlap avoids a hard image cut; overlapping scenery has a soft mist-like blend in the joining strips.
- NOT RUN: standalone build; extended human gameplay session.


# 2026-12-12 — Independent forest-area art preview

Base67d5b3a; branch art/area01-foothill-preview; Main_Room01/02/03 only. New entry Assets/Area01ArtPreview/Area01_ArtPreview.unity, F8/screen button switches same camera. Original scenes/assets/packages hashes unchanged; only additive entry in Build Settings.39 approved source textures; no overlay collision. Real PlayMode7/7 PASS,13paired views, original Room1 route, current Room2 route to checkpoint, Room3 shuttle/timer checks; old Room2 fixture same upstream failure in both art modes. No full Room2 final gap/Room3 tower/full campaign/Web/device claim. No push/publication. See AREA01_ART_PREVIEW.md and Artifacts/Area01ArtPreview.


# 2026-12-12 — Preview-only area touring tools

Explicit preview entry injects development-only PreviewTour: free camera, actual three-room list, roomBounds overview, waypoint jumps, 1u grid, separate room simulation and imported water clock. Full viewport only during browsing; returning restores source input/camera/ticking. Real PlayMode 10/10 PASS (7 previous +3 touring), including injected Input System keyboard/mouse events; three composited Game screenshots. Original3080 Assets/Packages baseline hashes unchanged. No whole-room2/3 solution, release/Web/device or extended physical mouse claim. See AREA01_ART_PREVIEW.md and Artifacts/Area01ArtPreview/Tour. No push/publication.


# 2026-12-13 Area02 waterfall actual-room art preview

Base33387dc, branch art/area02-preview; explicit Area02_ArtPreview loads actual Main_Room05/06/08 with additive editable overlays.2757 visual renderers,zero newphysics;196 approvedPNG references. PlayMode22/22 PASS incl controls/clockrestore,1000step original/new trajectory,selected real jumps/crate route and mechanisms; no full three-room completion claim.34 frame-gated GPU paired screenshots; source3512files unchanged except additiveBuildSettings,Area01 123files unchanged. Manual edit rebuild refusal tested. FormalMainMenu scenes remain original visuals. No push/publication. See AREA02_ART_PREVIEW.md and Artifacts/Area02ArtPreview.


# 2026-12-13 Area03 cave actual-room art preview

Base33387dc, existingart/area02-preview; additiveAssets/Area03ArtPreview for Campaign/Area03_Room01-03 (six sections).42approvedPNG references,348visual renderers,358source paths,zero newphysics/missingrefs; original-state read-only bindings with unique sibling paths. PlayMode8/8 PASS including all three full authored routes and transitions,Sunstone reverse delivery,state restore,input/visual control,fog-inspection isolation.42pairedGPU shots plus2fog inspection/restoration.4087 pretask Assets/Packages/ProjectSettings unchanged except addedBuildSettings entry;Area02 245files/Area01 123files unchanged.Original and PrefabMode rebuild refusals tested. FormalMainMenu staysoriginal art; preview loads real rooms.No push/publication.SeeAREA03_ART_PREVIEW.md.


2026-12-13 第二區河流修訂：最終24項PlayMode通過(0失敗)，三房12張native GPU同鏡位水體修訂前後圖，重複Patch三Prefab bytes相同，4245來源基線核對非Area02資產未變。詳AREA02_WATER_REVISION.md與Artifacts/Area02WaterRevision。未跑全遊戲長時間手動通關。


2026-12-13 第三區岩層修訂：最終9項PlayMode通過；三房原8項路線／機關／回溯測試加1項岩層路線遮擋檢查。30張native GPU前後對照，既有Overlay元件／引用／TRS一致，4980檔基線核對僅Area03更動。完整證據見Artifacts/Area03RockRevision與AREA03_ROCK_REVISION.md；未作長時間人工多路線試玩。


2026-12-13第三區粗岩材：Unity最終12項PlayMode通過，0失敗；包括既有三房路線／倒播／狀態恢復／巡覽、岩層路線可見性、6變體XY接縫與固定分布、所有原岩層／洞頂alpha精確相同、新舊頂緣與背景Renderer bounds相同。30張native GPU同鏡位材質前後比較。5015檔來源核對只更動Area03，第一區9個手調Generated檔hash未變；ZIP CRC／SHA驗證。未長時間人工探索所有支線。詳AREA03_COARSE_ROCK_MATERIAL.md。


2026-12-14 最小視覺修訂：第三區三房背景重用現有SixRooms/Gallery.png，以深藍青藍低對比遠柱替代密紋背景，既有粗岩地層／機關未改。第二區Main_Room05/06/08補18段瀑布背襯岩壁（每段一個無碰撞SpriteRenderer，sorting -28），重用素材主案SandRockWall整圖，32PPU／Point；水流／水花在前，河面遮住底端，無新增站立面。瀑布動畫、Sprite、renderer參數、變換與比例已逐項核對不變。
真實Unity檢查第三區代表鏡位、第二區三房（短／長／交錯瀑布）；新圖層引用與排序抽查通過，無新Collider。只做視覺檢查，未重跑整遊戲或通關測試。未重新生成圖片，未重建全房、未封包、未push／發布。原Prefab在Artifacts/VisualAdjustment_20261214/Before逐檔保留。Unity保持Main_Room06巡覽／模擬暫停，水動畫播放。
畫面：Area03_Background.png、Area02_Room05_RockBacking.png、Area02_Room06_RockBacking.png、Area02_Room08_RockBacking.png；都在Artifacts/VisualAdjustment_20261214/。

## 2026-12-14 · CampaignArt

- PASS／Unity Editor 6000.6.0f1。執行 unity command run_tests --mode playmode --filter CampaignArtTests --async_tests，再用 test_status 取得結果。15 房各一套正確區域的美術，巡覽工具數為零，圖層未增加 Collider2D，保留死亡計數與主線身份，測試洞窟暫停、繼續、重生及山頂退出。
- PASS／由主選單呼叫 StartJourney、EnterLevel，經 GameStructure.Advance 逐房轉接，另以 StartArea 及 OpenRoom 測試選關。五個獨立預覽入口各有一個巡覽工具，透過 SetArt 切回原版再恢復。截圖與載入紀錄在本機 Artifacts/CampaignCheck/index.html、check.txt、preview.txt。截圖為 Editor，攝於補上正式流程飄雪與落花更新之前。
- PASS／macOS IL2CPP 非開發版，SceneFlow.CampaignScenePaths 共 18 場景。BuildReport Succeeded，包含五個 Resources 引用、五份原美術庫與 15 個 Overlay。唯一記錄錯誤是 /api/exec 等待主執行緒超過 5000ms，建置完成後再次讀取報告確認。見本機 Artifacts/CampaignCheck/build.txt。
- NOT RUN／未逐房實際解謎走到出口、未實按全部鍵位，未在獨立 Player 走完 15 房，未測 Web。當前主線沒有磁碟讀檔入口。
