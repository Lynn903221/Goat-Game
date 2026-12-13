using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace OneMoreTime.EditorTools {
public static class DebugStructureBuilder {
 const string R="Assets/_OneMoreTime";
 [MenuItem("Tools/One More Time/Build structured debug rooms")]
 public static void Build(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
  if(Application.isBatchMode)EditorSceneManager.OpenScene(R+"/Scenes/MainMenu.unity",OpenSceneMode.Single);
  var previous=SceneManager.GetActiveScene();
  foreach(int tier in new[]{1,2,3,4,5}){
   string path=R+"/Scenes/Debug_Ability"+tier+".unity";
   var scene=EditorSceneManager.OpenScene(R+"/Scenes/Debug_Rewind.unity",OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);
   var replay=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<RewindPlaytest>(true)).Single();
   replay.AutoTick=false;replay.externalHud=true;replay.pauseTitle=GameStructure.Abilities[tier-1]+" practice";
   var root=replay.gameObject;var room=root.AddComponent<MainRoom>();room.enabled=false;room.AutoTick=false;room.statueEyes=new SpriteRenderer[0];room.player=replay.player;room.visual=replay.visual;room.view=replay.view;room.font=replay.font;room.entrance=room.start=replay.spawn;room.roomBounds=replay.bounds;room.deathY=replay.deathY;
   var shutter=root.AddComponent<ShutterAbility>();room.shutter=shutter;shutter.room=room;shutter.unlockedOnEntry=true;
   var ghost=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(R+"/Prefabs/FreezeEcho.prefab"),scene);ghost.transform.SetParent(root.transform);ghost.name="Independent shutter copy";shutter.echo=ghost.GetComponent<EchoSurface>();ghost.SetActive(false);
   var lab=root.AddComponent<AbilityLab>();lab.tier=tier;lab.replay=replay;lab.shutter=shutter;
   if(tier>=4){
    var flash=root.AddComponent<CaveExploration>();lab.photoflash=flash;flash.labReplay=replay;flash.startsWithFlash=true;flash.chandeliers=new CaveChandelier[0];
    var mist=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(R+"/Prefabs/Cave/FlashMist.prefab"),scene);mist.transform.SetParent(root.transform);
    var fog=mist.GetComponent<CaveFog>();var area=new Rect(9,0,12,7);var delta=area.center-fog.area.center;mist.transform.position+=(Vector3)delta;fog.area=new Rect(fog.area.position+delta,fog.area.size);flash.fog=new[]{fog};
    var glow=PresentationBuilder.Image(root.transform,"Photoflash illumination",AssetDatabase.LoadAssetAtPath<Sprite>(R+"/Art/Cave/AmberGlow.png"),replay.spawn,new Vector2(24,24),69,Color.clear);flash.flashLight=glow.GetComponent<SpriteRenderer>();
   }
   var groups=new System.Collections.Generic.List<ChapterEraGroup>();
   if(tier==5){
    foreach(var data in new[]{new Vector3(13,2,0),new Vector3(18,4,1)}){
     var deck=new GameObject(data.z==1?"Past bridge":"Present bridge");deck.layer=DemoBuilder.GetLayer();deck.transform.SetParent(root.transform);deck.transform.position=new Vector2(data.x,data.y);
     var solid=deck.AddComponent<BoxCollider2D>();solid.size=new Vector2(3,.2f);deck.AddComponent<OneWayPlatform>();
     MainRoomArtBuilder.Wood(deck.transform,new Rect(data.x-1.5f,data.y-.1f,3,.2f));
     var group=deck.AddComponent<ChapterEraGroup>();group.activeInPast=data.z==1;group.solids=new Collider2D[]{solid};group.artwork=deck.GetComponentsInChildren<SpriteRenderer>();group.CaptureAppearance();groups.Add(group);
    }
   }
   lab.eras=groups.ToArray();EditorSceneManager.SaveScene(scene,path);EditorSceneManager.CloseScene(scene,true);Register(path);
  }
  BuildGallery();
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);
 }
 [MenuItem("Tools/One More Time/Rebuild campaign asset gallery")]
 public static void BuildGallery(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
  if(Application.isBatchMode)EditorSceneManager.OpenScene(R+"/Scenes/MainMenu.unity",OpenSceneMode.Single);
  var previous=SceneManager.GetActiveScene();
  var gallery=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(gallery);
  var galleryRoot=new GameObject("Asset exhibition");var space=galleryRoot.AddComponent<AssetFreeSpace>();space.font=PresentationBuilder.Font;
  var camera=new GameObject("Gallery camera");space.view=camera.AddComponent<Camera>();space.view.orthographic=true;space.view.backgroundColor=new Color(.12f,.18f,.2f);space.view.clearFlags=CameraClearFlags.SolidColor;camera.AddComponent<AudioListener>();
  var goat=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(R+"/Prefabs/Player.prefab"),gallery);space.player=goat.GetComponent<PlayerMotor2D>();space.visual=goat.GetComponentInChildren<PlayerVisual>();space.player.tuning=AssetDatabase.LoadAssetAtPath<PlayerTuning>(R+"/Config/MainRoomPlayerTuning.asset");space.player.worldMask=1<<DemoBuilder.GetLayer();
  int index=0;
  var paths=AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")&&!p.StartsWith("Assets/Artifacts/")&&!p.StartsWith(R+"/Generated/Gallery/")&&!AssetDatabase.IsValidFolder(p)).OrderBy(p=>p).ToArray();
  space.inventory=paths;space.flySpeed=24;
  space.sectionNames=new[]{"General","Area 1","Area 2","Area 3","Area 4","Area 5","Others"};
  space.sectionPositions=new Vector2[7];
  var dependencies=new System.Collections.Generic.HashSet<string>[5];
  for(int part=0;part<5;part++){
   var scenes=GameStructure.RoomScenes.Skip(part*3).Take(3).Select(GameStructure.ScenePath).ToArray();
   if(part==4)scenes=scenes.Append(GameStructure.ScenePath("Area05_SummitEnding")).ToArray();
   dependencies[part]=new System.Collections.Generic.HashSet<string>(scenes.Length>0?AssetDatabase.GetDependencies(scenes,true):new string[0]);
  }
  float top=0;
  for(int part=0;part<7;part++){
   var section=new GameObject(space.sectionNames[part]);section.transform.SetParent(galleryRoot.transform);
   space.sectionPositions[part]=new Vector2(0,top);int local=0;
   Label(section.transform,part>=1&&part<=5?space.sectionNames[part]+" - "+new[]{"Forest","Waterfall","Cavern","Mansion","Tundra / Sakura"}[part-1]:space.sectionNames[part],new Vector2(6,top+4),.16f);
   foreach(string path in paths){
    if(!(path.EndsWith(".png",StringComparison.OrdinalIgnoreCase)||path.EndsWith(".jpg",StringComparison.OrdinalIgnoreCase)||path.EndsWith(".asset")))continue;
    int category=GalleryCategory(path);
    bool belongs=category>=0?part==category:part>=1&&part<=5?dependencies[part-1].Contains(path):part==6&&!dependencies.Any(d=>d.Contains(path));
    if(!belongs)continue;
    var assets=AssetDatabase.LoadAllAssetsAtPath(path);var sprites=assets.OfType<Sprite>().ToArray();
    if(sprites.Length>0){foreach(var sprite in sprites)Exhibit(section.transform,sprite,null,path+" / "+sprite.name,local++,top);}
    else{var texture=assets.OfType<Texture2D>().FirstOrDefault();if(texture!=null)Exhibit(section.transform,null,texture,path,local++,top);}
   }
   if(local==0)Label(section.transform,"No campaign assets yet",new Vector2(6,top+2),.08f);
   int rows=Mathf.Max(1,Mathf.CeilToInt(local/12f));
   for(int row=0;row<rows;row++){
    float y=top-row*4.5f-1;
    var floor=new GameObject("Exhibition walkway "+row);floor.transform.SetParent(section.transform);floor.layer=DemoBuilder.GetLayer();floor.transform.position=new Vector2(19,y);floor.AddComponent<BoxCollider2D>().size=new Vector2(46,.3f);
    MainRoomArtBuilder.Wood(floor.transform,new Rect(-4,y-.15f,46,.3f));
   }
   index+=local;top-=rows*4.5f+8;
  }
  string galleryPath=R+"/Scenes/Debug_AssetSpace.unity";EditorSceneManager.SaveScene(gallery,galleryPath);EditorSceneManager.CloseScene(gallery,true);Register(galleryPath);
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);AssetDatabase.SaveAssets();Debug.Log("Structured debug created; visual exhibits: "+index+"; asset inventory: "+paths.Length);
 }
 // Explicit pack families also cover new art not yet referenced by campaign scenes.
 static int GalleryCategory(string path){
  string p=path.ToLowerInvariant();
  if(p.Contains("/goat/")||p.Contains("/ui/")||p.Contains("/abilityart/")||p.Contains("stonegoat")||p.Contains("goatdrowning")||p.Contains("goatportrait")||p.Contains("statue")||p.Contains("revive")||p.Contains("checkpoint"))return 0;
  if(p.StartsWith("assets/area01artpreview/"))return 1;
  if(p.StartsWith("assets/area02artpreview/")||p.Contains("/02_waterfall/"))return 2;
  if(p.StartsWith("assets/area03artpreview/")||p.Contains("/03_cave/"))return 3;
  if(p.Contains("/04_manor/"))return 4;
  if(p.StartsWith("assets/goatterrainmodules/")){
   if(p.Contains("/historical/"))return 6;
   if(p.Contains("/waterfall/")||p.Contains("/curvedwaterfall/"))return 2;
   if(p.Contains("/cave/"))return 3;
   if(p.Contains("/manor/"))return 4;
   if(p.Contains("/sakura/"))return 5;
   return 6; // Summit variants have no assigned campaign yet.
  }
  return -1;
 }
 static void Exhibit(Transform parent,Sprite sprite,Texture2D texture,string name,int index,float top){
  var position=new Vector2(index%12*3.5f,top+1-index/12*4.5f);var go=new GameObject(name);go.transform.SetParent(parent);go.transform.position=position;
  var sr=go.AddComponent<SpriteRenderer>();
  // Unsliced images use their imported texture through a saved sprite asset.
  if(sprite==null){string folder=R+"/Generated/Gallery";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder(R+"/Generated","Gallery");string path=folder+"/Texture"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(texture))+".asset";sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite==null){sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.one*.5f,100);AssetDatabase.CreateAsset(sprite,path);}}
  sr.sprite=sprite;float size=Mathf.Max(sprite.bounds.size.x,sprite.bounds.size.y);go.transform.localScale=Vector3.one*(size>0?2/size:1);
  string caption=System.IO.Path.GetFileName(name);
  if(caption.Length>26)caption=caption.Substring(0,23)+"...";
  Label(parent,caption,position+Vector2.down*1.25f,.045f);
 }
 static void Label(Transform parent,string caption,Vector2 position,float size){
  var label=new GameObject("Label");label.transform.SetParent(parent);label.transform.position=position;var text=label.AddComponent<TextMesh>();text.font=PresentationBuilder.Font;text.fontSize=28;text.characterSize=size;text.anchor=TextAnchor.UpperCenter;text.text=caption;text.GetComponent<MeshRenderer>().sharedMaterial=PresentationBuilder.Font.material;
 }
 static void Register(string path){EditorBuildSettings.scenes=EditorBuildSettings.scenes.Where(s=>s.path!=path).Concat(new[]{new EditorBuildSettingsScene(path,true)}).ToArray();}
}
}
