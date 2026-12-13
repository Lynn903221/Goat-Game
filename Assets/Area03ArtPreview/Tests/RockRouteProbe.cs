#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace Area03ArtPreview.Tests {
using OneMoreTime;
public class RockRouteProbe {
 [System.Serializable]public class Points { public UnityEngine.Vector2[] points; }
 System.Collections.Generic.Dictionary<int,System.Collections.Generic.List<Vector2>> traces=new System.Collections.Generic.Dictionary<int,System.Collections.Generic.List<Vector2>>();
 void Record(){int n=room.areaRoom;if(!traces.ContainsKey(n))traces[n]=new System.Collections.Generic.List<Vector2>();traces[n].Add(room.player.Position);if(room.echo.gameObject.activeSelf)traces[n].Add(room.echo.Pose.position);}
 [TearDown]public void SaveTrace(){System.IO.Directory.CreateDirectory("Artifacts/Area03RockRevision/Traces");foreach(var kv in traces){string f="Artifacts/Area03RockRevision/Traces/Room"+kv.Key+"_"+NUnit.Framework.TestContext.CurrentContext.Test.Name+".json";System.IO.File.WriteAllText(f,JsonUtility.ToJson(new Points{points=kv.Value.ToArray()}));}}
 CaveRoom room;bool hold;int frames;
 IEnumerator Load(int area,int n){if(area==3)MainGameProgress.StartOver();else MainGameProgress.BeginDebug();CaveChapter.Leave();EditorSceneManager.LoadSceneInPlayMode(GameStructure.ScenePath("Area0"+area+"_Room0"+n),new LoadSceneParameters(LoadSceneMode.Single));yield return null;room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);hold=false;frames=0;Sim();}
 void Sim(InputFrame f=default,bool record=false,bool reverse=false){frames++;room.Step(f,.02f,record,reverse,hold);Record();Assert.AreEqual(0,room.Deaths,"Death at "+room.player.Position);
  if(room.journey==null||room.Complete||room.journey.Preview)return;
  room.PresentFrame(1);
  float height=room.view.orthographicSize,width=height*room.view.aspect;
  var center=room.view.transform.position;
  Assert.AreEqual(Mathf.Clamp(room.player.Position.x,room.bounds.xMin+width,room.bounds.xMax-width),center.x,.001f);
  Assert.AreEqual(Mathf.Clamp(room.player.Position.y+1.5f,room.bounds.yMin+height,room.bounds.yMax-height),center.y,.001f);
  Vector2 offset=room.player.Position-(Vector2)room.view.transform.position;
  Assert.That(offset.y,Is.InRange(-5.4f,5.5f),"Vertical framing at "+room.player.Position);
  Assert.Less(Mathf.Abs(offset.x),room.view.orthographicSize*room.view.aspect-.4f,"Horizontal framing at "+room.player.Position);
 }
 void Tick(int n){for(int i=0;i<n;i++)Sim();}
 void StartRecord(){for(int i=0;i<14;i++)Sim(default,true);Sim();Assert.IsTrue(room.Recording);}
 void Save(){Sim(default,true);Sim();Assert.AreEqual(RewindPlaytest.Mode.Rewinding,room.replay.State);Tick(120);Assert.NotNull(room.replay.Memory);}
 void Play(){Sim(default,true);Sim();}
 void Walk(float x){
  for(int i=0;i<250;i++){float dx=x-room.player.Position.x;if(Mathf.Abs(dx)<.18f){Tick(5);return;}Sim(new InputFrame{move=Mathf.Sign(dx)});}
  Assert.Fail("Walk "+x+" at "+room.player.Position);
 }
 void Land(float x,float y,bool jump=true){
  for(int i=0;i<420;i++){
   var p=room.player.Position;
   if(i>0&&room.player.CaptureRewind().mushroomFlight&&Mathf.Abs(p.y-y)<.5f&&Mathf.Abs(p.x-x)<1.1f&&room.player.Velocity.y>10)return;
   if(i>0&&room.player.Grounded&&Mathf.Abs(p.y-y)<.15f&&Mathf.Abs(p.x-x)<.9f)return;
   float dx=x-p.x;Sim(new InputFrame{move=room.player.CaptureRewind().mushroomFlight?0:Mathf.Abs(dx)>.22f?Mathf.Sign(dx):0,held=true,jump=i==0&&jump});
  }
  Assert.Fail("Land "+x+","+y+" from "+room.player.Position);
 }
 void Launch(float x,float tx,float ty){
  for(int i=0;i<120&&!room.player.CaptureRewind().mushroomFlight;i++)Sim(new InputFrame{move=Mathf.Sign(x-room.player.Position.x)});
  Land(tx,ty,false);
 }
 void Finish(){for(int i=0;i<140&&!room.Complete;i++)Sim(new InputFrame{move=Mathf.Sign(room.goal.center.x-room.player.Position.x),held=true});Assert.IsTrue(room.Complete,room.player.Position.ToString());Assert.IsEmpty(room.journey.stars.Where(star=>star.enabled).Select(star=>star.transform.position).ToArray(),"Uncollected stars");Debug.Log($"Cave route {room.areaRoom} simulated {frames*.02f:F2}s, collected {room.journey.Collected}/{room.journey.stars.Length}");}
 void ReverseStep(float from,float pitX,float pitY,float tx,float ty){
  Walk(from);StartRecord();Land(pitX,pitY);Save();Sim(default,false,true);Play();
  for(int i=0;i<180&&room.echo.Pose.position.y<16.7f;i++)Sim();
  Assert.AreEqual(.16f,room.journey.ReverseRate);hold=true;Tick(1);var q=room.echo.Pose.position;Land(q.x,q.y+.9f);Assert.IsTrue(room.player.OnEcho);Land(tx,ty);hold=false;
 }
 void Shot(int number){}
 void UnusedShot(int number){
  var cam=room.view;var rt=RenderTexture.GetTemporary(960,540,24);var old=RenderTexture.active;
  room.PresentFrame(1);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
  var image=new Texture2D(960,540,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,960,540),0,0);image.Apply();
  System.IO.Directory.CreateDirectory("Artifacts/QA/CaveCamera");
  System.IO.File.WriteAllBytes("Artifacts/QA/CaveCamera/room"+number+".png",image.EncodeToPNG());
  cam.targetTexture=null;RenderTexture.active=old;Object.Destroy(image);RenderTexture.ReleaseTemporary(rt);
 }
 [UnityTest]public IEnumerator SunstoneReturnsToDoorFromRightBank(){
  yield return Load(3,1);
  room.replay.UnlockReplayUpgrade();
  room.player.ResetAt(new Vector2(91.15f,24));room.FrameCamera();Tick(3);
  StartRecord();Walk(86.25f);Land(87,17,false);Tick(10);Save();
  Assert.IsTrue(room.journey.Charged);
  Assert.IsTrue(room.journey.wall.activeSelf);
  Play();Tick(160);
  Assert.IsTrue(room.journey.wall.activeSelf,"Forward playback cannot deliver the sunstone");
  Sim(default,false,true);Tick(4);
  Assert.IsTrue(room.journey.Capture().carrying);
  Assert.IsTrue(room.journey.wall.activeSelf,"The echo is still at the bottom");
  Tick(160);
  Assert.IsTrue(room.journey.Returned,"Reverse echo at "+room.echo.Pose.position);
  Assert.IsFalse(room.journey.wall.activeSelf);
  room.Respawn();Assert.IsFalse(room.journey.wall.activeSelf);
 }
 [UnityTest]public IEnumerator SevenFullRoute(){
  yield return Load(3,1);Walk(6);Land(9,1);Land(12,2);Launch(14,20,6);Walk(22.6f);Shot(71);Land(27,6);
  Launch(29,41,12);Launch(43,44,19);Walk(49);Land(52,17);Launch(54,60,19);Walk(65);room.journey.TakeUpgrade();Walk(69);StartRecord();
  Land(72,13);Save();Sim(default,false,true);Play();
  for(int i=0;i<180&&room.echo.Pose.position.y<20.7f;i++)Sim();
  Assert.AreEqual(.16f,room.journey.ReverseRate);hold=true;Tick(1);var q=room.echo.Pose.position;Land(q.x,q.y+.9f);Tick(2);Assert.IsTrue(room.journey.Lifted);Shot(73);
  Land(75,24);hold=false;Walk(82);Shot(72);StartRecord();Land(87,17,false);Tick(10);Save();Assert.IsTrue(room.journey.Charged);
  Sim(default,false,true);Play();Tick(130);Assert.IsTrue(room.journey.Returned);Walk(83);Land(88,24);Finish();Tick(41);yield return null;Assert.AreEqual("Area03_Room02",SceneManager.GetActiveScene().name);
 }
 [UnityTest]public IEnumerator EightFullRoute(){
  yield return Load(3,2);Launch(5,10,4);Land(14,6);Land(17,7);Launch(19,25,10);Walk(28);Land(31,11);Land(34,12);Launch(36,30,15);
  Shot(81);ReverseStep(29,27,10,25,20);Land(23,21);Launch(21,27,24);Walk(30);Land(34,24);Land(37,24);Launch(39,45,24);
  Walk(48);Land(52,24);Launch(56,61,24);Walk(62);StartRecord();Land(66,23);Land(70,22);Land(74,22);Walk(78);Tick(100);Save();
  Assert.IsFalse(room.journey.steps[0].activeSelf);Play();Tick(300);Assert.IsTrue(room.journey.steps[0].activeSelf);
  Shot(82);Land(64,26);Land(68,28);Land(72,30);Land(76,32);Finish();Tick(41);yield return null;Assert.AreEqual("Area03_Room03",SceneManager.GetActiveScene().name);
 }
 [UnityTest]public IEnumerator NineFullRoute(){
  yield return Load(3,3);StartRecord();Walk(6);Tick(100);Save();Play();Tick(180);
  Walk(7);Land(10,1);Land(14,2);Land(18,1);Land(22,0);Sim(default,false,true);Tick(180);Assert.IsTrue(room.journey.Crossed);
  Walk(39);StartRecord();Land(35,2);Land(31,4);Launch(31,26,8);Land(22,10.4f);Land(18,12);Tick(10);Save();
  Walk(42);Land(45,2);Launch(45,51,6);Walk(53);Shot(91);Play();
  Sim(new InputFrame{jump=true,move=1,held=true});for(int i=0;i<6;i++)Sim(new InputFrame{move=1,held=true});Sim(new InputFrame{freeze=true});Tick(20);Land(53,6,false);Tick(220);
  var frozen=room.shutter.Position;Land(frozen.x,frozen.y+.9f);Tick(3);Land(57,11);Assert.IsTrue(room.journey.OnStep);Assert.Greater(room.memoryGates[0].Remaining,1f);Walk(69);Assert.IsTrue(room.journey.SplitSolved);Launch(70,75,15);ReverseStep(74,71,11,71,20);Launch(70,76,25);
  Walk(78);Land(81,27);Land(85,29);Land(88,31);Shot(92);Assert.IsTrue(room.exploration.Interact());Land(92,31);Land(96,30);Land(100,27);Assert.IsFalse(room.journey.mistSteps[0].activeSelf);room.exploration.Flash();Land(104,29);Land(108,31);Finish();Tick(41);yield return null;Assert.AreEqual("Area04_Room01",SceneManager.GetActiveScene().name);
 }
 public IEnumerator ManorFinaleApproachAndCombinedMemoryExit(){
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
