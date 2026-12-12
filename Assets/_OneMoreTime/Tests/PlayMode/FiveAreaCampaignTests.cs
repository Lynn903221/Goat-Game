#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace OneMoreTime.Tests {
public class FiveAreaCampaignTests {
 CaveRoom room;
 IEnumerator Load(int area,int n){MainGameProgress.BeginDebug();CaveChapter.Leave();EditorSceneManager.LoadSceneInPlayMode(GameStructure.ScenePath("Area0"+area+"_Room0"+n),new LoadSceneParameters(LoadSceneMode.Single));yield return null;room=Object.FindAnyObjectByType<CaveRoom>();Assert.NotNull(room);room.AutoTick=false;room.SetPaused(false);Tick(3);}
 void Tick(int n,bool hold=false,bool backwards=false){for(int i=0;i<n;i++)room.Step(default,.02f,false,backwards&&i==0,hold);}
 void RecordAt(Vector2 p){room.player.ResetAt(p);Tick(2);for(int i=0;i<14;i++)room.Step(default,.02f,true);room.Step(default,.02f);Tick(35);room.Step(default,.02f,true);room.Step(default,.02f);Tick(100);Assert.NotNull(room.replay.Memory);Assert.AreEqual(RewindPlaytest.Mode.Ready,room.replay.State);}
 void Play(bool hold=false){room.Step(default,.02f,true,false,hold);room.Step(default,.02f,false,false,hold);}
 [Test]public void CatalogHasFourPlayableAreasAndAPlannedFifth(){Assert.AreEqual(5,GameStructure.Parts.Length);Assert.AreEqual(12,GameStructure.RoomScenes.Length);Assert.AreEqual(14,SceneFlow.CampaignScenePaths.Length);Assert.AreEqual("Main_Room05",GameStructure.Next("Main_Room04"));Assert.AreEqual("Main_Room08",GameStructure.Next("Main_Room07"));foreach(var s in GameStructure.RoomScenes){string path=GameStructure.ScenePath(s);Assert.NotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(path),path);Assert.IsTrue(EditorBuildSettings.scenes.Any(x=>x.enabled&&x.path==path),path);}Assert.IsFalse(File.Exists("Assets/_OneMoreTime/Scenes/Main_Room04.unity"));Assert.IsFalse(File.Exists("Assets/_OneMoreTime/Scenes/Main_Room07.unity"));}
 [UnityTest]public IEnumerator CaveCameraTracksRenderedGoatWithoutLag(){
  yield return Load(3,1);
  room.player.ResetAt(new Vector2(63,19));room.FrameCamera();Tick(3);
  var cam=room.view.transform;
  float peak=19;
  for(int i=0;i<60;i++){
   room.Step(new InputFrame{jump=i==0,held=true,move=i<16?1:i<32?-1:0},.02f);
   for(int sample=0;sample<=2;sample++){
    room.PresentFrame(sample*.5f);
    var goat=room.visual.transform.position;
    Assert.AreEqual(goat.x,cam.position.x,.001f);
    Assert.AreEqual(goat.y+1.5f,cam.position.y,.001f);
   }
   peak=Mathf.Max(peak,room.player.Position.y);
  }
  Assert.Greater(peak,21.8f);
  room.Respawn();room.PresentFrame(0);
  Assert.AreEqual(room.RespawnPoint.y+1.5f,cam.position.y,.01f);
  yield return Load(3,2);
  float y=room.view.transform.position.y;
  for(int i=0;i<85;i++){
   room.Step(new InputFrame{move=i<21?1:0},.02f);room.PresentFrame(1);
   Assert.Less(Mathf.Abs(room.view.transform.position.y-y),.5f);
   y=room.view.transform.position.y;
  }
  Assert.Greater(y,5f);
 }
 [UnityTest]public IEnumerator CaveScenesLoopDeepStonePulse(){
  for(int n=1;n<=3;n++){
   yield return Load(3,n);
   var effects=room.journey.effects;
   Assert.AreEqual("Deep Stone Pulse",effects.score.name);
   Assert.That(effects.score.length,Is.InRange(236f,237f));
   float deadline=Time.realtimeSinceStartup+5;
   AudioSource music=null;
   do{
    yield return null;
    music=effects.GetComponents<AudioSource>().SingleOrDefault(source=>source.clip==effects.score);
   }while(!music&&Time.realtimeSinceStartup<deadline);
   Assert.NotNull(music);
   Assert.IsTrue(music.loop);
   Assert.AreEqual(AudioDataLoadState.Loaded,effects.score.loadState);
   Assert.AreEqual(GameAudio.MusicVolume,music.volume,.0001f);
   float volume=music.volume;
   room.SetPaused(true);yield return null;
   Assert.AreEqual(volume*.35f,music.volume,.0001f);
   room.SetPaused(false);yield return null;
   Assert.AreEqual(volume,music.volume,.0001f);
  }
 }
 [UnityTest]public IEnumerator EarlyArrivalsCannotUnlockLaterCheckpoints(){
  for(int n=1;n<=3;n++){
   yield return Load(3,n);
   var j=room.journey;
   Assert.IsFalse(j.CanExit);
   Assert.IsFalse(j.AllowCheckpoint(new Vector2(n==1?80:n==2?78:63,24)));
   Assert.NotNull(j.effects.score);
   Assert.IsTrue(j.effects.sounds.All(clip=>clip!=null&&clip.length>0));
   room.player.ResetAt(room.goal.center);Tick(1);Assert.IsFalse(room.Complete);
   room.Respawn();Assert.AreEqual(room.spawn,room.RespawnPoint);
  }
 }
 [UnityTest]public IEnumerator HoldingEchoDoesNotKeepTimedGateOpen(){
  yield return Load(3,3);
  var gate=room.memoryGates.Single();
  RecordAt(new Vector2(17,12));Play(true);Tick(2,true);
  Assert.IsTrue(gate.Active);
  Tick(360,true);Assert.IsFalse(gate.Active);
  Assert.IsTrue(room.replay.PlaybackHeld);Assert.IsFalse(room.journey.SplitSolved);
 }
 [UnityTest]public IEnumerator FragileLedgesStayBrokenUntilRetry(){
  yield return Load(3,2);
  var ledge=room.crumbles.First(f=>f.transform.position.x>64);
  room.player.ResetAt((Vector2)ledge.transform.position+Vector2.up*.25f);
  Tick(29);Assert.IsTrue(ledge.Collapsed);
  room.player.ResetAt(room.spawn);Tick(500);Assert.IsTrue(ledge.Collapsed);
  room.Respawn();Assert.IsFalse(ledge.Collapsed);Assert.IsTrue(ledge.solid.enabled);
 }
 [UnityTest]public IEnumerator ForestAndWaterfallUseTheFiveAreaSequence(){
  for(int slot=0;slot<6;slot++){
   MainGameProgress.StartOver();EditorSceneManager.LoadSceneInPlayMode(GameStructure.ScenePath(GameStructure.RoomScenes[slot]),new LoadSceneParameters(LoadSceneMode.Single));yield return null;
   var main=Object.FindAnyObjectByType<MainRoom>();Assert.NotNull(main);main.AutoTick=false;Assert.AreEqual(GameStructure.Label(slot),GameStructure.CurrentLabel);
   var chapter=Object.FindAnyObjectByType<ChapterOneRoom>();var tutorial=Object.FindAnyObjectByType<Room4AbilityTutorial>();
   if(chapter!=null){chapter.AutoTick=false;chapter.replay.AutoTick=false;Assert.IsFalse(chapter.FilterAvailable);if(slot==5)Assert.IsTrue(chapter.chapterFinale);else Assert.AreEqual(GameStructure.RoomScenes[slot+1],GameStructure.Next(chapter.nextRoomScene));}
   else if(tutorial!=null){tutorial.AutoTick=false;tutorial.replay.AutoTick=false;Assert.AreEqual(GameStructure.RoomScenes[slot+1],GameStructure.Next(tutorial.nextRoomScene));}
   else Assert.AreEqual(GameStructure.RoomScenes[slot+1],GameStructure.Next(main.nextRoomScene));
  }
 }
 [UnityTest]public IEnumerator SixRoomsHaveIndependentMemoryAndCorrectEquipment(){
  for(int area=3;area<=4;area++)for(int n=1;n<=3;n++){
   yield return Load(area,n);Assert.AreEqual(area,room.areaNumber);Assert.AreEqual(n,room.areaRoom);Assert.AreEqual(area!=3||n!=1,room.replay.ReplayUpgradeUnlocked);Assert.IsNull(room.Memory);Assert.IsFalse(room.Recording);Assert.Greater(room.checkpoints.Length,0);Assert.AreEqual(area!=3||n!=1,(CameraEquipment.For(room)&CameraModules.AdvancedReplay)!=0);
   if(area==4){Assert.NotNull(room.exploration);Assert.IsTrue(room.exploration.Unlocked);}else Assert.AreEqual(n==3,room.exploration!=null);
   foreach(var t in room.GetComponentsInChildren<Transform>(true))Assert.IsFalse(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0,t.name);
   Capture(area,n);
  }
 }
 void Capture(int area,int n){var rt=new RenderTexture(960,540,24);var old=room.view.targetTexture;var active=RenderTexture.active;room.PresentFrame(1);room.view.targetTexture=rt;room.view.Render();RenderTexture.active=rt;var image=new Texture2D(960,540,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,960,540),0,0);image.Apply();Directory.CreateDirectory("Artifacts/QA/CaveCamera");File.WriteAllBytes("Artifacts/QA/CaveCamera/area"+area+"-"+n+".png",image.EncodeToPNG());room.view.targetTexture=old;RenderTexture.active=active;Object.Destroy(image);Object.Destroy(rt);}
 [UnityTest]public IEnumerator UpgradeRequiresPickupAndSurvivesRetry(){
  yield return Load(3,1);room.journey.TakeUpgrade();Assert.IsFalse(room.replay.ReplayUpgradeUnlocked);
  room.player.ResetAt(room.journey.upgrade.transform.position);room.journey.TakeUpgrade();room.Respawn();Assert.IsTrue(room.replay.ReplayUpgradeUnlocked);
  RecordAt(new Vector2(64,19));Play();Tick(1,true);float t=room.replay.PlaybackSeconds;Tick(20,true);Assert.AreEqual(t,room.replay.PlaybackSeconds);Tick(1,false,true);Assert.IsTrue(room.replay.PlaybackBackwards);
 }
 [UnityTest]public IEnumerator PlateRewindsBeforeEchoRestoresStairs(){
  yield return Load(3,2);room.player.ResetAt(new Vector2(76,22));Tick(3);for(int i=0;i<14;i++)room.Step(default,.02f,true);
  for(int i=0;i<20;i++)room.Step(new InputFrame{move=1},.02f);
  Tick(100);Assert.IsTrue(room.journey.steps.All(g=>g.activeSelf));Play();Tick(100);Assert.IsTrue(room.journey.steps.All(g=>!g.activeSelf));Play();Tick(60);Assert.IsTrue(room.journey.steps.All(g=>g.activeSelf));
 }
 [UnityTest]public IEnumerator ShutterAndReplayCoexistAndSurviveRetry(){
  yield return Load(3,1);room.Step(new InputFrame{freeze=true},.02f);Tick(20);Assert.IsTrue(room.shutter.HasSnapshot);var frozen=room.shutter.Position;
  RecordAt(new Vector2(3,0));Assert.IsTrue(room.shutter.HasSnapshot);Assert.AreEqual(frozen,room.shutter.Position);var memory=room.replay.Memory;
  room.Step(new InputFrame{freeze=true},.02f);Tick(20);Assert.AreSame(memory,room.replay.Memory);Assert.IsTrue(room.shutter.HasSnapshot);room.Respawn();Assert.AreSame(memory,room.replay.Memory);Assert.IsTrue(room.shutter.HasSnapshot);Assert.IsFalse(room.Recording);
 }
 [UnityTest]public IEnumerator CampaignTransitionsAcrossAllSixNewRooms(){
  MainGameProgress.StartOver();GameStructure.StartArea(3);yield return null;
  for(int slot=6;slot<12;slot++){
   room=Object.FindAnyObjectByType<CaveRoom>();Assert.NotNull(room);room.AutoTick=false;room.SetPaused(false);Assert.AreEqual(GameStructure.RoomScenes[slot],SceneManager.GetActiveScene().name);Assert.IsTrue(room.ChapterMode);Assert.IsNull(room.Memory);
   if(room.exploration!=null&&!room.exploration.Unlocked){room.player.ResetAt(room.exploration.pickup);Assert.IsTrue(room.exploration.Interact());}
   if(room.timedGate!=null)Assert.Fail("Old single-memory gate unexpectedly retained");
   if(slot>=6&&slot<=8){Assert.IsFalse(room.journey.CanExit);GameStructure.Advance(SceneManager.GetActiveScene().name);yield return null;continue;}

   room.player.ResetAt(room.goal.center);room.Step(default,.02f);Assert.IsTrue(room.Complete);Tick(45);yield return null;
  }
  Assert.AreEqual("Area04_Room03",SceneManager.GetActiveScene().name);GameStructure.StartArea(5);Assert.AreEqual("Area04_Room03",SceneManager.GetActiveScene().name);
 }
 [UnityTest]public IEnumerator WaterfallFinaleEntersThirdArea(){
  MainGameProgress.StartOver();EditorSceneManager.LoadSceneInPlayMode(GameStructure.ScenePath("Main_Room08"),new LoadSceneParameters(LoadSceneMode.Single));yield return null;var chapter=Object.FindAnyObjectByType<ChapterOneRoom>();chapter.AutoTick=false;typeof(ChapterOneRoom).GetMethod("CompleteTransition",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(chapter,null);yield return null;room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;Assert.AreEqual("Area03_Room01",SceneManager.GetActiveScene().name);Assert.IsFalse(room.replay.ReplayUpgradeUnlocked);
 }
 [UnityTest]public IEnumerator FlashSurvivesRetryAndDoesNotEraseEitherMemory(){
  yield return Load(3,3);var e=room.exploration;Assert.IsFalse(e.Flash());room.player.ResetAt(e.pickup);Assert.IsTrue(e.Interact());room.Step(new InputFrame{freeze=true},.02f);Tick(20);RecordAt(new Vector2(88,31));var memory=room.replay.Memory;Assert.IsTrue(e.Flash());Assert.AreSame(memory,room.replay.Memory);Assert.IsTrue(room.shutter.HasSnapshot);room.Respawn();Assert.IsTrue(e.Unlocked);Assert.IsTrue(CaveChapter.FlashUnlocked);Assert.IsTrue(room.shutter.HasSnapshot);Assert.AreSame(memory,room.replay.Memory);
 }
 [UnityTest]public IEnumerator FirstManorRouteFromSpawnReachesFlashAndExit(){
  yield return Load(4,1);
  foreach(var p in new[]{new Vector2(14,51),new Vector2(20,53),new Vector2(23,55.5f),new Vector2(26.5f,58),new Vector2(30,60)})Hop(p);Assert.IsTrue(room.exploration.Unlocked);
  foreach(var p in new[]{new Vector2(34,59),new Vector2(38,60),new Vector2(42,60),new Vector2(46,60),new Vector2(50,59),new Vector2(54,57),new Vector2(58,54),new Vector2(64,51),new Vector2(70,53),new Vector2(74,55),new Vector2(78,57),new Vector2(82,59),new Vector2(86,60),new Vector2(90,58),new Vector2(94,56),new Vector2(98,54),new Vector2(106,51)}){room.exploration.Flash();Hop(p);}for(int i=0;i<120&&!room.Complete;i++)room.Step(new InputFrame{move=1},.02f);Assert.IsTrue(room.Complete);Assert.AreEqual(0,room.Deaths);
 }
 [UnityTest]public IEnumerator SecondManorRouteFromSpawnCrossesChandeliers(){
  yield return Load(4,2);var route=new[]{new Vector2(9,2),new Vector2(13,4),new Vector2(17,6),new Vector2(21,8),new Vector2(25,10),new Vector2(29,10),new Vector2(33,10),new Vector2(37,12),new Vector2(42,12),new Vector2(46.5f,13),new Vector2(51,12),new Vector2(55.5f,10),new Vector2(60,6),new Vector2(65,0),new Vector2(71,2),new Vector2(75,4),new Vector2(79,6),new Vector2(83,6),new Vector2(87.5f,6),new Vector2(92,5),new Vector2(97,2),new Vector2(102,0),new Vector2(108,2),new Vector2(112,4),new Vector2(116,6),new Vector2(120,7),new Vector2(124,6),new Vector2(128,4),new Vector2(132,6),new Vector2(136,7),new Vector2(140,6),new Vector2(144,5),new Vector2(148,7),new Vector2(152,8),new Vector2(157,6)};
  foreach(var p in route){room.exploration.Flash();Hop(p);}Assert.IsTrue(room.Complete);Assert.AreEqual(0,room.Deaths);
 }
 void Hop(Vector2 target){for(int t=0;t<230;t++){
  var p=room.player.Position;float dx=target.x-p.x,dy=target.y-p.y;if(room.Complete||room.player.Grounded&&Mathf.Abs(dx)<1.25f&&Mathf.Abs(dy)<.18f)return;
  float disc=room.player.tuning.jumpSpeed*room.player.tuning.jumpSpeed-2*room.player.tuning.gravity*Mathf.Max(0,dy);float reach=disc>0?(room.player.tuning.jumpSpeed+Mathf.Sqrt(disc))/room.player.tuning.gravity*room.player.tuning.speed:0;
  bool jump=room.player.Grounded&&(dy>.2f||Mathf.Abs(dx)>2)&&Mathf.Abs(dx)<=reach+.5f;room.Step(new InputFrame{move=Mathf.Abs(dx)>.1f?Mathf.Sign(dx):0,jump=jump,held=true},.02f);Assert.AreEqual(0,room.Deaths,"Death toward "+target+" at "+room.player.Position);
 }Assert.Fail("Could not reach "+target+" from "+room.player.Position);}
}
}
#endif
