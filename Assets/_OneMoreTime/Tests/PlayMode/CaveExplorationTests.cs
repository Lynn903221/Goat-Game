using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace OneMoreTime.Tests {
public class CaveExplorationTests {
 CaveRoom room;CaveExploration e;
 IEnumerator Load(int n){CaveChapter.Leave();EditorSceneManager.LoadSceneInPlayMode("Assets/_OneMoreTime/Scenes/Cave/Cave_Room0"+n+".unity",new LoadSceneParameters(LoadSceneMode.Single));yield return null;room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);e=room.exploration;Tick(2);}
 void Tick(int count){for(int i=0;i<count;i++)room.Step(default,.02f);}
 [UnityTest]public IEnumerator ManorWallCollidersMatchVisibleArchitecture(){
  yield return Load(6);var walls=Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None).Where(c=>c.name=="Old cabinet"||c.name=="Manor foundation"||c.name=="Low manor ceiling").ToArray();Assert.GreaterOrEqual(walls.Length,4);foreach(var c in walls){var sr=c.GetComponent<SpriteRenderer>();Assert.That(Vector2.Distance(c.bounds.size,sr.bounds.size),Is.LessThan(.01f),c.name+" collider must not apply size twice");}
 }
 [UnityTest]public IEnumerator RecordingDeathUsesSharedRewindAndPause(){
  yield return Load(6);for(int i=0;i<14;i++)room.Step(default,.02f,true);room.Step(default,.02f);Tick(20);room.player.ResetAt(new Vector2(0,-30));Tick(1);
  Assert.AreEqual(RewindPlaytest.Mode.Rewinding,room.replay.State);Assert.IsFalse(room.DeathReview);Assert.IsNotNull(room.Memory);
  room.SetPaused(true);float time=room.replay.RewindSeconds;Tick(20);Assert.AreEqual(time,room.replay.RewindSeconds);room.SetPaused(false);Tick(80);Assert.AreEqual(RewindPlaytest.Mode.Ready,room.replay.State);
 }
 [UnityTest]public IEnumerator NewRoomsAreIndependentAndExposeConfiguredMechanisms(){
  yield return Load(6);Assert.IsNotNull(e);Assert.IsFalse(e.Unlocked);Assert.Greater(room.mushrooms.Length,3);Assert.Greater(e.fog.Length,0);Assert.GreaterOrEqual(room.checkpoints.Length,3);Assert.IsFalse(room.Complete);
  yield return Load(7);Assert.IsTrue(e.Unlocked);Assert.GreaterOrEqual(e.chandeliers.Length,8);Assert.GreaterOrEqual(e.fog.Length,3);Assert.GreaterOrEqual(room.checkpoints.Length,5);Assert.IsNull(room.Memory);Assert.IsFalse(room.Recording);
 }
 [UnityTest]public IEnumerator FlashRequiresPickupAndDoesNotOverwriteMemory(){
  yield return Load(6);Assert.IsFalse(e.Flash());room.player.ResetAt(e.pickup);Assert.IsTrue(e.Interact());Assert.IsTrue(CaveChapter.FlashUnlocked);room.Step(new InputFrame{freeze=true},.02f);var memory=room.Memory;
  room.player.ResetAt(e.fog[0].area.center);Assert.IsTrue(e.Flash());Assert.AreSame(memory,room.Memory);Assert.IsTrue(e.fog[0].Cleared);Assert.IsFalse(e.Flash());room.SetPaused(true);float remaining=e.fog[0].Remaining;Tick(100);Assert.AreEqual(remaining,e.fog[0].Remaining);room.SetPaused(false);Tick(330);Assert.IsFalse(e.fog[0].Cleared);Assert.AreSame(memory,room.Memory);
  room.Step(new InputFrame{retry=true},.02f);Assert.IsTrue(e.Unlocked);Assert.AreSame(memory,room.Memory);
 }
 [UnityTest]public IEnumerator ChandelierShakesOnLandingThenDropsAndRetryRestores(){
  yield return Load(7);var c=e.chandeliers[0];var original=c.transform.position;room.player.ResetAt(new Vector2(original.x,c.solid.bounds.max.y));Tick(2);Assert.IsTrue(c.Triggered);Assert.IsFalse(c.Falling);Assert.IsTrue(c.solid.enabled);
  Tick(20);Assert.IsFalse(c.Falling);room.SetPaused(true);float remaining=c.Remaining;Tick(100);Assert.AreEqual(remaining,c.Remaining);room.SetPaused(false);room.player.ResetAt(room.spawn);Tick(100);Assert.IsTrue(c.Falling);Assert.IsFalse(c.solid.enabled);Assert.Less(c.transform.position.y,original.y);
  room.Step(new InputFrame{retry=true},.02f);Assert.IsFalse(c.Triggered);Assert.IsTrue(c.solid.enabled);Assert.AreEqual(original,c.transform.position);Assert.IsTrue(c.lamp.gameObject.activeSelf);
 }
 [UnityTest]public IEnumerator BrokenFurnitureIsHazardNotSupport(){
  yield return Load(7);var shards=Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name=="Broken crystal debris").ToArray();Assert.Greater(shards.Length,30);foreach(var t in shards)Assert.IsNull(t.GetComponent<Collider2D>());
  var hazard=room.hazards.First(h=>h.volume.bounds.center.x>110&&h.volume.bounds.center.x<150);int deaths=room.Deaths;room.player.ResetAt(hazard.volume.bounds.center);Tick(1);Assert.AreEqual(deaths+1,room.Deaths);Assert.That(Vector2.Distance(room.player.Position,room.RespawnPoint),Is.LessThan(.1f));
 }
 void Hop(Vector2 target){
  float maxY=-999;string grounds="";
  for(int t=0;t<230;t++){
   maxY=Mathf.Max(maxY,room.player.Position.y);if(room.player.Grounded&&room.player.GroundCollider!=null&&!grounds.Contains(room.player.GroundCollider.name))grounds+=room.player.GroundCollider.name+";";
   var p=room.player.Position;float dx=target.x-p.x,dy=target.y-p.y;
   if(room.player.Grounded&&Mathf.Abs(dx)<1.25f&&Mathf.Abs(dy)<.18f)return;
   float disc=room.player.tuning.jumpSpeed*room.player.tuning.jumpSpeed-2*room.player.tuning.gravity*Mathf.Max(0,dy);
   float reach=disc>0?(room.player.tuning.jumpSpeed+Mathf.Sqrt(disc))/room.player.tuning.gravity*room.player.tuning.speed:0;
   bool jump=room.player.Grounded&&(dy>.2f||Mathf.Abs(dx)>2)&&Mathf.Abs(dx)<=reach+.5f;
   room.Step(new InputFrame{move=Mathf.Abs(dx)>.10f?Mathf.Sign(dx):0,jump=jump,held=true},.02f);
   Assert.AreEqual(0,room.Deaths,"Death toward "+target+" at "+room.player.Position);
  }
  Assert.Fail("Could not land at "+target+"; actual "+room.player.Position+" vel "+room.player.Velocity+" maxY "+maxY+" ground "+grounds);
 }
 [UnityTest]public IEnumerator RoomSixRouteFromSpawnReachesFlashAndExit(){
  yield return Load(6);
  for(int i=0;i<140;i++)room.Step(new InputFrame{move=room.player.Position.x<7.7f?1:0,held=true},.02f);
  for(int i=0;i<650&&!(room.player.Grounded&&room.player.Position.y>25.8f);i++)room.Step(new InputFrame{held=true},.02f);
  Assert.AreEqual(0,room.Deaths);Assert.Greater(room.player.Position.y,25.8f);
  for(int i=0;i<10;i++)Hop(new Vector2(i%2==0?8.5f:11.5f,28.5f+i*2.5f));
  foreach(var p in new[]{new Vector2(14,51),new Vector2(20,53),new Vector2(23,55.5f),new Vector2(26.5f,58),new Vector2(30,60)})Hop(p);
  Assert.IsTrue(e.Interact());foreach(var p in new[]{new Vector2(34,59),new Vector2(38,60),new Vector2(42,60),new Vector2(46,60),new Vector2(50,59),new Vector2(54,57),new Vector2(58,54),new Vector2(64,51),new Vector2(70,53),new Vector2(74,55),new Vector2(78,57),new Vector2(82,59),new Vector2(86,60),new Vector2(90,58),new Vector2(94,56),new Vector2(98,54),new Vector2(106,51)}){e.Flash();Hop(p);}
  for(int i=0;i<120&&!room.Complete;i++)room.Step(new InputFrame{move=1},.02f);Assert.IsTrue(room.Complete);Assert.AreEqual(0,room.Deaths);
 }
 [UnityTest]public IEnumerator RoomSevenRouteFromSpawnCrossesAllThreeSections(){
  yield return Load(7);
  var route=new[]{new Vector2(9,2),new Vector2(13,4),new Vector2(17,6),new Vector2(21,8),new Vector2(25,10),new Vector2(29,10),new Vector2(33,10),new Vector2(37,12),new Vector2(42,12),new Vector2(46.5f,13),new Vector2(51,12),new Vector2(55.5f,10),new Vector2(60,6),new Vector2(65,0),new Vector2(71,2),new Vector2(75,4),new Vector2(79,6),new Vector2(83,6),new Vector2(87.5f,6),new Vector2(92,5),new Vector2(97,2),new Vector2(102,0),new Vector2(108,2),new Vector2(112,4),new Vector2(116,6),new Vector2(120,7),new Vector2(124,6),new Vector2(128,4),new Vector2(132,6),new Vector2(136,7),new Vector2(140,6),new Vector2(144,5),new Vector2(148,7),new Vector2(152,8),new Vector2(157,6),new Vector2(162,8),new Vector2(166,10),new Vector2(170.5f,9),new Vector2(175,7),new Vector2(180,4),new Vector2(184,1),new Vector2(192,0),new Vector2(199,0)};
  foreach(var p in route){e.Flash();Hop(p);}for(int i=0;i<170&&!room.Complete;i++)room.Step(new InputFrame{move=1},.02f);Assert.IsTrue(room.Complete);Assert.AreEqual(0,room.Deaths);
 }
}
}
