using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace OneMoreTime.EditorTools {
public static partial class CaveRoomBuilder {
 const string CampaignFolder=Root+"/Scenes/Campaign";
 [MenuItem("Tools/One More Time/Build Five Area Campaign")]
 public static void BuildFiveAreas(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play before rebuilding.");
  for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save open scenes before rebuilding.");
  if(string.IsNullOrEmpty(SceneManager.GetActiveScene().path))EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
  Directory.CreateDirectory(CampaignFolder);AssetDatabase.Refresh();layer=DemoBuilder.GetLayer();
  for(int area=3;area<=4;area++)for(int n=1;n<=3;n++)BuildAreaRoom(area,n);
  ConfigureFiveAreas();AssetDatabase.SaveAssets();AssetDatabase.Refresh();
  EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
  Debug.Log("Five-area campaign generated: 12 playable rooms; Area 5 remains unavailable.");
 }
 static void BuildAreaRoom(int area,int number){
  string path=CampaignFolder+"/Area0"+area+"_Room0"+number+".unity";DemoBuilder.BackupScene(path);
  var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(path);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(!loaded)scene=File.Exists(path)?EditorSceneManager.OpenScene(path,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
  try {
   var managed=scene.GetRootGameObjects().FirstOrDefault(x=>x.name=="Five Area Managed");if(managed!=null)Object.DestroyImmediate(managed);
   var g=new GameObject("Five Area Managed");root=g.transform;room=g.AddComponent<CaveRoom>();room.areaNumber=area;room.areaRoom=number;room.roomNumber=area==4?(number==1?6:7):number;
   room.font=PresentationBuilder.Font;room.bounds=new Rect(-5,-8,85,38);room.spawn=new Vector2(2,0);
   var goat=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/Player.prefab"),scene);goat.transform.SetParent(root);room.player=goat.GetComponent<PlayerMotor2D>();room.player.worldMask=1<<layer;room.player.tuning=AssetDatabase.LoadAssetAtPath<PlayerTuning>(Root+"/Config/AdventurePlayerTuning.asset");room.visual=goat.GetComponentInChildren<PlayerVisual>();
   var ghost=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/FreezeEcho.prefab"),scene);ghost.transform.SetParent(root);room.echo=ghost.GetComponent<EchoSurface>();
   var camera=new GameObject("Campaign camera");camera.transform.SetParent(root);room.view=camera.AddComponent<Camera>();room.view.orthographic=true;room.view.orthographicSize=6;room.view.tag="MainCamera";room.view.backgroundColor=area==3?new Color(.025f,.035f,.065f):new Color(.06f,.045f,.055f);camera.AddComponent<AudioListener>();
   if(area==3){if(number==1)CavernEntrance();else if(number==2)CavernTower();else CavernFinale();}
   else {var e=g.AddComponent<CaveExploration>();room.exploration=e;e.room=room;e.startsWithFlash=number>1;
    if(number==1)ManorEntrance(e);else if(number==2)ManorHall(e);else ManorFinale(e);
    e.fog=g.GetComponentsInChildren<CaveFog>();e.chandeliers=g.GetComponentsInChildren<CaveChandelier>();
    e.flashLight=Image("Flash illumination",room.spawn,new Vector2(24,24),"AmberGlow",69,Color.clear).GetComponent<SpriteRenderer>();
   }
   Hazard(new Rect(room.bounds.xMin,room.bounds.yMin-2,room.bounds.width,1),false,true);
   room.mushrooms=g.GetComponentsInChildren<CaveMushroom>();room.hazards=g.GetComponentsInChildren<CaveHazard>();room.crumbles=g.GetComponentsInChildren<CaveCrumble>();room.checkpoints=g.GetComponentsInChildren<RoomCheckpoint>();room.memoryGates=g.GetComponentsInChildren<CaveMemoryGate>();
   foreach(var sr in g.GetComponentsInChildren<SpriteRenderer>(true))sr.sharedMaterial=Material();
   goat.transform.position=room.spawn;
   EditorSceneManager.SaveScene(scene,path);
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
 }
 static void Route(Node[] nodes){
  for(int i=0;i<nodes.Length;i++){var n=nodes[i];Platform("Route "+i+" "+n.kind,n.x,n.y,n.w,n.kind);Crystal(new Vector2(n.x-.6f,n.y+.35f),.6f);
   if(n.kind=='K')Checkpoint(new Vector2(n.x,n.y));
   if(n.kind=='M'&&i+1<nodes.Length){Mushroom(new Vector2(n.x,n.y),new Vector2(nodes[i+1].x,nodes[i+1].y));Glow(new Vector2(n.x,n.y+1),7);}
  }
 }
 static void Goal(Vector2 p){room.goal=new Rect(p.x-1,p.y,2,3);Door(p);}
 static void CavernEntrance(){
  room.roomTitle="回放停格橋";room.lesson="錄下經過發光感應台的路線，回放到感應台時按住 [Shift]，維持水晶橋。短按 [Shift] 切換方向。";
  room.bounds=new Rect(-5,-8,78,34);
  Route(new[]{N(2,0,'K',7),N(8,0,'M'),N(15,4,'S',5),N(20,4,'M'),N(27,9,'K',7),N(34,9,'F',3),N(39,9,'C',4),N(58,9,'K',10),N(65,9,'R',5)});
  MemoryGate(new Rect(37.5f,8.8f,3,2),new Rect(42,8.6f,11,.4f),true,true,false,0);
  Hazard(new Rect(41,-2,13,1),false,true);Goal(new Vector2(66,9));
  CaveBackdrop(0,70,10);
 }
 static void CavernTower(){
  room.roomTitle="逆向回聲高塔";room.lesson="記錄攀上高塔再返回的路線；短按 [Shift] 倒播，讓錄影由右向左經過逆向感應台，開啟石門。定格與錄影可共存。";
  room.spawn=new Vector2(48,19);room.bounds=new Rect(42,10,91,57);
  Route(new[]{N(48,19,'K',7),N(54,19,'M'),N(60,24,'C',5),N(65,24,'M'),N(72,29,'S',5),N(78,29,'M'),N(85,34,'K',7),N(91,34,'R',4),N(97,36.5f,'C',4),N(103,39,'K',6),N(110,39,'F',4),N(116,36,'R',5),N(123,36,'K',8)});
  var fall=Hazard(new Rect(70,36,2,1),true,false);fall.triggerDistance=5;
  MemoryGate(new Rect(94.8f,36.2f,4.4f,2.5f),new Rect(119.5f,30,.7f,16),false,false,true,8);
  Star(new Vector2(91,36));Goal(new Vector2(125,36));CaveBackdrop(44,130,32);
 }
 static void CavernFinale(){
  room.roomTitle="螢火逆行石門";room.lesson="左路錄影踏板、右路前往石門；倒播經過左側金色感應台，石門開啟十秒。定格可留在右路，R 保留兩份記憶。";
  room.roomNumber=5;room.spawn=new Vector2(92,35);room.bounds=new Rect(55,25,94,42);
  Route(new[]{N(92,35,'K',7),N(99,35,'M'),N(106,39,'C'),N(111,41,'M'),N(117,45,'S'),N(122,47,'C'),N(126,49.5f,'R',4),N(132,53.5f,'R',5),N(138,53.5f,'K',7)});
  BuildFinale();
  // The former single-memory workaround becomes an ordinary fixed foothold.
  Object.DestroyImmediate(room.resonance);room.resonance=null;
  var support=root.Find("Resonant crystal support");if(support!=null){support.GetComponent<BoxCollider2D>().enabled=true;support.GetComponent<SpriteRenderer>().color=Color.white;}
  var old=room.timedGate;var gate=old.gameObject.AddComponent<CaveMemoryGate>();gate.sensor=new Rect(62.5f,44.8f,3,2);gate.requiresBackward=true;gate.lingerSeconds=10;gate.solid=old.solid;gate.graphic=old.graphic;gate.sensorGraphic=old.plate.graphic;Object.DestroyImmediate(old);room.timedGate=null;
  Goal(new Vector2(139,53.5f));CaveBackdrop(56,147,44);
 }
 static void ManorEntrance(CaveExploration e){
  RoomSix(e);
  // Keep the old-house puzzle and remove the repeated entrance mushroom well.
  foreach(Transform child in root.Cast<Transform>().ToArray())if(child.name.StartsWith("Mushroom well")||child.name.StartsWith("Blue well")||child.GetComponent<CaveMushroom>()!=null||child.name=="Fluorescent mushroom"||child.name=="Arrival")Object.DestroyImmediate(child.gameObject);
  room.spawn=new Vector2(11.5f,51);room.bounds=new Rect(5,44,118,28);room.roomTitle="閃光舊宅";room.lesson="取得閃光後驅散迷霧；定格、錄影與進階回放繼續可用。";
  Platform("Manor entry safe floor",14,51,10,'R');
 }
 static void ManorHall(CaveExploration e){
  RoomSeven(e);room.roomTitle="水晶殘廳";room.lesson="閃光看清落點；吊燈踩上後 1.65 秒墜落，可用錄影重現，也可留下定格落腳。";
  foreach(Transform child in root.Cast<Transform>().ToArray())if(child.position.x>160)Object.DestroyImmediate(child.gameObject);
  room.bounds=new Rect(-6,-8,173,42);room.goal=new Rect(156,6,3,3);Goal(new Vector2(158,6));
 }
 static void ManorFinale(CaveExploration e){
  RoomSeven(e);room.roomTitle="宅邸深處";room.lesson="先以閃光辨認霧中的逆向感應台，再倒播開門；最後高台需要定格與錄影搭配。第五區尚未開放。";
  foreach(Transform child in root.Cast<Transform>().ToArray())if(child.position.x<155&&child.name!="Manor roof"&&child.GetComponent<PlayerMotor2D>()==null&&child.GetComponent<EchoSurface>()==null&&child.GetComponent<Camera>()==null)Object.DestroyImmediate(child.gameObject);
  room.spawn=new Vector2(157,6);room.bounds=new Rect(150,-8,102,42);e.pickup=Vector2.zero;
  Platform("Recording gallery",215,0,24,'R');Checkpoint(new Vector2(207,0));
  Platform("Final lower step",227,2,4,'C');Platform("Final memory foothold",232,4.2f,4,'C');Platform("Final upper landing",244,7,9,'R');Checkpoint(new Vector2(243,7));
  MemoryGate(new Rect(217,0,3,2),new Rect(238,0,.8f,18),false,false,true,10);
  Fog(new Rect(212,0,29,19));Debris(227,-2,13);Goal(new Vector2(246,7));
 }
 static void MemoryGate(Rect sensor,Rect body,bool bridge,bool held,bool backwards,float linger){
  var g=new GameObject(bridge?"Paused replay crystal bridge":"Reverse replay stone gate");g.transform.SetParent(root);g.transform.position=body.center;g.layer=layer;
  var gate=g.AddComponent<CaveMemoryGate>();gate.sensor=sensor;gate.bridge=bridge;gate.requiresHeld=held;gate.requiresBackward=backwards;gate.lingerSeconds=linger;
  gate.solid=g.AddComponent<BoxCollider2D>();gate.solid.size=body.size;
  gate.graphic=g.AddComponent<SpriteRenderer>();gate.graphic.sprite=PresentationBuilder.White();gate.graphic.drawMode=SpriteDrawMode.Tiled;gate.graphic.size=body.size;
  gate.sensorGraphic=Shape(held?"HOLD sensor":"REVERSE sensor",sensor.center,new Vector2(sensor.width,.16f),GameUI.Mint,7).GetComponent<SpriteRenderer>();
  var label=new GameObject("Crystal instruction");label.transform.SetParent(root);label.transform.position=new Vector2(sensor.center.x,sensor.yMax+1);var text=label.AddComponent<TextMesh>();text.text=held?"HOLD":"REVERSE";text.font=PresentationBuilder.Font;text.fontSize=28;text.characterSize=.06f;text.anchor=TextAnchor.MiddleCenter;text.GetComponent<MeshRenderer>().sharedMaterial=PresentationBuilder.Font.material;
  gate.ResetState();
 }
 static void CaveBackdrop(float left,float right,float y){for(float x=left;x<right;x+=9)Image("Distant mineral shelf",new Vector2(x,y+8),new Vector2(14,9),"Rock",-25,new Color(.23f,.29f,.43f));}
 public static void ConfigureFiveAreas(){
  var campaign=SceneFlow.CampaignScenePaths;
  foreach(string p in campaign)if(!File.Exists(p))throw new FileNotFoundException("Missing campaign scene",p);
  string[] debug={"Debug_Ability1","Debug_Ability2","Debug_Ability3","Debug_Ability5","Debug_AssetSpace"};
  var active=campaign.Concat(debug.Select(GameStructure.ScenePath)).ToArray();
  EditorBuildSettings.scenes=active.Select(p=>new EditorBuildSettingsScene(p,true)).Concat(EditorBuildSettings.scenes.Where(s=>!active.Contains(s.path)).Select(s=>new EditorBuildSettingsScene(s.path,false))).ToArray();
  // Backups already contain the complete former eight-room journey.
  foreach(string old in new[]{"Main_Room04","Main_Room07"}){
   string p=Root+"/Scenes/"+old+".unity";if(AssetDatabase.LoadAssetAtPath<SceneAsset>(p)!=null)AssetDatabase.DeleteAsset(p);
  }
  EditorBuildSettings.scenes=EditorBuildSettings.scenes.Where(s=>File.Exists(s.path)).ToArray();
  JourneyIntegration.Configure();
 }
}
}
