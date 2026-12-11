using UnityEngine;
using OneMoreTime;
public static class CaveVisualChecks {
 public static string RoomFour(){
  var room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);
  room.player.ResetAt(new Vector2(86,43.5f));room.Step(new InputFrame{freeze=true,held=true},.02f);room.Step(new InputFrame{freeze=true},.02f);
  room.player.ResetAt(new Vector2(90,47));room.Step(default,.02f);for(int i=0;i<160;i++)room.Step(default,.02f);room.FrameCamera();
  ScreenCapture.CaptureScreenshot("Artifacts/QA/ChapterTwo-20261121/room4-memory.png");return "Room 4 visual fixture; resonance="+room.resonance.Latched;
 }
 public static string RoomFive(){
  var room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);
  room.player.ResetAt(room.resonance.captureArea.center);room.Step(new InputFrame{freeze=true,held=true},.02f);room.Step(new InputFrame{freeze=true},.02f);
  room.player.ResetAt(new Vector2(64,45));room.Step(default,.02f);room.Step(new InputFrame{trace=true},.02f);for(int i=0;i<60;i++)room.Step(default,.02f);room.Step(new InputFrame{trace=true},.02f);
  room.player.ResetAt(new Vector2(132,53.5f));room.Step(new InputFrame{trace=true},.02f);room.Step(default,.02f);for(int i=0;i<160;i++)room.Step(default,.02f);room.FrameCamera();
  ScreenCapture.CaptureScreenshot("Artifacts/QA/ChapterTwo-20261121/room5-stone-gate.png");return "Room 5 visual fixture; gate="+room.timedGate.Open+"; seconds="+room.timedGate.Remaining;
 }
}
