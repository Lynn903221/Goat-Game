#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEditor.SceneManagement;
namespace OneMoreTime.Tests {
public class FiveThreeFixTests {
 RewindPlaytest replay;ChapterOneRoom flow;
 IEnumerator Load(string name="Campaign/Area05_Room03"){
  EditorSceneManager.LoadSceneInPlayMode("Assets/_OneMoreTime/Scenes/"+name+".unity",new LoadSceneParameters(LoadSceneMode.Single));yield return null;
  replay=Object.FindAnyObjectByType<RewindPlaytest>();replay.AutoTick=false;flow=Object.FindAnyObjectByType<ChapterOneRoom>();if(flow!=null)flow.AutoTick=false;
 }
 [UnityTest]public IEnumerator FilterPushesOutInsteadOfRejecting(){
  yield return Load();Assert.IsTrue(flow.TrySwitchEra());var wall=flow.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Tall present ice wall").GetComponent<BoxCollider2D>();
  replay.player.ResetAt(new Vector2(21.1f,5));Physics2D.SyncTransforms();Assert.IsTrue(flow.TrySwitchEra());Assert.IsFalse(flow.Past);
  Assert.Greater(Vector2.Distance(replay.player.Position,new Vector2(21.1f,5)),.2f);
  Assert.IsFalse(Physics2D.Distance(replay.player.GetComponent<BoxCollider2D>(),wall).isOverlapped);
 }
 [UnityTest]public IEnumerator VerticalMushroomPreservesHorizontalMomentum(){
  yield return Load();var mushroom=flow.landscape.climb.mushrooms[0];var top=mushroom.contact.bounds.max.y;
  foreach(float speed in new[]{5f,-6f}){mushroom.ResetState();var state=replay.player.CaptureRewind();state.position=new Vector2(mushroom.contact.bounds.center.x,top-.03f);state.velocity=new Vector2(speed,-1);state.grounded=false;replay.player.RestoreRewind(state);
   Assert.IsTrue(mushroom.Tick(replay.player,new Vector2(state.position.x,top+.1f),.02f));Assert.That(replay.player.Velocity.x,Is.EqualTo(speed).Within(.001f));Assert.Greater(replay.player.Velocity.y,0);
  }
 }
 [UnityTest]public IEnumerator IceBlocksShuttleAndRemovalLetsItContinue(){
  yield return Load();var platform=replay.platforms.First(p=>p.name=="Four second diagonal shuttle");platform.plate.RestoreRewind(1);platform.ResetState();Physics2D.SyncTransforms();
  for(int i=0;i<200;i++){platform.Tick(.02f);Physics2D.SyncTransforms();}
  Assert.GreaterOrEqual(platform.solid.bounds.min.x,platform.movementBlocker.bounds.max.x-.02f);
  Assert.That(platform.transform.position.x,Is.EqualTo(64.9f).Within(.15f));
  platform.movementBlocker.gameObject.SetActive(false);float left=platform.transform.position.x;
  for(int i=0;i<200;i++){platform.Tick(.02f);left=Mathf.Min(left,platform.transform.position.x);}
  Assert.That(left,Is.EqualTo(62.8f).Within(.12f));
 }
 RoomPlatform Platform(float x){
  var g=new GameObject("Scope platform "+x);g.transform.SetParent(replay.transform);g.transform.position=new Vector2(x,8);var box=g.AddComponent<BoxCollider2D>();box.size=new Vector2(2,.2f);g.AddComponent<OneWayPlatform>();
  var art=g.AddComponent<SpriteRenderer>();art.sprite=replay.visual.renderer2D.sprite;var p=g.AddComponent<RoomPlatform>();p.solid=box;p.artwork=new[]{art};p.travel=new Vector2(1000,0);p.speed=1;return p;
 }
 [UnityTest]public IEnumerator ObjectsNeverSeenKeepMovingDuringRewindAndWait(){
  yield return Load("Debug_Rewind");var near=Platform(5);var far=Platform(60);replay.platforms=new[]{near,far};replay.SetRetryAnchor();replay.view.transform.position=new Vector3(10,5,-10);replay.view.orthographicSize=5;replay.view.aspect=2;
  for(int i=0;i<13;i++)replay.Step(default,true);replay.Step(default,false);float start=near.transform.position.x;
  for(int i=0;i<80;i++)replay.Step(default,false);Assert.IsTrue(replay.IsRecorded(near));Assert.IsFalse(replay.IsRecorded(far));
  float farAtFinish=far.transform.position.x;replay.FinishRecording();for(int i=0;i<110&&replay.State==RewindPlaytest.Mode.Rewinding;i++)replay.Step(default,false);
  Assert.IsTrue(replay.AwaitingReplay);Assert.Greater(far.transform.position.x,farAtFinish+.1f);Assert.That(near.transform.position.x,Is.EqualTo(start).Within(.06f));
  float frozen=near.transform.position.x,live=far.transform.position.x;for(int i=0;i<50;i++)replay.Step(default,false);
  Assert.That(near.transform.position.x,Is.EqualTo(frozen).Within(.001f));Assert.That(far.transform.position.x-live,Is.EqualTo(1).Within(.01f));
 }
 [UnityTest]public IEnumerator EnteringCameraDuringRecordingIncludesObject(){
  yield return Load("Debug_Rewind");var far=Platform(60);replay.platforms=new[]{far};replay.SetRetryAnchor();replay.view.transform.position=new Vector3(10,5,-10);replay.view.orthographicSize=5;replay.view.aspect=2;
  for(int i=0;i<13;i++)replay.Step(default,true);replay.Step(default,false);Assert.IsFalse(replay.IsRecorded(far));
  replay.view.transform.position=new Vector3(65,5,-10);replay.Step(default,false);Assert.IsTrue(replay.IsRecorded(far));
  replay.view.transform.position=new Vector3(10,5,-10);replay.Step(default,false);Assert.IsTrue(replay.IsRecorded(far));
 }
 [UnityTest]public IEnumerator PooledObjectsOutsideViewRemainLiveIndependently(){
  yield return Load("Debug_Rewind");var sourceObject=new GameObject("Scoped floating source");sourceObject.transform.SetParent(replay.transform);
  var source=sourceObject.AddComponent<CrateSpawner>();source.maximumActiveCrates=2;source.spawnInterval=1000;var spawn=new GameObject("Offscreen spawn").transform;spawn.SetParent(source.transform);spawn.position=new Vector2(60,3.35f);source.spawnPoint=spawn;
  var water=sourceObject.AddComponent<WaterCurrent2D>();water.left=0;water.right=100;water.surfaceY=3;water.velocity=1;source.water=water;
  var pool=new FloatingObject2D[2];for(int i=0;i<2;i++){var g=new GameObject("Floating scope object "+i);g.transform.SetParent(source.transform);g.transform.position=new Vector2(i==0?5:60,3.35f);var sr=g.AddComponent<SpriteRenderer>();sr.sprite=replay.visual.renderer2D.sprite;pool[i]=g.AddComponent<FloatingObject2D>();pool[i].water=water;pool[i].velocity=Vector2.right;}
  source.pool=pool;replay.participants=replay.participants.Concat(new RewindParticipant[]{source}).ToArray();replay.SetRetryAnchor();replay.view.transform.position=new Vector3(10,5,-10);replay.view.orthographicSize=5;replay.view.aspect=2;
  for(int i=0;i<13;i++)replay.Step(default,true);replay.Step(default,false);for(int i=0;i<60;i++)replay.Step(default,false);
  Assert.IsTrue(replay.IsRecorded(pool[0]));Assert.IsFalse(replay.IsRecorded(pool[1]));Assert.IsFalse(replay.IsRecorded(source));float far=pool[1].transform.position.x;
  replay.FinishRecording();for(int i=0;i<110&&replay.State==RewindPlaytest.Mode.Rewinding;i++)replay.Step(default,false);Assert.Greater(pool[1].transform.position.x,far+.1f);
  float held=pool[0].transform.position.x,live=pool[1].transform.position.x;for(int i=0;i<50;i++)replay.Step(default,false);
  Assert.That(pool[0].transform.position.x,Is.EqualTo(held).Within(.001f));Assert.That(pool[1].transform.position.x-live,Is.EqualTo(1).Within(.01f));
 }
 [UnityTest]public IEnumerator VisibleDamOutletRestoresEvenWithPlateOffscreen(){
  yield return Load("Campaign/Area05_Room02");var dam=flow.landscape.dam;Assert.IsTrue(flow.TrySwitchEra());
  replay.view.transform.position=new Vector3(dam.pastFlows[3].GetComponentInChildren<Renderer>(true).bounds.center.x,6,-10);replay.view.orthographicSize=5;replay.view.aspect=2;
  replay.player.ResetAt(new Vector2(68,6));for(int k=0;k<13;k++)replay.Step(new InputFrame{held=true},true);replay.Step(default,false);
  Assert.IsFalse(replay.IsRecorded(dam.plate));Assert.IsTrue(replay.IsRecorded(dam.pastFlows[3].transform), $"state={replay.State} past={flow.Past} active={dam.pastFlows[3].activeInHierarchy} camera={replay.view.transform.position} bounds={dam.pastFlows[3].GetComponentInChildren<Renderer>(true).bounds} player={replay.player.Position}");
  Assert.IsTrue(dam.SelectedB);replay.player.ResetAt(dam.plate.transform.position);for(int k=0;k<4;k++)replay.Step(default,false);Assert.IsFalse(dam.SelectedB);
  replay.FinishRecording();for(int k=0;k<110&&replay.State==RewindPlaytest.Mode.Rewinding;k++)replay.Step(default,false);Assert.IsTrue(dam.SelectedB);
 }
 [UnityTest]public IEnumerator HorizontalWindRampsForHalfASecondAndRestartsOnEraChange(){
  yield return Load("Debug_Rewind");var p=replay.player;p.ResetAt(new Vector2(1000,1000));p.AirDriftX=4;
  for(int k=0;k<10;k++)p.Step(default,.02f);Assert.That(p.WindStrength,Is.EqualTo(.4f).Within(.001f));
  for(int k=0;k<15;k++)p.Step(default,.02f);Assert.That(p.WindStrength,Is.EqualTo(1).Within(.001f));
  p.CurrentEraPast=!p.CurrentEraPast;p.Step(default,.02f);Assert.That(p.WindStrength,Is.EqualTo(.04f).Within(.001f));
  p.AirDriftX=0;p.Step(default,.02f);Assert.That(p.WindStrength,Is.Zero);
 }
 [UnityTest]public IEnumerator UpdatedDownwindsProduceRequestedHeights(){
  yield return Load();var climb=flow.landscape.climb;float[] multipliers={climb.downOneGravity,climb.downHalfGravity},targets={1.6f,.8f};
  for(int i=0;i<2;i++){var state=replay.player.CaptureRewind();state.position=new Vector2(1000,1000);state.velocity=Vector2.zero;state.grounded=true;state.ground=null;replay.player.RestoreRewind(state);replay.player.GravityMultiplier=multipliers[i];for(int warm=0;warm<50;warm++)replay.player.Step(default,.02f);state.windAge=1;state.previousWind=new Vector3(replay.player.AirDriftX,multipliers[i]-1,replay.player.GroundWindSpeed);state.windEra=replay.player.CurrentEraPast;replay.player.RestoreRewind(state);float top=1000;
   for(int step=0;step<100;step++){replay.player.Step(new InputFrame{jump=step==0,held=true},.02f);top=Mathf.Max(top,replay.player.Position.y);if(replay.player.Velocity.y<0)break;}
   Assert.That(top-1000,Is.EqualTo(targets[i]).Within(.015f));
  }
 }
}
}
#endif
