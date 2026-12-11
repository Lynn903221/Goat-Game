#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace OneMoreTime.Tests {
public class FiveAreaRouteTests {
 CaveRoom room;bool hold;
 IEnumerator Load(int area,int n){MainGameProgress.BeginDebug();CaveChapter.Leave();EditorSceneManager.LoadSceneInPlayMode(GameStructure.ScenePath("Area0"+area+"_Room0"+n),new LoadSceneParameters(LoadSceneMode.Single));yield return null;room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);hold=false;Sim();}
 void Sim(InputFrame f=default,bool record=false,bool reverse=false){room.Step(f,.02f,record,reverse,hold);Assert.AreEqual(0,room.Deaths,"Death at "+room.player.Position);}
 void Tick(int n){for(int i=0;i<n;i++)Sim();}
 void StartRecord(){for(int i=0;i<14;i++)Sim(default,true);Sim();Assert.IsTrue(room.Recording);}
 void Save(){Sim(default,true);Sim();Assert.AreEqual(RewindPlaytest.Mode.Rewinding,room.replay.State);Tick(120);Assert.NotNull(room.replay.Memory);}
 void Play(){Sim(default,true);Sim();}
 void Node(int i){Go(room.transform.Cast<Transform>().First(x=>x.name.StartsWith("Route "+i+" ")).name);}
 void Go(string name){var target=room.transform.Find(name);Assert.NotNull(target,name);var solid=target.GetComponent<BoxCollider2D>();float y=solid.bounds.max.y;var mushroom=room.mushrooms.FirstOrDefault(m=>Mathf.Abs(m.transform.position.x-target.position.x)<.1f&&Mathf.Abs(m.transform.position.y-y)<.1f);int before=mushroom!=null?mushroom.Bounces:0;
  for(int i=0;i<280;i++){
   if(room.player.OnEcho&&Mathf.Abs(room.player.Position.x-target.position.x)<2&&room.player.Position.y>=y&&room.player.Position.y<y+3)return;
   if(room.Complete||mushroom!=null&&mushroom.Bounces>before||mushroom==null&&room.player.Grounded&&room.player.GroundCollider==solid)return;
   float dx=target.position.x-room.player.Position.x;var f=new InputFrame{held=true};if(!room.player.CaptureRewind().mushroomFlight){f.move=Mathf.Abs(dx)>.2f?Mathf.Sign(dx):0;
    if(room.player.Grounded&&room.player.GroundCollider!=null){var ground=room.player.GroundCollider.bounds;float edge=f.move<0?ground.min.x:ground.max.x;float targetEdge=f.move<0?solid.bounds.max.x:solid.bounds.min.x;bool gap=f.move<0?targetEdge<edge-.05f:targetEdge>edge+.05f;bool high=y>room.player.Position.y+.1f;
     if(!high&&Physics2D.Raycast(new Vector2(edge+f.move*.35f,room.player.Position.y+.2f),Vector2.down,.45f,room.player.worldMask).collider!=null)gap=false;
     if(high&&Mathf.Abs(dx)<solid.bounds.extents.x+.3f||(gap||high)&&Mathf.Abs(edge-room.player.Position.x)<.55f)f.jump=true;
    }}Sim(f);
  }Assert.Fail("Could not reach "+name+" from "+room.player.Position+" ground="+room.player.GroundCollider);
 }
 void Finish(){for(int i=0;i<140&&!room.Complete;i++)Sim(new InputFrame{move=Mathf.Sign(room.goal.center.x-room.player.Position.x),held=true});Assert.IsTrue(room.Complete);}
 [UnityTest]public IEnumerator CavernPauseBridgeFullRoute(){
  yield return Load(3,1);for(int n=1;n<=4;n++)Node(n);StartRecord();Node(5);Node(6);Tick(15);Save();Play();var gate=room.memoryGates.Single();
  for(int i=0;i<490&&!gate.sensor.Contains(room.echo.Pose.position);i++)Sim();Assert.IsTrue(gate.sensor.Contains(room.echo.Pose.position));hold=true;Sim();Assert.IsTrue(gate.Active);Node(5);Node(6);Go("Paused replay crystal bridge");Node(7);Node(8);Finish();
 }
 [UnityTest]public IEnumerator CavernReverseTowerFullRoute(){
  yield return Load(3,2);for(int n=1;n<=6;n++)Node(n);StartRecord();Node(7);Node(8);Node(9);Tick(10);Save();Play();Node(7);Node(8);Node(9);Tick(160);Sim(default,false,true);var gate=room.memoryGates.Single();for(int i=0;i<300&&!gate.Active;i++)Sim();Assert.IsTrue(gate.Active);Node(10);Node(11);Node(12);Finish();
 }
 [UnityTest]public IEnumerator CavernStoneGateFullRoute(){
  yield return Load(3,3);StartRecord();for(int i=0;i<5;i++)Go("Replay branch "+i);Tick(15);Save();Play();for(int i=0;i<490&&room.replay.State==RewindPlaytest.Mode.Playing;i++)Sim();Sim(default,false,true);var gate=room.memoryGates.Single();for(int i=0;i<30&&!gate.Active;i++)Sim();Assert.IsTrue(gate.Active);
  for(int n=1;n<=6;n++)Node(n);Go("Resonant crystal support");Node(7);Node(8);Finish();
 }
 [UnityTest]public IEnumerator ManorFinaleApproachAndCombinedMemoryExit(){
  yield return Load(4,3);
  var positions=new[]{new Vector2(162,8),new Vector2(166,10),new Vector2(170.5f,9),new Vector2(175,7),new Vector2(180,4),new Vector2(184,1),new Vector2(199,0),new Vector2(215,0)};
  foreach(var p in positions){room.exploration.Flash();Hop(p);}StartRecord();Hop(new Vector2(221,0));Tick(15);Save();Play();Tick(200);Sim(default,false,true);var gate=room.memoryGates.Single();for(int i=0;i<120&&!gate.Active;i++)Sim();Assert.IsTrue(gate.Active);room.exploration.Flash();
  // Leave a low copy in the final gap, land back on the foothold, then use it.
  Hop(new Vector2(227,2));Hop(new Vector2(232,4.2f));
  for(int i=0;i<25&&room.player.Position.x<233.5f;i++)Sim(new InputFrame{move=1,held=true});
  Sim(new InputFrame{move=1,jump=true,held=true});for(int i=0;i<5;i++)Sim(new InputFrame{move=1,held=true});Sim(new InputFrame{freeze=true,held=true});Tick(18);
  for(int i=0;i<60;i++){Sim(new InputFrame{move=room.player.Position.x>232?-1:0,held=true});if(room.player.Grounded)break;}
  Assert.IsTrue(room.player.Grounded);Sim(new InputFrame{move=1,jump=true,held=true});for(int i=0;i<100&&!room.player.OnEcho;i++)Sim(new InputFrame{move=room.player.Position.x<room.shutter.Position.x?1:0,held=true});Assert.IsTrue(room.player.OnEcho);
  Sim(new InputFrame{move=1,jump=true,held=true});for(int i=0;i<130&&!room.Complete;i++)Sim(new InputFrame{move=1,held=true});Assert.IsTrue(room.Complete);
 }
 void Hop(Vector2 target){for(int t=0;t<240;t++){var p=room.player.Position;float dx=target.x-p.x,dy=target.y-p.y;if(room.Complete||room.player.Grounded&&Mathf.Abs(dx)<.8f&&Mathf.Abs(dy)<.2f)return;
  float disc=room.player.tuning.jumpSpeed*room.player.tuning.jumpSpeed-2*room.player.tuning.gravity*Mathf.Max(0,dy);float reach=disc>0?(room.player.tuning.jumpSpeed+Mathf.Sqrt(disc))/room.player.tuning.gravity*room.player.tuning.speed:0;bool jump=room.player.Grounded&&(dy>.2f||Mathf.Abs(dx)>2)&&Mathf.Abs(dx)<=reach+.5f;
  Sim(new InputFrame{move=Mathf.Abs(dx)>.1f?Mathf.Sign(dx):0,jump=jump,held=true});}Assert.Fail("Could not hop "+target+" from "+room.player.Position);}
}
}
#endif
