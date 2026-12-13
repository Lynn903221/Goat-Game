#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace OneMoreTime.Tests {
public class ConnectedJourneyTests {
 const string Root="Assets/_OneMoreTime/Scenes/";
 [UnityTest]public IEnumerator ChapterFinaleAutomaticallyEntersCaveWithFreshMemory(){
  MainGameProgress.StartOver();
  EditorSceneManager.LoadSceneInPlayMode(Root+"Main_Room08.unity",new LoadSceneParameters(LoadSceneMode.Single));yield return null;
  var first=Object.FindAnyObjectByType<ChapterOneRoom>();first.AutoTick=false;
  Assert.IsTrue(first.chapterFinale);Assert.IsTrue(MainGameProgress.IsMainJourney);
  var binding=KeyBindings.Get(GameAction.RecordReplay);
  typeof(ChapterOneRoom).GetMethod("CompleteTransition",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(first,null);yield return null;
  var second=Object.FindAnyObjectByType<CaveRoom>();Assert.NotNull(second);second.AutoTick=false;second.SetPaused(false);
  Assert.AreEqual("Area03_Room01",SceneManager.GetActiveScene().name);Assert.IsTrue(second.ChapterMode);Assert.IsNull(second.Memory);Assert.IsFalse(second.Recording);
  Assert.AreEqual(binding,KeyBindings.Get(GameAction.RecordReplay));Assert.IsFalse(second.replay.ReplayUpgradeUnlocked);CaveChapter.Leave();
 }
 [Test]public void BuildIncludesTheWholeJourneyInOrder(){
  var paths=SceneFlow.CampaignScenePaths;Assert.AreEqual(18,paths.Length);Assert.AreEqual(GameStructure.ScenePath("Area05_SummitEnding"),paths[16]);Assert.AreEqual(Root+"MainMenu.unity",paths[0]);
  for(int n=0;n<GameStructure.RoomScenes.Length;n++)Assert.AreEqual(GameStructure.ScenePath(GameStructure.RoomScenes[n]),paths[n+1]);
  foreach(var path in paths){Assert.NotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(path),path);Assert.IsTrue(System.Array.Exists(EditorBuildSettings.scenes,s=>s.enabled&&s.path==path),path);}
 }
 [UnityTest]public IEnumerator CaveRewindsMechanismsToRecordingOriginAndHoldsUntilPlayback(){
  CaveChapter.Leave();EditorSceneManager.LoadSceneInPlayMode(Root+"Cave/Cave_Room03.unity",new LoadSceneParameters(LoadSceneMode.Single));yield return null;
  var room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);
  // Include the remote falling hazard in the recording for this restore test.
  room.view.orthographicSize=30;
  for(int i=0;i<14;i++)room.Step(default,.02f,true);room.Step(default,.02f);
  Assert.IsTrue(room.Recording);var origin=room.player.Position;
  var hazard=System.Array.Find(room.hazards,h=>h.falling);var hazardOrigin=hazard.transform.position;
  hazard.Tick(Vector2.one*-999,(Vector2)hazardOrigin+Vector2.down*2,true,.02f);
  for(int i=0;i<30;i++)room.Step(default,.02f);Assert.Less(hazard.transform.position.y,hazardOrigin.y);
  room.Step(default,.02f,true);room.Step(default,.02f);
  Assert.AreEqual(RewindPlaytest.Mode.Rewinding,room.replay.State);
  for(int i=0;i<120;i++)room.Step(default,.02f);
  Assert.AreEqual(RewindPlaytest.Mode.Ready,room.replay.State);Assert.That(Vector2.Distance(room.player.Position,origin),Is.LessThan(.1f));Assert.AreEqual(hazardOrigin,hazard.transform.position);Assert.AreEqual(-1,hazard.Warning);
  for(int i=0;i<30;i++)room.Step(default,.02f);Assert.AreEqual(hazardOrigin,hazard.transform.position);
  room.Step(default,.02f,true);room.Step(default,.02f);Assert.AreEqual(RewindPlaytest.Mode.Playing,room.replay.State);
 }
}
}
#endif
