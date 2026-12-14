#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace OneMoreTime.Tests {
public class CaveRoomTests {
 const string Folder="Assets/_OneMoreTime/Scenes/Cave/";
 CaveRoom room;
 IEnumerator Load(int n){CaveChapter.Leave();EditorSceneManager.LoadSceneInPlayMode(Folder+"Cave_Room0"+n+".unity",new LoadSceneParameters(LoadSceneMode.Single));yield return null;room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);}
 void Tick(int count,InputFrame input=default){for(int i=0;i<count;i++){room.Step(input,.02f);input.jump=input.freeze=input.trace=input.retry=false;}}
 void TraceButton(){
  bool save=room.Recording;
  if(room.replay.Memory==null&&!save){for(int i=0;i<14;i++)room.Step(default,.02f,true);room.Step(default,.02f,false);return;}
  room.Step(default,.02f,true);room.Step(default,.02f,false);
  if(save)for(int i=0;i<110&&room.replay.State==RewindPlaytest.Mode.Rewinding;i++)room.Step(default,.02f);
 }
 [UnityTest]public IEnumerator IndependentScenesAndSafeCheckpoints(){
  for(int n=1;n<=3;n++){yield return Load(n);Assert.AreEqual(n,room.roomNumber);Assert.IsFalse(room.Recording);Assert.IsNull(room.Memory);Assert.Greater(room.mushrooms.Length,8);Assert.GreaterOrEqual(room.checkpoints.Length,3);Assert.Greater(room.crumbles.Length,n==1?1:0);Assert.AreEqual(1,Object.FindObjectsByType<PlayerMotor2D>(FindObjectsSortMode.None).Length);Tick(15);Assert.AreEqual(0,room.Deaths);Assert.AreEqual("Cave_Room0"+n,SceneManager.GetActiveScene().name);foreach(var checkpoint in room.checkpoints){room.player.ResetAt(checkpoint.transform.position);Tick(1);Assert.That(Vector2.Distance(room.RespawnPoint,checkpoint.transform.position),Is.LessThan(.1f));room.Step(new InputFrame{retry=true},.02f);Assert.That(Vector2.Distance(room.player.Position,checkpoint.transform.position),Is.LessThan(.1f));}}
 }
 [UnityTest]public IEnumerator FreezeAndTraceCoexistAcrossDeathAndReset(){
  yield return Load(1);Tick(2);var position=room.player.Position;
  room.Step(new InputFrame{freeze=true},.02f);var frozen=room.Memory;Assert.AreEqual(MemoryKind.Freeze,frozen.Kind);Assert.IsTrue(room.shutter.HasSnapshot);Assert.AreEqual(position,room.player.Position);
  Tick(18);room.player.ResetAt(new Vector2(3,1));room.Step(new InputFrame{freeze=true},.02f);Assert.AreNotSame(frozen,room.Memory);Assert.That(room.Memory.FreezePose.position.y,Is.EqualTo(1));Tick(18);
  var kept=room.Memory;for(int i=0;i<10;i++){room.Step(new InputFrame{retry=true},.02f);Assert.AreSame(kept,room.Memory);}
  TraceButton();Assert.IsTrue(room.Recording);Assert.IsTrue(room.shutter.HasSnapshot);Tick(20);TraceButton();Assert.AreEqual(MemoryKind.Trace,room.Memory.Kind);Assert.IsFalse(room.echo.Active);var trace=room.Memory;
  TraceButton();Assert.AreEqual(PlaybackState.Playing,room.Playback);Tick(3);TraceButton();Assert.That(room.PlaybackTime,Is.LessThan(.05f),"A tap restarts the replay");
  room.Step(new InputFrame{retry=true},.02f);Assert.AreSame(trace,room.Memory);Assert.AreEqual(PlaybackState.Ready,room.Playback);
  room.Step(new InputFrame{freeze=true},.02f);Assert.IsTrue(room.shutter.HasSnapshot);Assert.AreSame(trace,room.replay.Memory);Tick(18);
  for(int i=0;i<14;i++)room.Step(default,.02f,true);Assert.IsTrue(room.Recording);Tick(20);room.player.ResetAt(new Vector2(0,-20));Tick(1);Assert.AreEqual(RewindPlaytest.Mode.Rewinding,room.replay.State);Assert.NotNull(room.replay.Memory);Assert.AreEqual(1,room.Deaths);Tick(120);Assert.AreEqual(RewindPlaytest.Mode.Ready,room.replay.State);Assert.IsTrue(room.shutter.HasSnapshot);
 }
 [UnityTest]public IEnumerator MushroomsLaunchWithoutJumpAndHazardsRespawn(){
  yield return Load(2);var m=room.mushrooms[0];room.player.ResetAt((Vector2)m.transform.position+Vector2.up*.2f);Tick(1);Assert.Greater(room.player.Velocity.y,15);Assert.AreEqual(1,m.Bounces);Tick(5);Assert.Greater(room.player.Position.y,m.transform.position.y+1.2f,"Releasing Space must not cancel mushroom impulse");
  var hazard=room.hazards.First(h=>!h.falling);var saved=room.RespawnPoint;room.player.ResetAt(hazard.volume.bounds.center);int deaths=room.Deaths;Tick(1);Assert.Greater(room.Deaths,deaths);Assert.That(Vector2.Distance(saved,room.player.Position),Is.LessThan(.1f));
 }
 [UnityTest]public IEnumerator MossCanBrakeAndCrumbleResetsOnlyOnRetry(){
  yield return Load(2);var moss=Object.FindAnyObjectByType<CaveMoss>();var solid=moss.GetComponent<BoxCollider2D>();room.player.ResetAt(new Vector2(moss.transform.position.x-.5f,solid.bounds.max.y));Tick(12,new InputFrame{move=1,held=true});float before=room.player.Velocity.x;Tick(3);Assert.Greater(room.player.Velocity.x,0);Assert.Less(room.player.Velocity.x,before);
  var c=room.crumbles[0];room.player.ResetAt(new Vector2(c.transform.position.x,c.solid.bounds.max.y));Tick(45);Assert.IsTrue(c.Collapsed);Assert.IsFalse(c.solid.enabled);room.player.ResetAt(room.spawn);Tick(100);Assert.IsTrue(c.Collapsed);room.Step(new InputFrame{retry=true},.02f);Assert.IsFalse(c.Collapsed);Assert.IsTrue(c.solid.enabled);
 }
 [UnityTest]public IEnumerator EchoTriggersFallingStonesButFinalCeilingIsStatic(){
  yield return Load(3);var h=room.hazards.First(x=>x.falling);h.ResetState();var start=h.transform.position;
  h.Tick(new Vector2(-200,-200),(Vector2)start+Vector2.down*3,true,.02f);Assert.Greater(h.Warning,0);for(int i=0;i<30;i++)h.Tick(new Vector2(-200,-200),Vector2.zero,false,.02f);Assert.Less(h.transform.position.y,start.y);h.ResetState();Assert.AreEqual(start,h.transform.position);
  Assert.IsFalse(room.hazards.Any(x=>x.falling&&x.transform.position.x>=92));Assert.AreEqual(2,room.hazards.Count(x=>!x.falling&&x.volume.size.x==22));
 }
 [UnityTest]public IEnumerator BothRoomOneFreezeGapsCanBeClimbed(){
  yield return Load(1);
  foreach(var pair in new[]{new Vector4(38,18,38,22),new Vector4(50,24,47,29)}){
   var start=new Vector2(pair.x,pair.y);room.player.ResetAt(start);Tick(1);room.Step(new InputFrame{jump=true,held=true},.02f);Tick(6,new InputFrame{held=true});room.Step(new InputFrame{freeze=true,held=true},.02f);Tick(18);
   Assert.AreEqual(MemoryKind.Freeze,room.Memory.Kind);room.player.ResetAt(start);Tick(1);room.Step(new InputFrame{jump=true,held=true},.02f);Tick(65,new InputFrame{held=true});Assert.IsTrue(room.player.OnEcho,"Must actually land on frozen goat");
   room.Step(new InputFrame{jump=true,held=true},.02f);bool reached=false;
   for(int t=0;t<90;t++){float dx=pair.z-room.player.Position.x;room.Step(new InputFrame{move=Mathf.Abs(dx)>.15f?Mathf.Sign(dx):0,held=true},.02f);if((room.player.Grounded&&room.player.Position.y>=pair.w-.02f)||room.mushrooms.Any(m=>m.Bounces>0&&Vector2.Distance(m.transform.position,new Vector2(pair.z,pair.w))<.1f)){reached=true;break;}}
   Assert.IsTrue(reached,"Frozen goat must enable ledge "+pair);
  }
 }
 [UnityTest]public IEnumerator LaterRoomsStartIndependentlyAndResonanceKeepsFreezeDuringRecording(){
  for(int n=4;n<=5;n++){yield return Load(n);Tick(10);Assert.AreEqual(0,room.Deaths);Assert.IsFalse(room.ChapterMode);Assert.IsFalse(room.resonance.Latched);
   room.player.ResetAt(room.resonance.captureArea.center);room.Step(new InputFrame{freeze=true},.02f);Assert.IsTrue(room.resonance.Latched);Tick(18);
   room.player.ResetAt(room.spawn);TraceButton();Assert.IsTrue(room.Recording);Assert.AreEqual(MemoryKind.Freeze,room.Memory.Kind);Assert.IsTrue(room.resonance.support.enabled);Tick(20);TraceButton();Assert.AreEqual(MemoryKind.Trace,room.Memory.Kind);Assert.IsTrue(room.resonance.Latched);room.Step(new InputFrame{retry=true},.02f);Assert.IsTrue(room.resonance.Latched);
  }
 }
 [UnityTest]public IEnumerator RoomFourRecordedJumpCarriesPlayerToUpperLedge(){
  yield return Load(4);foreach(var h in room.hazards.Where(h=>h.falling)){h.Tick(Vector2.one*-999,(Vector2)h.transform.position+Vector2.down*2,true,.02f);for(int i=0;i<180;i++)h.Tick(Vector2.one*-999,Vector2.zero,false,.02f);}
  var start=new Vector2(90,47);room.player.ResetAt(start);Tick(2);TraceButton();Tick(65);room.Step(new InputFrame{jump=true,held=true},.02f);Tick(65,new InputFrame{held=true});TraceButton();
  Assert.NotNull(room.Memory);room.player.ResetAt(start);Tick(2);TraceButton();room.Step(new InputFrame{jump=true,held=true},.02f);bool carried=false;
  for(int i=0;i<120;i++){room.Step(new InputFrame{held=true},.02f);if(room.player.OnEcho&&room.player.Position.y>=50.7f){carried=true;break;}}
  Assert.IsTrue(carried,"Must ride the real recorded jump");room.Step(new InputFrame{jump=true,held=true,move=1},.02f);bool landed=false;
  for(int i=0;i<90;i++){room.Step(new InputFrame{move=room.player.Position.x<94?1:0,held=true},.02f);if(room.player.Grounded&&room.player.Position.y>=53.49f){landed=true;break;}}
  Assert.IsTrue(landed,"Replay rider must land on upper checkpoint ledge");
 }
 [UnityTest]public IEnumerator TimedGateAcceptsTraceWaitAndResetsWithoutCrushing(){
  yield return Load(5);var gate=room.timedGate;Assert.NotNull(gate);room.player.ResetAt(gate.plate.transform.position);Tick(3);Assert.IsTrue(gate.Open);Assert.That(gate.Remaining,Is.InRange(5.9f,6f));Tick(320);Assert.IsFalse(gate.Open,"Holding the plate must not extend the fixed six-second opening");
  room.player.ResetAt(room.spawn);TraceButton();room.player.ResetAt(gate.plate.transform.position);
  // Teleporting in a synchronous test skips the normal LateUpdate camera follow.
  room.FrameCamera();Tick(60);TraceButton();Assert.IsFalse(gate.Open);TraceButton();Tick(3);Assert.IsTrue(gate.EchoPressing);Assert.IsTrue(gate.Open);
  room.SetPaused(true);float left=gate.Remaining;Tick(30);Assert.AreEqual(left,gate.Remaining);room.SetPaused(false);Tick(70);Assert.IsFalse(gate.EchoPressing);Assert.IsTrue(gate.Open);Tick(320);Assert.IsFalse(gate.Open);
  room.player.ResetAt(gate.plate.transform.position);Tick(2);room.player.ResetAt(new Vector2(135,54));gate.Tick(room.player,room.echo,room.Memory,room.Playback,7);Assert.IsTrue(gate.Open);Assert.IsFalse(gate.solid.enabled,"Do not close onto the player after timeout");room.player.ResetAt(new Vector2(136,53.5f));gate.Tick(room.player,room.echo,room.Memory,room.Playback,.02f);Assert.IsFalse(gate.Open);Assert.IsTrue(gate.Passed,"Crossing at timeout must still count after the gate closes behind the player");
  room.Step(new InputFrame{retry=true},.02f);Assert.IsFalse(gate.Open);Assert.AreEqual(0,gate.Remaining);Assert.IsFalse(gate.Passed);Assert.AreEqual(PlaybackState.Ready,room.Playback);
  room.player.ResetAt(new Vector2(133,53.5f));Tick(70,new InputFrame{move=1});Assert.Less(room.player.Position.x,134.3f,"Closed stone gate must physically block the player");
 }
 [UnityTest]public IEnumerator CampaignCaveRoomsClearBothMemoriesOnTransition(){
  MainGameProgress.StartOver();GameStructure.StartArea(3);yield return null;
  foreach(var scene in new[]{"Area03_Room01","Area03_Room02","Area03_Room03"}){
   Assert.AreEqual(scene,SceneManager.GetActiveScene().name);
   room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);
   Assert.IsTrue(room.ChapterMode);Assert.IsNull(room.Memory);Assert.IsFalse(room.Recording);
   Assert.IsFalse(room.shutter.HasSnapshot);Assert.IsNull(room.replay.Memory);
   room.Step(new InputFrame{freeze=true},.02f);Tick(18);
   TraceButton();Tick(20);TraceButton();
   Assert.IsTrue(room.shutter.HasSnapshot);Assert.NotNull(room.replay.Memory);
   Assert.IsTrue(GameStructure.Advance(scene));yield return null;
  }
  Assert.AreEqual("Area04_Room01",SceneManager.GetActiveScene().name);
  room=Object.FindAnyObjectByType<CaveRoom>();Assert.IsFalse(room.shutter.HasSnapshot);Assert.IsNull(room.replay.Memory);
  CaveChapter.Leave();
 }
 [UnityTest]public IEnumerator RoomThreeStonesWarnFromSafeWaitingLedges(){
  yield return Load(3);
  foreach(var pair in new[]{new Vector4(48,17,54,24.5f),new Vector4(59,26,64,33.5f),new Vector4(60,35,55,42.5f)}){
   room.Respawn();var h=room.hazards.First(x=>x.falling&&Mathf.Abs(x.transform.position.x-pair.z)<.1f&&Mathf.Abs(x.transform.position.y-pair.w)<1);
   room.player.ResetAt(new Vector2(pair.x,pair.y));Tick(4);Assert.Greater(h.Warning,0,"The next stone must warn while the player is still on a safe ledge");
   room.FrameCamera();float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);var shown=room.view.WorldToScreenPoint(h.transform.position);Assert.Less(shown.y,Screen.height-113*scale,"The warning must be below the header and hint panel");Assert.Greater(shown.y,40*scale);
   Assert.IsTrue(h.GetComponentsInChildren<SpriteRenderer>().Any(x=>x.color!=Color.white),"Warning must be visibly different");int deaths=room.Deaths;Tick(110);Assert.IsTrue(h.Spent);Assert.AreEqual(deaths,room.Deaths);
   room.Respawn();Assert.IsTrue(h.GetComponentsInChildren<SpriteRenderer>().All(x=>x.color==Color.white));
  }
 }
 [UnityTest]public IEnumerator CavePresentationInterpolatesWithoutChangingPhysicsOrReplay(){
  yield return Load(2);Tick(1);Vector2 before=room.player.Position;room.Step(new InputFrame{move=1,held=true},.02f);Vector2 after=room.player.Position;
  room.PresentFrame(.5f);Assert.That(Vector2.Distance(room.visual.transform.position,(before+after)*.5f),Is.LessThan(.0001f));Assert.AreEqual(after,room.player.Position);Assert.AreEqual(after,room.player.GetComponent<Rigidbody2D>().position);
  TraceButton();Tick(20,new InputFrame{move=1});TraceButton();TraceButton();Tick(4);Vector2 echoBefore=room.echo.Pose.position;Tick(1);Vector2 echoAfter=room.echo.Pose.position;
  room.PresentFrame(.5f);Assert.That(Vector2.Distance(room.echo.visual.transform.position,(echoBefore+echoAfter)*.5f),Is.LessThan(.0001f));Assert.AreEqual(echoAfter,room.echo.Pose.position);
  room.Step(new InputFrame{retry=true},.02f);room.PresentFrame(0);Assert.That(Vector2.Distance(room.visual.transform.position,room.RespawnPoint),Is.LessThan(.0001f),"Respawn must not blend across the room");
 }
 [UnityTest]public IEnumerator CaptureFeedbackTracksOnlySuccessfulActionsAndPauses(){
  yield return Load(4);Tick(1);room.Step(new InputFrame{freeze=true},.02f);Assert.IsTrue(room.shutter.Snapping);var position=room.player.Position;Tick(5);Assert.AreEqual(position,room.player.Position);
  room.SetPaused(true);float progress=room.shutter.SnapProgress;Tick(25);Assert.AreEqual(progress,room.shutter.SnapProgress);room.SetPaused(false);Tick(18);Assert.IsFalse(room.shutter.Snapping);
  TraceButton();Assert.IsTrue(room.Recording);Tick(20);float duration=room.replay.RecordSeconds;room.SetPaused(true);Tick(25);Assert.AreEqual(duration,room.replay.RecordSeconds);room.SetPaused(false);TraceButton();Assert.NotNull(room.replay.Memory);Assert.IsTrue(room.shutter.HasSnapshot);
 }
 [UnityTest]public IEnumerator MainMenuStartsJourneyWithExistingStory(){
  EditorSceneManager.LoadSceneInPlayMode("Assets/_OneMoreTime/Scenes/MainMenu.unity",new LoadSceneParameters(LoadSceneMode.Single));yield return null;
  var menu=Object.FindAnyObjectByType<MenuScreen>();var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
  typeof(MenuScreen).GetMethod("StartJourney",flags).Invoke(menu,null);var opening=(OpeningCinematic)typeof(MenuScreen).GetField("opening",flags).GetValue(menu);
  Assert.NotNull(opening);Assert.IsFalse(opening.Sequence.Complete);Assert.AreEqual("MainMenu",SceneManager.GetActiveScene().name);
  typeof(MenuScreen).GetMethod("EnterLevel",flags).Invoke(menu,null);yield return null;Assert.AreEqual("Main_Room01",SceneManager.GetActiveScene().name);Assert.IsTrue(MainGameProgress.IsMainJourney);
 }
 [UnityTest]public IEnumerator PauseFreezesRecordingAndWorld(){
  yield return Load(3);TraceButton();Tick(20);float d=room.Recorder.Duration;Vector2 p=room.player.Position;room.SetPaused(true);Tick(30,new InputFrame{move=1});Assert.AreEqual(d,room.Recorder.Duration);Assert.AreEqual(p,room.player.Position);room.SetPaused(false);Tick(10);Assert.Greater(room.Recorder.Duration,d);
 }
}
}
#endif
