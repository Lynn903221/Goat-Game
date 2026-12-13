using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace OneMoreTime.EditorTools {
public static partial class CaveRoomBuilder {
 const string Root=DemoBuilder.Root;
 public const string Folder=Root+"/Scenes/Cave";
 static Transform root;static CaveRoom room;static int layer;
 static readonly Color Cyan=new Color(.40f,.9f,1);
 struct Node {public float x,y,w;public char kind;public Node(float x,float y,float w,char kind){this.x=x;this.y=y;this.w=w;this.kind=kind;}}
 static Node N(float x,float y,char kind='R',float width=3)=>new Node(x,y,width,kind);
 [MenuItem("Tools/One More Time/Build Designer Cave Rooms")]
 public static void Build(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode before rebuilding caves");
  Directory.CreateDirectory(Folder);AssetDatabase.Refresh();CaveArtBuilder.Build();layer=DemoBuilder.GetLayer();
  BuildRoom(1,new[]{N(2,0,'K',6),N(7,1),N(11,2.5f),N(16,2.5f,'M',5),N(16,9,'K',7),N(22,9),N(26,11,'M'),N(32,14,'M'),N(38,18,'W',5),N(38,22,'K',6),N(44,22,'M'),N(50,24),N(47,29,'M'),N(54,33,'M'),N(49,38,'M'),N(56,43,'K',6),
   N(63,43,'S',4),N(67,43,'M'),N(74,46,'K',5),N(80,44,'M'),N(88,48,'F'),N(93,48,'M'),N(100,51,'F'),N(104,53,'M'),N(110,57,'C'),N(114,59,'M'),N(120,63,'K',5),N(126,63,'F',4),N(130,59,'M'),N(136,63,'M'),N(142,68,'R',6),N(147,68,'G',5)});
  BuildRoom(2,new[]{N(2,0,'K',6),N(8,0,'M',4),N(15,4,'S',4),N(19,3,'M'),N(25,7,'M'),N(32,10,'K',6),N(37,10,'M'),N(43,15,'M'),N(39,19,'M'),N(45,23,'C'),N(49,25,'M'),N(43,30,'M'),N(49,35,'K',5),N(55,37,'S',4),N(60,39,'M'),N(67,37,'M'),N(75,41,'K',5),
   N(81,41,'S'),N(84,40,'M'),N(91,45,'C'),N(95,47.5f,'M'),N(102,52,'F'),N(106,54,'M'),N(112,59,'C'),N(116,61.5f,'M'),N(123,66,'K',6),N(129,66,'F',5),N(133,61,'M'),N(140,65,'M'),N(135,70,'M'),N(142,75,'R',6),N(147,75,'G',5)});
  BuildRoom(3,new[]{N(2,0,'K',6),N(8,0,'M'),N(15,4,'M'),N(23,4,'R',6),N(29,4,'M'),N(34,9,'F'),N(38,11,'M'),N(44,15,'C'),N(48,17,'K',5),N(54,17,'M'),N(54,24,'F'),N(59,26,'S'),N(64,26,'M'),N(64,33,'F'),N(60,35,'R'),N(55,35,'M'),N(49,39,'F'),N(44,41,'S'),N(40,43,'C'),N(36,45,'K',5),
   N(42,47),N(47,49,'M'),N(54,53,'W'),N(59,55,'S'),N(64,54,'C'),N(69,56,'M'),N(76,52,'M'),N(84,55,'R',5),N(90,55,'K',5),N(96,55,'M'),N(104,55,'M'),N(112,55,'R',5),N(118,55,'G',6)});
  BuildLaterRooms();BuildExplorationRooms();BuildSelection();AssetDatabase.SaveAssets();
 }
 [MenuItem("Tools/One More Time/Build Cave Rooms 4 and 5")]
 public static void BuildLaterRooms(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode first");
  Directory.CreateDirectory(Folder);AssetDatabase.Refresh();CaveArtBuilder.Build();layer=DemoBuilder.GetLayer();
  BuildRoom(4,new[]{N(2,0,'K',6),N(8,0,'M'),N(15,4,'S'),N(20,4,'M'),N(26,8,'F'),N(31,10,'F'),N(36,12,'S'),N(41,12,'M'),N(47,19,'K',6),N(54,19,'M'),N(60,24,'M'),N(66,29,'M'),N(72,34,'M'),N(78,39,'K',6),N(86,39,'M'),N(86,43.5f,'W',4),N(90,47,'R',4),N(95,53.5f,'K',5),N(101,53.5f,'M'),N(108,58,'S'),N(113,60,'F'),N(118,62,'K',5),N(124,58,'M'),N(130,52,'F'),N(126,50,'F'),N(132,48,'M'),N(138,43,'C'),N(145,43,'K',5),N(151,43,'G',5)});
  BuildRoom(5,new[]{N(2,0,'K',6),N(8,0,'M'),N(14,4,'F'),N(19,6,'F'),N(24,8,'M'),N(31,12,'S'),N(36,12,'M'),N(43,16,'F'),N(48,18,'M'),N(55,22,'K',6),N(61,22,'M'),N(68,26,'C'),N(73,28,'M'),N(80,32,'S'),N(85,32,'M'),N(92,35,'K',6),N(99,35,'M'),N(106,39,'C'),N(111,41,'M'),N(117,45,'S'),N(122,47,'C'),N(126,49.5f,'W',4),N(132,53.5f,'R',5),N(138,53.5f,'G',5)});
  BuildSelection();AssetDatabase.SaveAssets();
 }
 static void BuildRoom(int number,Node[] nodes){
  string path=Folder+"/Cave_Room0"+number+".unity";DemoBuilder.BackupScene(path);
  var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(path);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save cave scene before rebuilding: "+path);
  if(!loaded)scene=File.Exists(path)?EditorSceneManager.OpenScene(path,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
  SceneManager.SetActiveScene(scene);var old=scene.GetRootGameObjects().FirstOrDefault(x=>x.name=="Designer Cave Managed");if(old!=null)Object.DestroyImmediate(old);
  var g=new GameObject("Designer Cave Managed");root=g.transform;room=g.AddComponent<CaveRoom>();room.roomNumber=number;room.font=PresentationBuilder.Font;room.spawn=new Vector2(nodes[0].x,nodes[0].y);room.bounds=new Rect(-4,-7,nodes.Max(n=>n.x)+13,nodes.Max(n=>n.y)+22);
  var player=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/Player.prefab"));player.transform.SetParent(root);player.transform.position=room.spawn;room.player=player.GetComponent<PlayerMotor2D>();room.visual=player.GetComponentInChildren<PlayerVisual>();room.player.worldMask=1<<layer;room.player.tuning=AssetDatabase.LoadAssetAtPath<PlayerTuning>(Root+"/Config/AdventurePlayerTuning.asset");
  var echo=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/FreezeEcho.prefab"));echo.transform.SetParent(root);room.echo=echo.GetComponent<EchoSurface>();
  var camera=new GameObject("Cave Camera");camera.transform.SetParent(root);room.view=camera.AddComponent<Camera>();room.view.tag="MainCamera";room.view.orthographic=true;room.view.orthographicSize=6;room.view.backgroundColor=new Color(.025f,.035f,.065f);camera.AddComponent<AudioListener>();
  // Large, dim mineral bands sit behind gameplay; crystal clusters provide local cave light.
  for(int i=0;i<26;i++){float x=i*6,y=Mathf.Sin(i*1.4f)*5+nodes[Mathf.Min(i*nodes.Length/26,nodes.Length-1)].y+6;Image("Distant cave shelf",new Vector2(x,y),new Vector2(12,7),"Rock",-25,new Color(.42f,.48f,.65f));}
  for(int i=0;i<nodes.Length;i++){
   var n=nodes[i];var platform=Platform("Route "+i+" "+n.kind,n.x,n.y,n.w,n.kind);
   if((number==3&&i==25)||(number==4&&i==22))platform.GetComponent<BoxCollider2D>().enabled=false;
   if(n.kind=='K')Checkpoint(new Vector2(n.x,n.y));
   if(n.kind=='M'){
    var target=nodes[Mathf.Min(i+1,nodes.Length-1)];Mushroom(new Vector2(n.x,n.y),new Vector2(target.x,target.y),number==3&&i>=29);
    Glow(new Vector2(n.x,n.y+1),7);
   }
   if(n.kind=='W'||(number==1&&i==11)||(number==2&&(i==9||i==20||i==26))||(number==3&&i==11))Star(new Vector2(n.x,n.y+2.2f));
   if(n.kind=='G'){room.goal=new Rect(n.x-1,n.y,2,2);Image("Room exit crystal",new Vector2(n.x,n.y+1.2f),new Vector2(1,2.4f),"Crystal",5,Cyan);}
   Crystal(new Vector2(n.x-n.w*.4f,n.y+.32f),.6f);
   // Hazard pits follow the planned gaps rather than covering the intended landing surfaces.
   if(i<nodes.Length-1){var next=nodes[i+1];float left=n.x+n.w/2,right=next.x-next.w/2;
    if(right>left+.2f){float floor=Mathf.Min(n.y,next.y)-4.5f;
     bool overlapsOtherRoute=nodes.Any(other=>other.x>=left-3&&other.x<=right+3&&other.y>=floor-4&&other.y<=floor+1.5f);
     if(!overlapsOtherRoute)Hazard(new Rect(left,floor,right-left,.65f),false,number==1&&i==4);
    }
   }
   if((number==3&&i>1&&i<25&&i%3==0)||(number>=4&&i>1&&i<14&&i%4==0)){float hazardX=n.x-(number==4&&i==12?4:0);var fall=Hazard(new Rect(hazardX-1.1f,n.y+7,2.2f,1),true,false);if(number==3&&(i==9||i==12||i==15))fall.triggerDistance=6.5f;Image("Cave ceiling",new Vector2(hazardX,n.y+8.7f),new Vector2(5,2),"Rock",-2,Color.white);}
  }
  // Room 1.2 / 2.2: side spikes punish the wrong launch; the safe arc clears their top.
  foreach(int i in number==1?new[]{8,18,25}:number==2?new[]{6,16,24}:number==3?new[]{3,9,15}:new int[0]){
   var n=nodes[i];Hazard(new Rect(n.x+n.w/2+.35f,n.y-3,.65f,2.2f),false,false,90);
  }
  if(number==3){
   // Final narrow passage: BOTH rows are static. Never add falling hazards here.
   Platform("Final corridor floor",101,54.25f,28,'R');
   Platform("Final corridor entry",92.5f,55,7,'R');
   Hazard(new Rect(92,54.25f,22,.42f),false,false);
   Hazard(new Rect(92,57.4f,22,.55f),false,false,180);
   // Mushrooms are on raised safe islands above the floor spikes.
  }
  if(number==4){
   Resonance(new Rect(84.5f,42.8f,3,2.5f),new Vector2(86,44.4f));
   // Long side spikes frame the descent; they do not cross the safe launch corridor.
   Hazard(new Rect(121,46,.65f,10),false,false,90);Hazard(new Rect(136,53,.65f,5),false,false,90);
   HangingMoss(new Vector2(108,64));HangingMoss(new Vector2(130,61));
  }
  if(number==5)BuildFinale();
  // Low fallback kill volume catches all off-route falls without transporting to another room.
  Hazard(new Rect(-4,-9,room.bounds.width,1),false,true);
  room.mushrooms=g.GetComponentsInChildren<CaveMushroom>();room.hazards=g.GetComponentsInChildren<CaveHazard>();room.crumbles=g.GetComponentsInChildren<CaveCrumble>();room.checkpoints=g.GetComponentsInChildren<RoomCheckpoint>();
  foreach(var sr in g.GetComponentsInChildren<SpriteRenderer>(true))sr.sharedMaterial=Material();
  if(number==1){
   string palette=Root+"/Prefabs/Cave";Directory.CreateDirectory(palette);AssetDatabase.Refresh();
   PrefabUtility.SaveAsPrefabAsset(room.mushrooms[0].gameObject,palette+"/FluorescentMushroom.prefab");
   PrefabUtility.SaveAsPrefabAsset(room.crumbles[0].gameObject,palette+"/FragileCrystal.prefab");
   PrefabUtility.SaveAsPrefabAsset(root.Find("Route 24 C").gameObject,palette+"/CrystalPlatform.prefab");
   PrefabUtility.SaveAsPrefabAsset(g.GetComponentInChildren<CaveMoss>().gameObject,palette+"/SlipperyMoss.prefab");
   PrefabUtility.SaveAsPrefabAsset(room.hazards[0].gameObject,palette+"/StaticSpikes.prefab");
  }
  if(number==3){var falling=g.GetComponentsInChildren<CaveHazard>().First(h=>h.falling);PrefabUtility.SaveAsPrefabAsset(falling.gameObject,Root+"/Prefabs/Cave/FallingStalactite.prefab");}
  EditorSceneManager.SaveScene(scene,path);AddBuild(path);if(!loaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
 }
 static Material Material(){const string path=Root+"/Art/Cave/CaveUnlit.mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null){m=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(m,path);}return m;}
 static GameObject Image(string name,Vector2 p,Vector2 size,string sprite,int order=2,Color? tint=null)=>PresentationBuilder.Image(root,name,CaveArtBuilder.Get(sprite),p,size,order,tint??Color.white);
 static GameObject Platform(string name,float x,float y,float w,char kind){
  var g=new GameObject(name);g.transform.SetParent(root);g.transform.position=new Vector2(x,y-.2f);g.layer=layer;var c=g.AddComponent<BoxCollider2D>();c.size=new Vector2(w,.4f);g.AddComponent<OneWayPlatform>();
  string art=kind=='F'?"Fragile":kind=='C'?"CrystalPlatform":"Rock";
  var sr=g.AddComponent<SpriteRenderer>();sr.sprite=CaveArtBuilder.Get(art);sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(w,kind=='C'||kind=='F'?.8f:.4f);sr.sortingOrder=3;
  if(kind=='F'){var f=g.AddComponent<CaveCrumble>();f.solid=c;f.graphic=sr;}
  if(kind=='S'){g.AddComponent<CaveMoss>();Image("Slippery moss",new Vector2(x,y+.04f),new Vector2(w,.48f),"Moss",5);}
  if(room.journey==null&&kind!='C'&&kind!='F'){
   // Silhouettes match the rock cliff in the sketch without blocking arcs from below.
   Image("Rock outcrop",new Vector2(x,y-1.7f),new Vector2(w*.8f,2.8f),"Rock",1,new Color(.72f,.78f,.87f));
  }
  return g;
 }
 static void Mushroom(Vector2 at,Vector2 target,bool low=false){
  var g=new GameObject("Fluorescent mushroom");g.transform.SetParent(root);g.transform.position=at;
  var m=g.AddComponent<CaveMushroom>();m.contact=g.AddComponent<BoxCollider2D>();m.contact.isTrigger=true;m.contact.size=new Vector2(1.35f,.38f);m.contact.offset=new Vector2(0,.18f);
  float dy=target.y-at.y,vy=Mathf.Max(17,Mathf.Sqrt(2*room.player.tuning.gravity*(Mathf.Max(0,dy)+2.3f)));if(low)vy=8;if((room.roomNumber==3&&at.x==69)||(room.roomNumber==4&&at.x==124))vy=-3.5f;float t=(vy+Mathf.Sqrt(vy*vy-2*room.player.tuning.gravity*dy))/room.player.tuning.gravity;
  if(room.journey!=null)m.flightTime=t;
  m.launchVelocity=new Vector2((target.x-at.x)/t,vy);m.ceilingMounted=vy<0;
  m.cap=Image("Glowing cap",at+Vector2.up*.35f,new Vector2(1.7f,1.15f),"Mushroom",7).GetComponent<SpriteRenderer>();m.cap.transform.SetParent(g.transform,true);if(vy<0)m.cap.transform.rotation=Quaternion.Euler(0,0,180);
  // A small in-world chevron reads as the mushroom's direction, not the designer's route arrows.
  var arrow=Image("Launch rune",at+new Vector2(0,.95f),new Vector2(.15f,.45f),"Crystal",6,Cyan);arrow.transform.rotation=Quaternion.Euler(0,0,-Mathf.Atan2(m.launchVelocity.x,m.launchVelocity.y)*Mathf.Rad2Deg);arrow.transform.SetParent(g.transform,true);
 }
 static void Crystal(Vector2 at,float height){Image("Decorative crystal",at,new Vector2(height*.65f,height),"Crystal",4,new Color(.45f,.72f,.85f));}
 static void Glow(Vector2 at,float size){Image("Mushroom halo",at,new Vector2(size,size),"Glow",-8);}
 static void Star(Vector2 at){Image("Freeze hint star",at,new Vector2(.55f,.55f),"Star",7);}
 static void Checkpoint(Vector2 at){var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/WorldOne/StoneGoatCheckpoint.prefab");var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab);g.transform.SetParent(root);g.transform.position=at;g.name="Respawn stone goat";
  var mark=g.GetComponent<RoomCheckpoint>();var oldVisual=mark.stoneVisual;var art=new GameObject("Stone statue art");art.transform.SetParent(g.transform,false);art.transform.localPosition=Vector2.left*1.2f;
  var sr=art.AddComponent<SpriteRenderer>();sr.sprite=oldVisual.target.sprite;sr.sortingOrder=8;sr.sharedMaterial=oldVisual.target.sharedMaterial;
  var visual=art.AddComponent<StoneCheckpointVisual>();visual.target=sr;visual.frames=oldVisual.frames;Object.DestroyImmediate(oldVisual.target);Object.DestroyImmediate(oldVisual);mark.stoneVisual=visual;}
 static CaveHazard Hazard(Rect r,bool falling,bool water,float rotation=0){
  var g=new GameObject(falling?"Delayed falling stalactite":water?"Deadly water":"Static spikes");g.transform.SetParent(root);g.transform.position=r.center;var h=g.AddComponent<CaveHazard>();h.falling=falling;h.volume=g.AddComponent<BoxCollider2D>();h.volume.isTrigger=true;h.volume.size=r.size;
  if(water){var sr=g.AddComponent<SpriteRenderer>();sr.sprite=PresentationBuilder.White();sr.drawMode=SpriteDrawMode.Tiled;sr.size=r.size;sr.color=new Color(.14f,.38f,.8f,.8f);sr.sortingOrder=4;
   if(r.width<30){var waterPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/WorldOne/FlowingRiver.prefab");if(waterPrefab!=null){var flow=(GameObject)PrefabUtility.InstantiatePrefab(waterPrefab);flow.transform.SetParent(g.transform);flow.transform.position=new Vector2(r.xMin,r.yMax-.5f);flow.transform.localScale=new Vector3(r.width/6,1,1);}}
  }
  else{int count=Mathf.Max(1,Mathf.CeilToInt((rotation==90?r.height:r.width)/.65f));for(int i=0;i<count;i++){
   var p=r.center+(rotation==90?Vector2.up:Vector2.right)*((i+.5f)/count-.5f)*(rotation==90?r.height:r.width);var art=Image("Sharp mineral",p,rotation==90?new Vector2(r.height/count*1.1f,r.width):new Vector2(r.width/count*1.1f,r.height),"Stalactite",6);art.transform.rotation=Quaternion.Euler(0,0,falling?0:rotation+180);art.transform.SetParent(g.transform,true);
  }}
  return h;
 }
 static void Resonance(Rect area,Vector2 top){
  var device=new GameObject("Freeze resonance device");device.transform.SetParent(root);room.resonance=device.AddComponent<CaveResonance>();room.resonance.captureArea=area;
  var platform=Platform("Resonant crystal support",top.x,top.y,3,'C');room.resonance.support=platform.GetComponent<BoxCollider2D>();room.resonance.graphic=platform.GetComponent<SpriteRenderer>();room.resonance.support.enabled=false;room.resonance.graphic.color=new Color(.5f,.7f,.8f,.2f);
 }
 static void HangingMoss(Vector2 at){Image("Hanging moss",at,new Vector2(1.5f,1),"Moss",-1,new Color(.35f,.7f,.5f)).transform.rotation=Quaternion.Euler(0,0,180);}
 static void BuildFinale(){
  var branch=new[]{N(87,35,'M'),N(80,39,'M'),N(74,43,'S'),N(69,45,'F'),N(64,45,'R',5)};
  for(int i=0;i<branch.Length;i++){var n=branch[i];Platform("Replay branch "+i,n.x,n.y,n.w,n.kind);Crystal(new Vector2(n.x-.8f,n.y+.4f),.6f);
   if(n.kind=='M'){var target=branch[i+1];Mushroom(new Vector2(n.x,n.y),new Vector2(target.x,target.y));Glow(new Vector2(n.x,n.y+1),7);}
  }
  var plateObject=new GameObject("Film pressure plate");plateObject.transform.SetParent(root);plateObject.transform.position=new Vector2(64,45);var plate=plateObject.AddComponent<PressurePlate>();plate.width=2;
  plate.graphic=Image("Recording plate",new Vector2(64,45.05f),new Vector2(2,.15f),"CrystalPlatform",7,Color.white).GetComponent<SpriteRenderer>();plate.graphic.sprite=PresentationBuilder.White();plate.graphic.color=GameUI.Gold;plate.graphic.transform.SetParent(plateObject.transform,true);
  var gateObject=new GameObject("Final timed stone gate");gateObject.transform.SetParent(root);gateObject.transform.position=new Vector2(135,54.5f);gateObject.layer=layer;
  var gate=gateObject.AddComponent<CaveTimedGate>();gate.plate=plate;gate.openSeconds=6;gate.solid=gateObject.AddComponent<BoxCollider2D>();gate.solid.size=new Vector2(.8f,14);
  gate.graphic=gateObject.AddComponent<SpriteRenderer>();gate.graphic.sprite=CaveArtBuilder.Get("Rock");gate.graphic.drawMode=SpriteDrawMode.Tiled;gate.graphic.size=gate.solid.size;gate.graphic.sortingOrder=8;room.timedGate=gate;
  Resonance(new Rect(124.7f,50.2f,3,2),new Vector2(126,51.4f));
  for(int i=0;i<5;i++)HangingMoss(new Vector2(58+i*15,52+i*.5f));
  // Warm lamps mark the chapter exit from the cold mushroom-lit cave.
  for(int i=0;i<3;i++){var at=new Vector2(131+i*4,54.5f);Image("Warm exit lantern",at,new Vector2(.3f,.55f),"Star",7,Color.white);Image("Warm exit light",at,new Vector2(6,6),"AmberGlow",-7,Color.white);}
 }
 static void AddBuild(string path){if(!EditorBuildSettings.scenes.Any(s=>s.path==path))EditorBuildSettings.scenes=EditorBuildSettings.scenes.Concat(new[]{new EditorBuildSettingsScene(path,true)}).ToArray();}
 static void BuildSelection(){
  string path=Folder+"/Cave_Select.unity";var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(path);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save cave selection scene first");if(!loaded)scene=File.Exists(path)?EditorSceneManager.OpenScene(path,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
  var old=scene.GetRootGameObjects().FirstOrDefault(x=>x.name=="Cave Selection Managed");if(old!=null)Object.DestroyImmediate(old);var root=new GameObject("Cave Selection Managed");root.AddComponent<CaveSelection>().font=PresentationBuilder.Font;var camera=new GameObject("Camera").AddComponent<Camera>();camera.transform.SetParent(root.transform);camera.backgroundColor=new Color(.025f,.04f,.08f);camera.clearFlags=CameraClearFlags.SolidColor;camera.gameObject.AddComponent<AudioListener>();
  EditorSceneManager.SaveScene(scene,path);AddBuild(path);if(!loaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
 }
}
}
