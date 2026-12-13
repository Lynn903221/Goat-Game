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
 CaveRoom room;bool hold;int frames;
 IEnumerator Load(int area,int n){MainGameProgress.StartOver();CaveChapter.Leave();EditorSceneManager.LoadSceneInPlayMode(GameStructure.ScenePath("Area0"+area+"_Room0"+n),new LoadSceneParameters(LoadSceneMode.Single));yield return null;room=Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);hold=false;frames=0;Sim();}
 void Sim(InputFrame f=default,bool record=false,bool reverse=false){var before=room.player.Position;frames++;room.Step(f,.02f,record,reverse,hold);Assert.AreEqual(0,room.Deaths,"Death at "+before);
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
 void Shot(int number){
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
 void Photo(float x,float y,float target,float height){
  Walk(x);float d=Mathf.Sign(target-x);
  Sim(new InputFrame{jump=true,move=d,held=true});for(int i=0;i<6;i++)Sim(new InputFrame{move=d,held=true});
  Sim(new InputFrame{freeze=true});Tick(20);Land(x,y,false);
  var p=room.shutter.Position;Land(p.x,p.y+.9f);Tick(2);Land(target,height);
 }
 void EndManor(){
  for(int i=0;i<100&&!room.Complete;i++)Sim(new InputFrame{move=1});
  Assert.IsTrue(room.Complete,room.player.Position.ToString());Assert.AreEqual(0,room.Deaths);
 }
 [UnityTest]public IEnumerator ManorStudy(){
  yield return Load(4,1);Walk(18);Land(15,2);Land(11,4);Photo(11,4,7,8.2f);
  Land(11,10);Land(15,9);Land(19,11);Land(23,11);Land(27,11);Land(31,13);Photo(31,13,35,17.2f);
  Land(39,17);Land(43,17);Land(47,16);Walk(51);Land(55,18);Land(59,19);room.exploration.Flash();
  Photo(59,19,63,23.2f);Land(67,23);Land(71,23);Land(75,22);Land(79,16);
  Land(82,18);Land(85,20);Land(88,22);Land(92,21);Photo(92,21,96,25.2f);
  Land(100,26);Land(104,25);room.exploration.Flash();Land(108,23);Land(112,21);Land(116,19);Land(120,16);EndManor();Tick(41);yield return null;Assert.AreEqual("Area04_Room02",SceneManager.GetActiveScene().name);
 }
 [UnityTest]public IEnumerator ManorTheatre(){
  yield return Load(4,2);var m=room.manor;
  Tick(160);Walk(7);Land(10,2);Land(13,4);room.exploration.Flash();Photo(13,4,17,8.2f);
  Land(21,9);Land(25,9);Tick(220);Land(29,11);Land(34,10);Land(37,12);Land(34,14);Tick(220);Land(32,8,false);
  Assert.IsTrue(m.Current.counterweight);Walk(46);Tick(180);Assert.Greater(room.player.Position.y,14);Land(50,17);Walk(53);
  Land(56,19);Land(53,21);room.exploration.Flash();var deck=m.Current.positions[1]+Vector2.up*.2f;Land(deck.x,deck.y);Photo(deck.x,deck.y,61,26.2f);Land(65,14);Walk(74);
  StartRecord();Land(75,16);Land(72,18);Land(75,20);room.exploration.Flash();var ledge=m.Current.positions[2]+Vector2.up*.2f;Land(ledge.x,ledge.y);Land(68,23);Tick(40);Save();
  Assert.IsFalse(m.nursery.Falling);Walk(80);Play();Tick(430);Assert.Greater(m.Current.lift,6.9f);
  Land(84,23);Walk(87);Land(90,25);Land(94,27);room.exploration.Flash();Photo(94,27,98,31.2f);
  Land(102,31);Land(106,31);Land(108,29,false);Walk(111.2f);Tick(100);Walk(109);Tick(240);Walk(111);Tick(170);Walk(113);Tick(180);Walk(117);Tick(40);Assert.IsTrue(m.Current.door);EndManor();Tick(41);yield return null;Assert.AreEqual("Area04_Room03",SceneManager.GetActiveScene().name);
 }
 [UnityTest]public IEnumerator ManorGallery(){
  yield return Load(4,3);var m=room.manor;
  room.exploration.Flash();Walk(8);Walk(12);Walk(10);Land(5,0);Walk(4);Assert.AreEqual(3,m.Current.entry);
  Walk(13);for(int i=0;i<6;i++)Land(i%2==0?16:12,2+i*2);
  Land(16,14);Walk(19);Land(22,16);Land(25,18);FlashDeck();
  Photo(room.player.Position.x,room.player.Position.y,25,24.2f);Land(28,26);Land(32,27);Walk(34);Guardian();
  Assert.IsTrue(m.Current.met);
  Walk(46);DropTo(27);Walk(32);Land(28,26);Land(25,24.2f);FlashDeck();
  Land(18,21);Land(14,22);Land(10,23);Land(6,25);Land(3,27);
  StartRecord();Land(6,25);Land(10,27);Land(13,29);Land(16,31);Tick(20);Save();Play();
  for(int i=0;i<300&&!m.green[0].activeSelf;i++)Sim();
  for(int i=0;i<4;i++)Land(i%2==0?3:0,29+i*2);
  Land(-4,37);Tick(3);Assert.AreEqual(1,m.Current.sequence);
  DropTo(27);Walk(2);DropTo(14);Walk(12);Land(17,14);Walk(29);
  Land(32,16);Land(35,18);Land(38,20);Land(42,20);Land(46,20);Land(50,20);Land(54,20);Tick(3);
  Assert.AreEqual(2,m.Current.sequence);
  Land(50,20);Land(46,20);Land(42,20);Land(38,20);Land(35,18);Land(32,16);Land(28,14);
  Walk(19);Land(22,16);Land(25,18);FlashDeck();Photo(room.player.Position.x,room.player.Position.y,25,24.2f);
  Land(28,26);Land(33,27);Tick(3);Assert.AreEqual(3,m.Current.sequence);
  Walk(31);DropTo(16);DropTo(14);Walk(16);Land(12,14);Walk(-10);m.Interact();Assert.IsTrue(m.Current.prize);
  Walk(12);Land(17,14);Walk(19);Land(22,16);Land(25,18);FlashDeck();
  Photo(room.player.Position.x,room.player.Position.y,25,24.2f);Land(28,26);Land(32,27);Walk(34);Guardian();m.Interact();Assert.IsTrue(m.Current.delivered);EndManor();Tick(45);yield return null;Assert.AreEqual("Area05_Room01",SceneManager.GetActiveScene().name);
 }
 void FlashDeck(){
  Assert.IsTrue(room.exploration.Flash());
  var deck=room.manor.Current.positions[0];
  Land(deck.x,deck.y+.2f);
 }
 void Guardian(){Land(37,29);Land(41,31);Land(38,33);Photo(38,33,42,37.2f);Walk(49);}
 void DropTo(float y){Sim(new InputFrame{drop=true});Land(room.player.Position.x,y,false);}
}
}
#endif
