#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEditor.SceneManagement;
namespace OneMoreTime.Tests {
public class SpillwayTests {
 ChapterOneRoom flow;
 TundraClimb climb;
 PlayerMotor2D goat;
 RoomPlatform deck;
 IEnumerator Load(){
  EditorSceneManager.LoadSceneInPlayMode("Assets/_OneMoreTime/Scenes/Campaign/Area05_Room03.unity",new LoadSceneParameters(LoadSceneMode.Single));yield return null;
  flow=Object.FindAnyObjectByType<ChapterOneRoom>();flow.AutoTick=false;
  climb=flow.landscape.climb;goat=flow.room.player;
  deck=flow.replay.platforms.First(p=>p.name=="Four second diagonal shuttle");
 }
 void Step(float move=0,bool jump=false,bool drop=false){
  climb.PrepareMotor();
  flow.replay.Step(new InputFrame{jump=jump,held=true,move=move,drop=drop},false);
 }
 void Place(float x,float y){
  goat.ResetAt(new Vector2(x,y+.01f));Physics2D.SyncTransforms();Step();Step();
 }
 string Where()=>goat.Position+" on "+goat.GroundCollider+" shuttle "+deck.transform.position;
 [UnityTest]public IEnumerator CannotSkipValveOrSaveFromBelow(){
  yield return Load();
  Assert.IsTrue(climb.waterfallIce.activeInHierarchy);
  Assert.IsTrue(flow.TrySwitchEra());
  goat.ResetAt(new Vector2(62.5f,46.02f));
  Assert.IsTrue(flow.TrySwitchEra());
  Assert.Less(goat.Position.y,47,Where());
  Assert.IsFalse(climb.WaterfallOff);
  Assert.IsTrue(goat.Position.x<61||goat.Position.x>64,Where());
  goat.ResetAt(new Vector2(61.8f,47.95f));Assert.IsFalse(flow.room.CheckForCheckpoint());
  goat.ResetAt(new Vector2(61.8f,48.2f));Assert.IsTrue(flow.room.CheckForCheckpoint());
 }
 [UnityTest]public IEnumerator ValveRewindsAndResets(){
  yield return Load();
  var initial=climb.Capture();
  Assert.IsTrue(flow.TrySwitchEra());Place(61.85f,45.8f);
  Assert.IsTrue(climb.WaterfallOff,Where());
  climb.Restore(initial);Assert.IsFalse(climb.WaterfallOff);
  Step();Assert.IsTrue(climb.WaterfallOff);
  flow.replay.Retry();Assert.IsFalse(climb.WaterfallOff);Assert.IsTrue(climb.waterfall.activeSelf||climb.waterfallIce.activeSelf);
 }
 [UnityTest]public IEnumerator RideThroughPastAndOpenFromPresent(){
  yield return Load();
  Place(75.4f,41.2f);
  Assert.IsTrue(flow.room.shutter.Press());flow.room.shutter.CancelSnap();
  deck.plate.Evaluate(goat,flow.replay.echo,flow.room.shutter.echo);
  for(int i=0;i<90;i++)Step();
  Assert.IsTrue(flow.TrySwitchEra());
  for(int i=0;i<89;i++)Step();
  for(int i=0;i<10;i++)Step(-1);
  for(int i=0;i<52&&goat.GroundCollider!=deck.solid;i++)Step(goat.Position.x>71.2f?-1:0,i==0);
  Assert.AreEqual(deck.solid,goat.GroundCollider,Where());
  for(int i=0;i<110&&deck.transform.position.x>63.5f;i++)Step();
  Assert.IsTrue(climb.waterfall.activeSelf);
  for(int i=0;i<45&&!climb.WaterfallOff;i++)Step(goat.Position.x>62.1f?-1:0,i==0);
  Assert.IsTrue(climb.WaterfallOff,Where());
  Assert.IsFalse(climb.waterfall.activeSelf);
  for(int i=0;i<40;i++){Step(0,i==0);Assert.Less(goat.Position.y,46.4f,Where());}
  Assert.IsTrue(flow.TrySwitchEra());
  Assert.IsFalse(climb.waterfallIce.activeSelf);
  for(int i=0;i<8;i++)Step();
  Assert.AreEqual(climb.spillwayLanding,goat.GroundCollider,Where());
  Assert.IsFalse(flow.Past);
  for(int i=0;i<45;i++){Step(0,i==0);if(flow.room.CheckForCheckpoint())yield break;}
  Assert.Fail(Where());
 }
}
}
#endif
