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
  Directory.CreateDirectory(CampaignFolder);AssetDatabase.Refresh();layer=DemoBuilder.GetLayer();ImportCaveTiles();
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
   if(area==3){BuildPair(number);}
   else {var e=g.AddComponent<CaveExploration>();room.exploration=e;e.room=room;e.startsWithFlash=true;
    BuildManor(number);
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
 static void Goal(Vector2 p){room.goal=new Rect(p.x-1,p.y,2,3);Door(p);}
 static void MemoryGate(Rect sensor,Rect body,bool bridge,bool held,bool backwards,float linger){
  var g=new GameObject(bridge?"Paused replay crystal bridge":"Reverse replay stone gate");g.transform.SetParent(root);g.transform.position=body.center;g.layer=layer;
  var gate=g.AddComponent<CaveMemoryGate>();gate.sensor=sensor;gate.bridge=bridge;gate.requiresHeld=held;gate.requiresBackward=backwards;gate.lingerSeconds=linger;
  gate.solid=g.AddComponent<BoxCollider2D>();gate.solid.size=body.size;
  gate.graphic=g.AddComponent<SpriteRenderer>();gate.graphic.sprite=PresentationBuilder.White();gate.graphic.drawMode=SpriteDrawMode.Tiled;gate.graphic.size=body.size;
  gate.sensorGraphic=Shape(held?"HOLD sensor":"REVERSE sensor",sensor.center,new Vector2(sensor.width,.16f),GameUI.Mint,7).GetComponent<SpriteRenderer>();
  var label=new GameObject("Crystal instruction");label.transform.SetParent(root);label.transform.position=new Vector2(sensor.center.x,sensor.yMax+1);var text=label.AddComponent<TextMesh>();text.text=held?"HOLD":backwards?"REVERSE":"7 s";text.font=PresentationBuilder.Font;text.fontSize=28;text.characterSize=.06f;text.anchor=TextAnchor.MiddleCenter;text.GetComponent<MeshRenderer>().sharedMaterial=PresentationBuilder.Font.material;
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
