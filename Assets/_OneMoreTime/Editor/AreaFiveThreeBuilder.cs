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
 const string AreaFiveThreePath=R+"/Scenes/Campaign/Area05_Room03.unity";
 [MenuItem("Tools/One More Time/Build Area 5 Room 3")]
 public static void BuildAreaFiveThree(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
  var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(AreaFiveThreePath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save 5-3 edits before rebuilding.");
  if(!loaded)scene=File.Exists(AreaFiveThreePath)?EditorSceneManager.OpenScene(AreaFiveThreePath,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
  SceneManager.SetActiveScene(scene);
  try{
   var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Area 5-3 Managed");if(old!=null)Object.DestroyImmediate(old);
   var root=Group(null,"Area 5-3 Managed");var c=new BuildContext{root=root,terrain=Group(root,"Terrain"),scenery=Group(root,"Landscape")};
   c.room=root.gameObject.AddComponent<MainRoom>();c.room.AutoTick=false;c.room.enabled=false;c.room.showTips=false;c.room.movementTutorial=false;c.room.font=PresentationBuilder.Font;c.room.statueEyes=new SpriteRenderer[0];
   c.replay=root.gameObject.AddComponent<RewindPlaytest>();c.replay.AutoTick=false;c.replay.externalCamera=c.replay.externalHud=true;c.replay.font=c.room.font;c.replay.platforms=new RoomPlatform[0];c.replay.crates=new RewindCrate[0];c.replay.pauseTitle="Tundra / Sakura 5-3";
   c.flow=root.gameObject.AddComponent<ChapterOneRoom>();c.flow.room=c.room;c.flow.replay=c.replay;c.flow.roomNumber=15;c.flow.roomTitle="The Windward Ascent";c.flow.nextRoomScene="";c.flow.filterEnabled=true;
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
   landscape.startsWithFilter=true;landscape.windStartX=landscape.pastWindStartX=10000;
   var climb=root.gameObject.AddComponent<TundraClimb>();climb.landscape=landscape;landscape.climb=climb;
   var present=Group(c.scenery,"Present tundra");var past=Group(c.scenery,"Past sakura");landscape.presentArt=new[]{present.gameObject};landscape.pastArt=new[]{past.gameObject};
   c.room.roomBounds=new Rect(0,-1,94,80);c.room.start=new Vector2(2,2.5f);c.room.entrance=new Vector2(.3f,2.5f);
   c.room.deathY=-2;c.replay.deathY=-2;
   // The final departure is controlled by the summit cloud trigger.
   c.flow.exitArea=new Rect(10000,10000,1,1);c.room.exitX=10000;c.room.exitFloor=73;
   SnowBank(c,present,past,"Entry bank",0,8.7f,2.5f,-3);
   SnowBank(c,present,past,"Updraft tower",26.5f,31.5f,8.5f,-3);
   SnowBank(c,present,past,"First checkpoint bank",45.5f,54.3f,11.4f,-3);
   SnowBank(c,present,past,"Mist refuge",65.2f,68.2f,16.4f,-3);
   // Right-hand terrain follows the stepped contour without filling the route below it.
   float[] heights={-3,22.5f,32.3f,33.3f,35.3f,39.3f,40.3f,44.3f,46.3f,47.4f,48.4f,50.2f,52.1f,53.1f,57.3f,66,73,75};
   float[] edges={86.2f,86.2f,85,83,81,79,76,70,67,64,62.5f,61.2f,57.4f,54.1f,53.2f,52.2f,53.2f};
   for(int i=0;i<edges.Length-1;i++)MonochromeBlock(c,"Cliff contour "+i,new Rect(edges[i],heights[i],94-edges[i],heights[i+1]-heights[i]),null);
   var firstPlate=Plate(c,"Hold to move first platform right",7.2f,2.5f);
   var first=Mover(c,"Four second approach platform",11.6f,2.5f,2.2f,new Vector2(14,0),firstPlate);first.returnWhenReleased=true;first.speed=14/4f;
   MonochromeBlock(c,"Tall present ice wall",new Rect(20.6f,-30,1,41.4f),false);
   Wood(c,"Updraft landing",22,26.5f,7);
   Wood(c,"Tower side upper step",31.5f,32.5f,6.5f);Wood(c,"Tower side lower step",31.5f,33.5f,3.5f);
   var mushrooms=new System.Collections.Generic.List<CaveMushroom>();
   foreach(float x in new[]{37.4f,42.3f}){
    var g=Prefab(c.terrain,R+"/Prefabs/Cave/FluorescentMushroom.prefab",new Vector2(x,3));g.name="Seven unit bounce mushroom";
    var mushroom=g.GetComponent<CaveMushroom>();mushroom.launchVelocity=new Vector2(0,LaunchForHeight(c.room.player.tuning.gravity,7));mushrooms.Add(mushroom);
   }
   climb.mushrooms=mushrooms.ToArray();
   Checkpoint(c,"Mist entrance statue",48,11.4f);
   MonochromeBlock(c,"Mist ice 1",new Rect(55.8f,11.9f,6,1.6f),false);
   MonochromeBlock(c,"Mist ice 2",new Rect(69.2f,17.8f,2,1.6f),false);
   MonochromeBlock(c,"Mist ice 3",new Rect(76.9f,15,2.4f,1.6f),false);
   var mist=Prefab(root,R+"/Prefabs/Cave/FlashMist.prefab",Vector2.zero);mist.name="Present mist with circular refuge";
   var fog=mist.GetComponent<CaveFog>();var fogSource=fog.area;var fogTarget=new Rect(54.3f,3.5f,26,17);
   var fogScale=new Vector3(fogTarget.width/fogSource.width,fogTarget.height/fogSource.height,1);mist.transform.localScale=fogScale;mist.transform.position=new Vector3(fogTarget.x-fogSource.x*fogScale.x,fogTarget.y-fogSource.y*fogScale.y,0);fog.area=fogTarget;
   var pocket=mist.AddComponent<MistClearPocket>();pocket.center=new Vector2(66.7f,17.5f);pocket.radius=3.2f;
   flash.fog=new[]{fog};landscape.presentArt=new[]{present.gameObject,mist};
   Wood(c,"Lower shuttle plate shelf",84.5f,86.2f,22.5f);
   var plate6=Plate(c,"Hold vertical shuttle",85.4f,22.5f);
   var mover6=Mover(c,"Five second vertical shuttle",83,25.2f,2.4f,new Vector2(0,6.2f),plate6);mover6.cycleSeconds=5;
   Wood(c,"Second checkpoint shelf",81,83,33.4f);Checkpoint(c,"Lower downwind statue",82.2f,33.4f);
   Wood(c,"Middle step",75,76.4f,36.2f);
   IceStep(c,"Lower downwind ice",78.6f,33.7f,1);
   Wood(c,"Diagonal shuttle plate shelf",74,76,41.2f);
   var plate7=Plate(c,"Hold diagonal shuttle",75.4f,41.2f);
   var mover7=Mover(c,"Four second diagonal shuttle",71.2f,40.3f,1.8f,new Vector2(-8.4f,4.6f),plate7);mover7.cycleSeconds=4;
   Wood(c,"Waterfall valve shelf",61.25f,62.45f,45.8f);
   var valve=Plate(c,"Waterfall shutoff - hold",61.85f,45.8f);climb.waterfallPlate=valve;
   climb.waterfall=Fall(c,"Past controlled waterfall",61,34.2f,3,12.9f);
   EraArt(c,climb.waterfall,true,false);
   climb.waterfallIce=MonochromeBlock(c,"Present frozen waterfall",new Rect(61,34.2f,3,12.9f),false);
   climb.waterfallIce.GetComponent<ChapterEraGroup>().solids=new Collider2D[0]; // Dynamic embedding is checked by TundraClimb.
   mover7.movementBlocker=climb.waterfallIce.GetComponent<BoxCollider2D>();
   IceStep(c,"Upper downwind ice 2",61.3f,45.8f,1.1f);
   InstallSpillway(c.terrain,climb);
   Wood(c,"Half-height wind checkpoint shelf",61.2f,62.7f,48.2f);Checkpoint(c,"Half-height wind statue",61.8f,48.2f);
   Wood(c,"Half-height upper step",58.2f,61.2f,50.2f);
   IceStep(c,"Half-height ice wide",53.2f,49.1f,3.2f);IceStep(c,"Half-height ice narrow",51.7f,49.8f,1);
   Wood(c,"Era climb checkpoint shelf",50.2f,54.2f,54.1f);Checkpoint(c,"Era climb statue",53.5f,54.1f);
   EraArt(c,Wood(c,"Past ledge 1",51.2f,53.4f,58.3f),true,true);
   IceDeck(c,"Present ledge 1",52.2f,60.8f,1.2f);
   EraArt(c,Wood(c,"Past ledge 2",50.2f,53.4f,65.8f),true,true);
   IceDeck(c,"Present ledge 2",51.4f,69.8f,1);
   Wood(c,"Upper-half continuation shelf",47.4f,52.4f,73);Checkpoint(c,"Lower-half final statue",51,73);
   climb.deathAreas=new[]{new Rect(8.7f,-2,17.8f,2.1f),new Rect(31.5f,-2,14,2.1f),new Rect(54.3f,2,10.9f,1.5f),new Rect(68.2f,2,12.1f,1.5f)};
   var tuning=c.room.player.tuning;
   climb.upwardGravity=GravityForHeight(tuning.jumpSpeed,tuning.gravity,5);
   climb.downOneGravity=GravityForHeight(tuning.jumpSpeed,tuning.gravity,1.6f);
   climb.downHalfGravity=GravityForHeight(tuning.jumpSpeed,tuning.gravity,.8f);
   float airtime=JumpTime(tuning.jumpSpeed,tuning.gravity);climb.leftDrift=3/airtime-tuning.speed;
   // Subtle region cues. They are scenery, not physical borders.
   WindMark(c,past,new Rect(22,0,5,7),Vector2.up);
   WindMark(c,present,new Rect(54.3f,11.4f,26,9),Vector2.left);
   WindMark(c,present,climb.downOne,Vector2.down);WindMark(c,present,climb.downHalf,Vector2.down);
   BuildFiveThreeUpper(c,landscape,climb);
   c.room.checkpoints=c.checkpoints.ToArray();c.room.checkpoint=c.room.start;c.flow.eraGroups=c.eras.ToArray();c.flow.waters=c.waters.ToArray();c.flow.plates=c.plates.ToArray();
   c.replay.platforms=c.movers.ToArray();c.replay.participants=new RewindParticipant[]{c.flow,landscape,climb};c.replay.spawn=c.room.start;c.replay.bounds=c.room.roomBounds;
   Boundary(c,"Left limit",-.3f);Boundary(c,"Right limit",c.room.roomBounds.xMax+.3f);
   player.transform.position=c.room.entrance;c.room.visual.Pose(c.room.entrance,1,0,0,Color.white);camera.backgroundColor=landscape.presentSky;camera.transform.position=new Vector3(10,6,-10);
   AddMountainInterior(landscape);c.flow.ApplyEra();EditorSceneManager.SaveScene(scene,AreaFiveThreePath);
   if(!EditorBuildSettings.scenes.Any(s=>s.path==AreaFiveThreePath))EditorBuildSettings.scenes=EditorBuildSettings.scenes.Concat(new[]{new EditorBuildSettingsScene(AreaFiveThreePath,true)}).ToArray();
   BuildSakuraSummitEnding();AssetDatabase.SaveAssets();Debug.Log("5-3 full route and summit ending saved.");
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
 }
 static void InstallSpillway(Transform terrain,TundraClimb climb){
  var old=terrain.Find("Valve spillway");
  if(old!=null)Object.DestroyImmediate(old.gameObject);
  terrain.Find("Four second diagonal shuttle").GetComponent<RoomPlatform>().travel=new Vector2(-8.4f,4.6f);
  var holder=Group(terrain,"Valve spillway");
  var valve=climb.waterfallPlate;
  valve.eraRestricted=true;valve.activeInPast=true;valve.graphic.enabled=false;
  climb.spillwayLanding=terrain.Find("Upper downwind ice 2").GetComponent<BoxCollider2D>();
  // The stream falls through a break in the ridge. Its old stone bed survives only in the past.
  var shelf=terrain.Find("Waterfall valve shelf");
  ResizeDeck(shelf,61.85f,45.8f,1.2f);
  valve.transform.position=new Vector2(61.85f,45.8f);
  valve.graphic.enabled=true;
  var source=Group(holder,"Past stream bed");
  Rock(source,61,64);
  Rock(holder,0,61);
  var land=climb.landscape;
  var pastObjects=new[]{source.gameObject,shelf.gameObject,valve.gameObject};
  land.pastArt=land.pastArt.Where(g=>g!=null).Union(pastObjects).ToArray();
  foreach(var obj in pastObjects)obj.SetActive(false);
  climb.waterfall.transform.position=new Vector2(61,34.2f);
  DressSpring(source,climb.waterfall);
  ResizeIce(climb.waterfallIce.transform,new Rect(61,34.2f,3,14));
  climb.valveLamp=Lamp(source,new Vector2(61.85f,45.48f),"Valve indicator");
  void Rock(Transform parent,float left,float right){
   var ridge=Group(parent,"Stream ledge");
   ridge.position=new Vector2((left+right)/2,47.65f);
   ridge.gameObject.layer=DemoBuilder.GetLayer();
   ridge.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(right-left,1.1f);
   for(float x=left;x<right;x+=16){
    float width=Mathf.Min(16,right-x);
    Tiled(ridge,"Rock",SakuraArt+"Spring/PNG/GrassFill.png",new Vector2(x+width/2,47.65f),new Vector2(width,1.1f));
   }
  }
  SpriteRenderer Lamp(Transform parent,Vector2 at,string name){
   var ring=PresentationBuilder.Image(parent,name,PresentationBuilder.White(),at,Vector2.one*.34f,7,new Color(.13f,.21f,.29f));
   ring.transform.rotation=Quaternion.Euler(0,0,45);
   var lens=PresentationBuilder.Image(parent,"Signal",PresentationBuilder.White(),at,Vector2.one*.23f,8,new Color(1,.64f,.16f));
   lens.transform.rotation=ring.transform.rotation;return lens.GetComponent<SpriteRenderer>();
  }
 }
 static void DressSpring(Transform source,GameObject curtain){
  // The stone mouth remains visible in the past even when the valve cuts the flow.
  var old=source.Find("Rock spring");
  if(old!=null)Object.DestroyImmediate(old.gameObject);
  var spring=Group(source,"Rock spring");
  var white=PresentationBuilder.White();
  PresentationBuilder.Image(spring,"Wet stone",white,new Vector2(62.5f,47.41f),new Vector2(3.26f,.64f),1,new Color(.17f,.22f,.29f));
  PresentationBuilder.Image(spring,"Spring hollow",white,new Vector2(62.5f,47.45f),new Vector2(2.86f,.67f),1,new Color(.09f,.15f,.21f));
  Stone("RockOverhang",60.64f,48.19f,1.62f);
  Stone("WetStoneStack",64.22f,47.05f,1.66f);
  Stone("HangingVine",60.74f,47.88f,.63f);
  Stone("HangingVine",64.02f,47.55f,.46f);
  void Stone(string name,float x,float y,float width){
   var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ForestExpansionBuilder.Generated+"/"+name+".asset");
   var size=(Vector2)sprite.bounds.size*(width/sprite.bounds.size.x);
   PresentationBuilder.Image(spring,name,sprite,new Vector2(x,y),size,3,new Color(.81f,.9f,.96f));
  }
  var fall=curtain.GetComponentInChildren<WaterFeature>(true);
  // Overlap the stream bed by the transparent margin of the animated crest.
  fall.size=new Vector2(3,13.62f);
  fall.sortingOrder=2;
  fall.fallFade=3.8f;
  fall.Refresh();
  curtain.GetComponent<ChapterEraGroup>().CaptureAppearance();
  if(PrefabUtility.IsPartOfPrefabInstance(fall)){
   PrefabUtility.RecordPrefabInstancePropertyModifications(fall);
   PrefabUtility.RecordPrefabInstancePropertyModifications(fall.GetComponent<SpriteRenderer>());
  }
 }
 public static void PatchSpillway(){
  var scene=EditorSceneManager.OpenScene(AreaFiveThreePath,OpenSceneMode.Additive);
  try{
   var climb=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TundraClimb>(true)).Single();
   InstallSpillway(climb.transform.Find("Terrain"),climb);
   EditorSceneManager.MarkSceneDirty(scene);
   if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save spillway");
  }finally{EditorSceneManager.CloseScene(scene,true);}
 }
 static void IceStep(BuildContext c,string name,float left,float top,float width){MonochromeBlock(c,name,new Rect(left,top-.8f,width,.8f),false);}
 static void EraArt(BuildContext c,GameObject g,bool past,bool collidable){
  var era=g.GetComponent<ChapterEraGroup>();if(era==null)era=g.AddComponent<ChapterEraGroup>();era.activeInPast=past;era.hideWhenInactive=true;
  era.artwork=g.GetComponentsInChildren<SpriteRenderer>(true);era.solids=collidable?g.GetComponentsInChildren<Collider2D>(true):new Collider2D[0];era.CaptureAppearance();c.eras.Add(era);
 }
 static float Apex(float speed,float gravity){float y=0,max=0;for(int i=0;i<1000&&speed>0;i++){speed-=gravity*.02f;y+=speed*.02f;max=Mathf.Max(max,y);}return max;}
 static float LaunchForHeight(float gravity,float height){float lo=0,hi=100;for(int i=0;i<32;i++){float mid=(lo+hi)/2;if(Apex(mid,gravity)<height)lo=mid;else hi=mid;}return (lo+hi)/2;}
 static float GravityForHeight(float speed,float gravity,float height){float lo=.05f,hi=30;for(int i=0;i<32;i++){float mid=(lo+hi)/2;if(Apex(speed,gravity*mid)>height)lo=mid;else hi=mid;}return (lo+hi)/2;}
 static float JumpTime(float speed,float gravity){float y=0;int n=0;do{speed-=gravity*.02f;y+=speed*.02f;n++;}while(y>0&&n<1000);return n*.02f;}
 static void WindMark(BuildContext c,Transform parent,Rect rect,Vector2 direction){for(int i=0;i<16;i++){Vector2 pos=rect.min+new Vector2((i*.371f)%1*rect.width,(i*.619f)%1*rect.height);Beam(parent,"Wind direction streak",pos,pos+direction*.4f,.025f,new Color(.8f,.85f,.9f,.28f),15);}}
}
}
