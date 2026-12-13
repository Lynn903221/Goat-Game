using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace OneMoreTime.EditorTools {
public static partial class ChapterOneExpansionBuilder {
 const string AreaFiveTwoPath=R+"/Scenes/Campaign/Area05_Room02.unity";
 [MenuItem("Tools/One More Time/Build Area 5 Room 2")]
 public static void BuildAreaFiveTwo(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
  var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(AreaFiveTwoPath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save 5-2 edits before rebuilding.");
  if(!loaded)scene=File.Exists(AreaFiveTwoPath)?EditorSceneManager.OpenScene(AreaFiveTwoPath,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
  SceneManager.SetActiveScene(scene);
  try{
   var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Area 5-2 Managed");if(old!=null)Object.DestroyImmediate(old);
   var root=Group(null,"Area 5-2 Managed");var c=new BuildContext{root=root,terrain=Group(root,"Terrain"),scenery=Group(root,"Landscape")};
   c.room=root.gameObject.AddComponent<MainRoom>();c.room.AutoTick=false;c.room.enabled=false;c.room.showTips=false;c.room.movementTutorial=false;c.room.font=PresentationBuilder.Font;c.room.statueEyes=new SpriteRenderer[0];
   c.replay=root.gameObject.AddComponent<RewindPlaytest>();c.replay.AutoTick=false;c.replay.externalCamera=c.replay.externalHud=true;c.replay.font=c.room.font;c.replay.platforms=new RoomPlatform[0];c.replay.crates=new RewindCrate[0];c.replay.pauseTitle="Tundra / Sakura 5-2";
   c.flow=root.gameObject.AddComponent<ChapterOneRoom>();c.flow.room=c.room;c.flow.replay=c.replay;c.flow.roomNumber=14;c.flow.roomTitle="The Frozen Dam";c.flow.nextRoomScene="Area05_Room03";c.flow.filterEnabled=true;
   var player=Prefab(root,R+"/Prefabs/Player.prefab",Vector2.zero);c.room.player=c.replay.player=player.GetComponent<PlayerMotor2D>();c.room.visual=c.replay.visual=player.GetComponentInChildren<PlayerVisual>();c.room.player.tuning=AssetDatabase.LoadAssetAtPath<PlayerTuning>(R+"/Config/MainRoomPlayerTuning.asset");c.room.player.worldMask=1<<DemoBuilder.GetLayer();
   var echo=Prefab(root,R+"/Prefabs/FreezeEcho.prefab",Vector2.zero);c.replay.echo=echo.GetComponent<EchoSurface>();echo.name="Recorded goat";echo.SetActive(false);
   var shutter=root.gameObject.AddComponent<ShutterAbility>();c.room.shutter=shutter;shutter.room=c.room;shutter.unlockedOnEntry=true;
   var frozen=Prefab(root,R+"/Prefabs/FreezeEcho.prefab",Vector2.zero);shutter.echo=frozen.GetComponent<EchoSurface>();frozen.name="Shutter goat";frozen.SetActive(false);
   var trace=Group(root,"Recorded trace");var line=trace.gameObject.AddComponent<LineRenderer>();line.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(R+"/Generated/RewindTrace.mat");line.positionCount=0;line.useWorldSpace=true;RewindPlaytest.StyleTrace(line);c.replay.path=trace.gameObject.AddComponent<EchoPath>();
   var camera=Group(root,"Camera").gameObject.AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=5.625f;camera.clearFlags=CameraClearFlags.SolidColor;camera.gameObject.AddComponent<AudioListener>();c.room.view=c.replay.view=camera;
   PresentationBuilder.Audio(root.gameObject);
   var landscape=root.gameObject.AddComponent<TundraLandscape>();c.flow.landscape=landscape;landscape.flow=c.flow;
   var flash=root.gameObject.AddComponent<CaveExploration>();landscape.photoflash=flash;flash.labReplay=c.replay;flash.startsWithFlash=true;flash.chandeliers=new CaveChandelier[0];flash.fog=new CaveFog[0];
   flash.flashLight=PresentationBuilder.Image(root,"Photoflash glow",AssetDatabase.LoadAssetAtPath<Sprite>(R+"/Art/Cave/AmberGlow.png"),Vector2.zero,new Vector2(24,24),69,Color.clear).GetComponent<SpriteRenderer>();
   c.replay.participants=new RewindParticipant[]{c.flow,landscape};
   landscape.startsWithFilter=true;
   AddAreaFiveTwoMist(root,flash);
   var present=Group(c.scenery,"Present - frozen river");var past=Group(c.scenery,"Past - flowing river");landscape.presentArt=landscape.presentArt.Concat(new[]{present.gameObject}).ToArray();landscape.pastArt=new[]{past.gameObject};
   c.room.roomBounds=new Rect(0,-5.5f,126,26);c.room.start=new Vector2(2,0);c.room.entrance=new Vector2(.5f,0);
   c.flow.exitArea=new Rect(124,13,2,4);c.room.exitX=124;c.room.exitFloor=13;c.room.deathY=-7;c.replay.deathY=-7;
   SnowBank(c,present,past,"Entry bank",0,5,0,-10);
   SnowBank(c,present,past,"River island",21,25,1,-10);
   SnowBank(c,present,past,"Dam approach bank",42,52,6,-10);
   SnowBank(c,present,past,"Far dam bank",72,83,6,-10);
   SnowBank(c,present,past,"Wind tower",90,93,8,-10);
   SnowBank(c,present,past,"Exit bank",119,126,13,-10);
   FrozenRiver(c,past,"Lower river",5,13,-1);
   FrozenRiver(c,past,"Upper river",13,21,0);
   FrozenRiver(c,past,"Island outflow",25,30,0);
   FrozenRiver(c,past,"Rising river",37,42,2);
   landscape.pastOnlyWater=c.waters.ToArray();
   // Past-only stone dam deck, without invented present stepping platforms.
   var deck=MonochromeBlock(c,"Ancient stone dam",new Rect(52,5.65f,20,.35f),true);
   for(int i=0;i<20;i++)Beam(deck.transform,"Stone joint",new Vector2(52+i,5.65f),new Vector2(52+i,6),.025f,new Color(.27f,.27f,.27f),6);
   RefreshEraArt(deck);
   var dam=root.gameObject.AddComponent<EraDam>();landscape.dam=dam;dam.landscape=landscape;
   var plate=Plate(c,"Past dam plate - hold A release B",50.3f,6);plate.eraRestricted=true;plate.activeInPast=true;dam.plate=plate;
   var plateEra=plate.gameObject.AddComponent<ChapterEraGroup>();plateEra.activeInPast=true;plateEra.hideWhenInactive=true;plateEra.artwork=plate.GetComponentsInChildren<SpriteRenderer>();plateEra.CaptureAppearance();c.eras.Add(plateEra);
   dam.counter=DamText(past,"Dam selector state",new Vector2(50.3f,7.15f),"A 1 / B 0",.095f);
   var flows=new System.Collections.Generic.List<GameObject>();var ice=new System.Collections.Generic.List<GameObject>();var solids=new System.Collections.Generic.List<BoxCollider2D>();var labels=new System.Collections.Generic.List<TextMesh>();
   for(int i=0;i<4;i++){
    float x=56+i*4;
    var stream=Group(c.scenery,(i%2==0?"A":"B")+" outlet background stream");
    var bodyArt=PresentationBuilder.Image(stream,"Water behind route",PresentationBuilder.White(),new Vector2(x,.5f),new Vector2(1.5f,11),-10,new Color(.56f,.56f,.56f,.6f));
    // Bands are children of the body so their phase wraps within the water column.
    for(int k=0;k<4;k++){var band=PresentationBuilder.Image(bodyArt.transform,"Moving water band",PresentationBuilder.White(),new Vector2(x,5-k*2.4f),new Vector2(1.4f,.06f),-9,new Color(.86f,.86f,.86f,.7f));}
    flows.Add(stream.gameObject);
    var outletIce=MonochromeBlock(c,(i%2==0?"A":"B")+" frozen outlet",new Rect(x-.75f,-5,1.5f,11),null);ice.Add(outletIce);solids.Add(outletIce.GetComponent<BoxCollider2D>());
    labels.Add(DamText(past,"Panel "+i,new Vector2(x,6.8f),(i%2==0?"A 1":"B 0"),.1f));
    Beam(past,"Outlet frame",new Vector2(x-.45f,5.6f),new Vector2(x+.45f,5.6f),.12f,new Color(.25f,.25f,.25f),7);
   }
   dam.pastFlows=flows.ToArray();dam.presentIce=ice.ToArray();dam.iceSolids=solids.ToArray();dam.panelCounters=labels.ToArray();
   c.replay.participants=new RewindParticipant[]{c.flow,landscape,dam};
   var wall=MonochromeBlock(c,"Past stone wall and camera barrier",new Rect(72,6,1,48),true);landscape.pastCameraWall=wall.GetComponent<BoxCollider2D>();
   for(float y=7;y<30;y+=2)Beam(wall.transform,"Wall courses",new Vector2(72,y),new Vector2(73,y),.045f,new Color(.28f,.28f,.28f),5);RefreshEraArt(wall);
   Checkpoint(c,"Dam approach statue",44.4f,6);Checkpoint(c,"Wind threshold statue",77.6f,6);
   MonochromeBlock(c,"Present ice foothold",new Rect(86,6,1,1),false);
   MonochromeBlock(c,"Present ice block 1",new Rect(95,8.8f,2,1),false);
   MonochromeBlock(c,"Present ice block 2",new Rect(101,9.5f,2.2f,1),false);
   MonochromeBlock(c,"Present ice block 3",new Rect(107,9.8f,1,1),false);
   MonochromeBlock(c,"Present ice block 4",new Rect(113,9.8f,3.2f,1),false);
   landscape.windStartX=92;landscape.pastWindStartX=78;landscape.windEndX=119;
   var tuning=c.room.player.tuning;float yJump=0,vy=tuning.jumpSpeed;int steps=0;
   do{vy=Mathf.Max(-tuning.terminalSpeed,vy-tuning.gravity*RewindPlaytest.StepSeconds);yJump+=vy*RewindPlaytest.StepSeconds;steps++;}while(yJump>0&&steps<200);
   float time=steps*RewindPlaytest.StepSeconds;landscape.windDrift=1/time-tuning.speed;landscape.pastWindDrift=6/time-tuning.speed;
   foreach(bool oldEra in new[]{false,true}){
    var weather=new System.Collections.Generic.List<Transform>();float start=oldEra?78:92;
    for(int i=0;i<36;i++){var flake=PresentationBuilder.Image(oldEra?past:present,oldEra?"Wind carried petals":"Leftward wind snow",PresentationBuilder.White(),new Vector2(start+(i*3.71f)%(119-start),1+(i*2.31f)%19),new Vector2(.2f,.04f),20,oldEra?new Color(.4f,.4f,.4f,.4f):new Color(1,1,1,.55f));weather.Add(flake.transform);}
    if(oldEra)landscape.pastWindStreaks=weather.ToArray();else landscape.windStreaks=weather.ToArray();
   }
   Prefab(c.scenery,R+"/Prefabs/WorldOne/WoodenExitSign.prefab",new Vector2(123,13)).transform.localScale=Vector3.one*.75f;
   c.room.checkpoints=c.checkpoints.ToArray();c.room.checkpoint=new Vector2(44.4f,6);c.flow.eraGroups=c.eras.ToArray();c.flow.waters=c.waters.ToArray();c.flow.plates=c.plates.ToArray();c.replay.spawn=c.room.start;c.replay.bounds=c.room.roomBounds;
   Boundary(c,"Left limit",-.3f);Boundary(c,"Right limit",126.3f);
   player.transform.position=c.room.entrance;c.room.visual.Pose(c.room.entrance,1,0,0,Color.white);camera.backgroundColor=landscape.presentSky;camera.transform.position=new Vector3(10,1,-10);
   c.flow.ApplyEra();EditorSceneManager.SaveScene(scene,AreaFiveTwoPath);
   if(!EditorBuildSettings.scenes.Any(s=>s.path==AreaFiveTwoPath))EditorBuildSettings.scenes=EditorBuildSettings.scenes.Concat(new[]{new EditorBuildSettingsScene(AreaFiveTwoPath,true)}).ToArray();
   AssetDatabase.SaveAssets();Debug.Log("Area 5-2 saved. Wind drift present="+landscape.windDrift+", past="+landscape.pastWindDrift+"; full held-jump time="+time);
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
 }
 // Reuse the established six-second photoflash fog, without rebuilding terrain.
 static void AddAreaFiveTwoMist(Transform root,CaveExploration flash){
  const string name="5-2 Mist zone 6";
  var existing=root.Find(name);
  var mist=existing!=null?existing.gameObject:(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(R+"/Prefabs/Cave/FlashMist.prefab"),root);
  mist.name=name;
  var fog=mist.GetComponent<CaveFog>();
  if(existing==null){
   var source=fog.area;var target=new Rect(92,-5.5f,27,31);
   var scale=new Vector3(target.width/source.width,target.height/source.height,1);
   mist.transform.localScale=scale;
   mist.transform.localPosition=new Vector3(target.x-source.x*scale.x,target.y-source.y*scale.y,0);
   fog.area=target;
  }
  flash.fog=new[]{fog};
  var landscape=root.GetComponent<TundraLandscape>();
  if(!landscape.presentArt.Contains(mist))landscape.presentArt=landscape.presentArt.Concat(new[]{mist}).ToArray();
  mist.SetActive(!landscape.flow.Past);
  EditorUtility.SetDirty(landscape);
  EditorUtility.SetDirty(flash);EditorUtility.SetDirty(fog);
  PrefabUtility.RecordPrefabInstancePropertyModifications(mist.transform);
  PrefabUtility.RecordPrefabInstancePropertyModifications(fog);
 }
 [MenuItem("Tools/One More Time/Update Area 5 Room 2 Mist")]
 public static void UpdateAreaFiveTwoMist(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before saving mist.");
  var scene=SceneManager.GetSceneByPath(AreaFiveTwoPath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save 5-2 edits before updating mist.");
  if(!loaded)scene=EditorSceneManager.OpenScene(AreaFiveTwoPath,OpenSceneMode.Additive);
  try{
   var landscape=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TundraLandscape>(true)).Single();
   AddAreaFiveTwoMist(landscape.transform,landscape.photoflash);
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);}
 }
 [MenuItem("Tools/One More Time/Update Area 5 Room 2 Dam")]
 public static void UpdateAreaFiveTwoDam(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before saving dam.");
  var scene=SceneManager.GetSceneByPath(AreaFiveTwoPath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save 5-2 edits before updating dam.");
  if(!loaded)scene=EditorSceneManager.OpenScene(AreaFiveTwoPath,OpenSceneMode.Additive);
  try{
   var dam=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EraDam>(true)).Single();
   for(int i=0;i<dam.iceSolids.Length;i++){
    var box=dam.iceSolids[i];var t=box.transform;var scale=t.localScale;scale.x*=1.5f/(box.size.x*t.lossyScale.x);t.localScale=scale;
    var stream=dam.pastFlows[i].transform;var body=stream.GetComponentInChildren<SpriteRenderer>(true);
    var streamScale=stream.localScale;streamScale.x*=1.5f/(body.sprite.bounds.size.x*body.transform.lossyScale.x);stream.localScale=streamScale;
   }
   dam.plate.name="Past dam plate - hold A release B";dam.ApplyEra();
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);}
 }
 static void FrozenRiver(BuildContext c,Transform past,string name,float left,float right,float top){
  var water=Water(c,name,left,right,top,-9);water.transform.SetParent(past,true);
  MonochromeBlock(c,name+" frozen surface",new Rect(left,top-1,right-left,1),false);
 }
 static GameObject MonochromeBlock(BuildContext c,string name,Rect rect,bool? past){
  var t=Group(c.terrain,name);t.position=rect.center;t.gameObject.layer=DemoBuilder.GetLayer();t.gameObject.AddComponent<BoxCollider2D>().size=rect.size;
  var color=past==true?new Color(.48f,.48f,.48f):new Color(.76f,.76f,.76f);
  PresentationBuilder.Image(t,"Monochrome block",PresentationBuilder.White(),rect.center,rect.size,2,color);
  PresentationBuilder.Image(t,"Upper facet",PresentationBuilder.White(),new Vector2(rect.center.x,rect.yMax-.07f),new Vector2(rect.width,.14f),3,color*1.18f);
  if(past!=null){var group=t.gameObject.AddComponent<ChapterEraGroup>();group.activeInPast=past.Value;group.hideWhenInactive=true;group.solids=t.GetComponents<Collider2D>();group.artwork=t.GetComponentsInChildren<SpriteRenderer>();group.CaptureAppearance();c.eras.Add(group);}
  return t.gameObject;
 }
 static void RefreshEraArt(GameObject g){var e=g.GetComponent<ChapterEraGroup>();e.artwork=g.GetComponentsInChildren<SpriteRenderer>();e.CaptureAppearance();}
 static TextMesh DamText(Transform parent,string name,Vector2 at,string value,float size){var t=Group(parent,name);t.position=at;var text=t.gameObject.AddComponent<TextMesh>();text.font=PresentationBuilder.Font;text.fontSize=40;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.text=value;text.color=new Color(.2f,.2f,.2f);text.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;text.GetComponent<MeshRenderer>().sortingOrder=12;return text;}
}
}
