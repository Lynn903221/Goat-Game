# Cave validation tools

Run from the project root with the Unity Pipeline Editor connected.

```sh
unity command run_script --file Tools/Cave/CaveBuildValidation.cs --entry CaveBuildValidation.Run
```

`CaveBuildValidation` runs only in Edit Mode. It checks all five saved scenes for missing scripts/references and compares object/mechanism counts before and after regenerating only Rooms 4–5 and selection (BuildLaterRooms).

For segment reachability, open a Cave_Room scene, enter Play Mode, then run:

```sh
unity command run_script --file Tools/Cave/CaveRouteProbe.cs --entry CaveProbe.Inspect
```

`CaveRouteProbe` seeds the player at each segment start and sends actual `InputFrame` commands through `CaveRoom.Step`. It does not prove an uninterrupted full playthrough. Rooms 3–5 falling stones are first triggered through their echo-input API and allowed to fall; this checks the cleared route. Room 1's two freeze gaps intentionally fail the no-memory probe and are covered by `CaveRoomTests.BothRoomOneFreezeGapsCanBeClimbed` instead. The tool leaves AutoTick disabled during inspection; exit Play Mode afterward.

Real test runs:

```sh
unity command run_tests --mode playmode --filter CaveRoomTests --async_tests
unity command test_status
```

On the installed Pipeline 0.7 package, switching filtered suites in one Editor session sometimes returns a completed run with zero tests. Zero is not PASS. Reopen only an agent-owned, saved Editor for a fresh suite, or upgrade the plugin separately with the user's approval. Prior three-room evidence is in `Artifacts/QA/CaveRooms-20261121/`; current chapter evidence is in `Artifacts/QA/ChapterTwo-20261121/`.


Continuous puzzle suffixes (Play Mode, correct Room 4 or Room 5 loaded):

```sh
unity command run_script --file Tools/Cave/CaveFinaleRoute.cs --entry CaveFinaleRoute.RoomFour
unity command run_script --file Tools/Cave/CaveFinaleRoute.cs --entry CaveFinaleRoute.Run
```

These seed only the initial checkpoint. Later travel, E/Q, waits, respawns, riding and the timed gate use actual InputFrame through Step. Room 5 does not pre-clear hazards. These are not full-room or five-room human playthroughs. Native screenshot fixtures in CaveVisualChecks.cs set poses solely for checking presentation; they are not gameplay evidence. Exit Play afterward. See Docs/Codex/CHAPTER_TWO.md for measured results and the single-memory adaptation.


Full-room flow audit (latest):

```sh
# Open a freshly loaded Cave_Room in Play Mode. It must still be at its spawn checkpoint.
unity command run_script --file Tools/Cave/CaveFullRoute.cs --entry CaveFullRoute.Run --caller plugin --skill unity-pipeline --format json
```

This starts from the real spawn, uses actual movement/E/Q/waits, and never seeds a pose or clears hazards. Room 3 waits at safe ledges. It fails if a checkpoint beyond spawn was already reached; reload before rerunning. AutoTick is left disabled; stop Play afterward.

To verify the whole chapter, call CaveChapter.Start in Play Mode, run this tool in Room 1, then step its completed CaveRoom 45 ticks (0.02 seconds) to dispatch the real next-scene transition. Run the tool in each newly loaded room, through Room 5. Do not seed goals or call Advance manually. Logs are in Artifacts/QA/ChapterTwoFlow-20261121/. This is a known-solution InputFrame playthrough, not a human keyboard playtest. Details and initial failures are documented in Docs/Codex/CHAPTER_TWO_FLOW_REVIEW.md.

CaveFlowSceneTuning.Apply is an Edit Mode Unity-API migration for the specific Room 3 warning distances, Room 4 falling-stone position and Room 5 plate appearance; matching values live in CaveRoomBuilder. It refuses dirty scenes and does not regenerate unrelated room objects. Baseline snapshots must be kept before applying it.
