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
 const string AreaFivePath=R+"/Scenes/Campaign/Area05_Room01.unity";
 const string SakuraArt="Assets/GoatTerrainModules/Current/Sakura/";
 [MenuItem("Tools/One More Time/Build Area 5 Room 1")]
 public static void BuildAreaFive(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
  var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(AreaFivePath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save edits to 5-1 before rebuilding.");
  if(!loaded)scene=File.Exists(AreaFivePath)?EditorSceneManager.OpenScene(AreaFivePath,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
  SceneManager.SetActiveScene(scene);
  try{
   var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Area 5-1 Managed");if(old!=null)Object.DestroyImmediate(old);
   var root=Group(null,"Area 5-1 Managed");var c=new BuildContext{root=root,terrain=Group(root,"Terrain"),scenery=Group(root,"Landscape")};
   c.room=root.gameObject.AddComponent<MainRoom>();c.room.AutoTick=false;c.room.enabled=false;c.room.showTips=false;c.room.movementTutorial=false;c.room.font=PresentationBuilder.Font;c.room.statueEyes=new SpriteRenderer[0];
   c.replay=root.gameObject.AddComponent<RewindPlaytest>();c.replay.AutoTick=false;c.replay.externalCamera=c.replay.externalHud=true;c.replay.font=c.room.font;c.replay.platforms=new RoomPlatform[0];c.replay.crates=new RewindCrate[0];c.replay.pauseTitle="Tundra / Sakura 5-1";
   c.flow=root.gameObject.AddComponent<ChapterOneRoom>();c.flow.room=c.room;c.flow.replay=c.replay;c.flow.roomNumber=13;c.flow.roomTitle="A Warm Memory";c.flow.nextRoomScene="Area05_Room02";c.flow.filterEnabled=true;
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
   var present=Group(c.scenery,"Present - snow and broken bridge");var past=Group(c.scenery,"Past - warm sakura forest");landscape.presentArt=new[]{present.gameObject};landscape.pastArt=new[]{past.gameObject};
   // One sketch dot is one unit. Heights are relative to the entrance floor.
   c.room.roomBounds=new Rect(0,-13,100,37);c.room.start=new Vector2(3,0);c.room.entrance=new Vector2(.6f,0);
   c.flow.exitArea=new Rect(98,12,2,4);c.room.exitX=98;c.room.exitFloor=12;c.room.deathY=-14.5f;c.replay.deathY=c.room.deathY;
   SnowBank(c,present,past,"Entrance",0,10,0,-16);
   SnowBank(c,present,past,"Buried lens shelf",10,22,-6,-16);
   SnowBank(c,present,past,"First tree bank",47,65,0,-16);
   SnowBank(c,present,past,"Wind checkpoint bank",65,78,8,-16);
   SnowBank(c,present,past,"Exit bank",89,100,12,-16);
   Wood(c,"Small return foothold",10,11.2f,-1.25f);
   var bridge=Bridge(c,"Past bridge - orange layout marking",10,47,0,2);bridge.GetComponent<ChapterEraGroup>().hideWhenInactive=true;
   foreach(var end in new[]{10f,47f}){
    Beam(present,"Broken rope post",new Vector2(end,0),new Vector2(end,1.1f),.15f,new Color(.35f,.38f,.39f));
    for(int i=0;i<3;i++){float direction=end<20?1:-1;var plank=PresentationBuilder.Image(present,"Broken hanging plank",MainRoomArtBuilder.Art("WeatheredWoodPlatform"),new Vector2(end+direction*(.5f+i*.65f),-.25f-i*.55f),new Vector2(.8f,.18f),3,new Color(.5f,.53f,.55f));plank.transform.rotation=Quaternion.Euler(0,0,direction*(25+i*20));}
   }
   SakuraTree(c,present,past,61,0);
   PastDeck(c,"First tree low branch",61,62.2f,2);
   PastDeck(c,"First tree middle branch",60.3f,61.8f,4);
   PastDeck(c,"First tree high branch",62.5f,64,6);
   SakuraTree(c,present,past,74,8);
   PastDeck(c,"Upper tree middle branch",73,75.2f,12);
   PastDeck(c,"Upper tree left branch",71,72.3f,14);
   PastDeck(c,"Upper tree right branch",75,77.3f,14);
   Checkpoint(c,"Wind threshold goat statue",66.4f,8);
   landscape.windStartX=67;
   var snow=new System.Collections.Generic.List<Transform>();
   for(int i=0;i<50;i++){
    var flake=PresentationBuilder.Image(present,"Wind-driven snow",PresentationBuilder.White(),new Vector2(67+(i*7.31f)%33,1+(i*3.17f)%22),new Vector2(.24f,.035f),20,new Color(1,1,1,.48f));snow.Add(flake.transform);
   }
   landscape.windStreaks=snow.ToArray();
   Prefab(c.scenery,R+"/Prefabs/WorldOne/WoodenExitSign.prefab",new Vector2(97,12)).transform.localScale=Vector3.one*.75f;
   // Match the fixed motor's semi-implicit vertical integration for a held, full-speed jump.
   var tuning=c.room.player.tuning;float y=0,vy=tuning.jumpSpeed;int steps=0;
   do{vy=Mathf.Max(-tuning.terminalSpeed,vy-tuning.gravity*RewindPlaytest.StepSeconds);y+=vy*RewindPlaytest.StepSeconds;steps++;}while(y>0&&steps<200);
   landscape.windDrift=9f/(steps*RewindPlaytest.StepSeconds)-tuning.speed;
   landscape.pickup=Group(root,"Buried filter discovery");landscape.pickup.position=new Vector2(20,-6);
   var pile=PresentationBuilder.Image(present,"Snow mound hiding the lens",LowPolyShape(),new Vector2(20,-5.65f),new Vector2(3.8f,1.2f),8,new Color(.94f,.98f,1));
   landscape.glimmer=Group(root,"Tiny glimmer above buried lens");landscape.glimmer.position=new Vector2(20,-5.5f);
   Beam(landscape.glimmer,"Shine vertical",new Vector2(20,-5.75f),new Vector2(20,-5.25f),.055f,new Color(1,1,.72f),12);
   Beam(landscape.glimmer,"Shine cross",new Vector2(19.82f,-5.5f),new Vector2(20.18f,-5.5f),.055f,new Color(1,1,.72f),12);
   landscape.lensItem=Group(root,"Discovered Past Lens item");landscape.lensItem.position=new Vector2(20,-5);
   PresentationBuilder.Image(landscape.lensItem,"Past Lens",AbilityArt.Sprite(AbilityArt.PastLens),landscape.lensItem.position,Vector2.one*AbilityArt.PickupWorldSize,15,Color.white);landscape.lensItem.gameObject.SetActive(false);
   c.room.checkpoints=c.checkpoints.ToArray();c.room.checkpoint=new Vector2(66.4f,8);c.flow.eraGroups=c.eras.ToArray();c.replay.spawn=c.room.start;c.replay.bounds=c.room.roomBounds;
   Boundary(c,"Left limit",-.3f);Boundary(c,"Right limit",100.3f);
   player.transform.position=c.room.entrance;c.room.visual.Pose(c.room.entrance,1,0,0,Color.white);camera.backgroundColor=landscape.presentSky;camera.transform.position=new Vector3(10,1,-10);
   c.flow.ApplyEra();EditorSceneManager.SaveScene(scene,AreaFivePath);
   if(!EditorBuildSettings.scenes.Any(s=>s.path==AreaFivePath))EditorBuildSettings.scenes=EditorBuildSettings.scenes.Concat(new[]{new EditorBuildSettingsScene(AreaFivePath,true)}).ToArray();
   AssetDatabase.SaveAssets();Debug.Log("Area 5-1 saved. Wind drift: "+landscape.windDrift+"; full held-jump time: "+steps*RewindPlaytest.StepSeconds+"; target rightward range: 9 units. Final gap retains 11-unit drawn spacing.");
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
 }
 static void SnowBank(BuildContext c,Transform present,Transform past,string name,float left,float right,float top,float bottom){
  var block=Group(c.terrain,name);block.position=new Vector2((left+right)/2,(top+bottom)/2);block.gameObject.layer=DemoBuilder.GetLayer();block.gameObject.AddComponent<BoxCollider2D>().size=new Vector2(right-left,top-bottom);
  foreach(bool old in new[]{false,true}){
   var parent=old?past:present;string folder=SakuraArt+(old?"Spring":"Snow")+"/PNG/";string prefix=old?"Grass":"Snow";
   Tiled(parent,name+" fill",folder+prefix+"Fill.png",new Vector2((left+right)/2,(bottom+top-1)/2),new Vector2(right-left,top-bottom-1));
   Tiled(parent,name+" left",folder+prefix+"Left.png",new Vector2(left+.5f,top-.5f),Vector2.one);
   Tiled(parent,name+" middle",folder+prefix+"Middle.png",new Vector2((left+right)/2,top-.5f),new Vector2(right-left-2,1));
   Tiled(parent,name+" right",folder+prefix+"Right.png",new Vector2(right-.5f,top-.5f),Vector2.one);
  }
 }
 static void Tiled(Transform parent,string name,string path,Vector2 at,Vector2 size){var g=Group(parent,name);g.position=at;var sr=g.gameObject.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sr.sprite==null)throw new InvalidOperationException(path);sr.drawMode=SpriteDrawMode.Tiled;sr.size=size;sr.sortingOrder=0;}
 static void PastDeck(BuildContext c,string name,float left,float right,float y){var g=Wood(c,name,left,right,y);var group=g.AddComponent<ChapterEraGroup>();group.activeInPast=true;group.hideWhenInactive=true;group.solids=g.GetComponents<Collider2D>();group.artwork=g.GetComponentsInChildren<SpriteRenderer>();group.CaptureAppearance();c.eras.Add(group);}
 static void Beam(Transform parent,string name,Vector2 a,Vector2 b,float width,Color color,int order=-4){var delta=b-a;var g=PresentationBuilder.Image(parent,name,PresentationBuilder.White(),(a+b)/2,new Vector2(delta.magnitude,width),order,color);g.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);}
 static Sprite LowPolyShape(){
  string path=R+"/Generated/AreaFiveLowPolyShape.asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite!=null)return sprite;
  var texture=PresentationBuilder.White().texture;sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.one*.5f,texture.width);
  sprite.OverrideGeometry(new[]{new Vector2(-.5f,-.25f),new Vector2(-.35f,.25f),new Vector2(-.05f,.5f),new Vector2(.3f,.38f),new Vector2(.5f,.05f),new Vector2(.35f,-.4f),new Vector2(-.2f,-.5f)},new ushort[]{0,1,2,0,2,3,0,3,4,0,4,5,0,5,6});AssetDatabase.CreateAsset(sprite,path);return sprite;
 }
 static void SakuraTree(BuildContext c,Transform present,Transform past,float x,float y){
  foreach(bool old in new[]{false,true}){
   var parent=Group(old?past:present,old?"Low-poly sakura tree":"Bare frozen tree");Color bark=old?new Color(.33f,.19f,.23f):new Color(.38f,.46f,.53f);
   var a=new Vector2(x,y);var b=a+new Vector2(.45f,1.5f);var d=a+new Vector2(-.65f,3.5f);var e=a+new Vector2(-.85f,5.7f);
   Beam(parent,"Trunk base",a,b,.65f,bark);Beam(parent,"Bent trunk",b,d,.55f,bark);Beam(parent,"Upper trunk",d,e,.32f,bark);
   Beam(parent,"Left bough",d,a+new Vector2(-2.5f,6),.24f,bark);Beam(parent,"Right bough",d,a+new Vector2(2.6f,6.3f),.25f,bark);
   if(old){for(int i=0;i<4;i++){var at=a+new Vector2(-2.1f+i*1.45f,5.9f+(i%2)*.75f);PresentationBuilder.Image(parent,"Faceted sakura blossom canopy",LowPolyShape(),at,new Vector2(4.3f,3),-7-i,new Color(.91f+i*.018f,.47f+i*.07f,.64f+i*.045f));}}
  }
 }
}
}
