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
  var gallery=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(gallery);
  var galleryRoot=new GameObject("Asset exhibition");var space=galleryRoot.AddComponent<AssetFreeSpace>();space.font=PresentationBuilder.Font;
  var camera=new GameObject("Gallery camera");space.view=camera.AddComponent<Camera>();space.view.orthographic=true;space.view.backgroundColor=new Color(.12f,.18f,.2f);space.view.clearFlags=CameraClearFlags.SolidColor;camera.AddComponent<AudioListener>();
  var goat=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(R+"/Prefabs/Player.prefab"),gallery);space.player=goat.GetComponent<PlayerMotor2D>();space.visual=goat.GetComponentInChildren<PlayerVisual>();space.player.tuning=AssetDatabase.LoadAssetAtPath<PlayerTuning>(R+"/Config/MainRoomPlayerTuning.asset");space.player.worldMask=1<<DemoBuilder.GetLayer();
  int index=0;
  var paths=AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")&&!p.StartsWith("Assets/Artifacts/")&&!p.StartsWith(R+"/Generated/Gallery/")&&!AssetDatabase.IsValidFolder(p)).OrderBy(p=>p).ToArray();
  space.inventory=paths;
  foreach(string path in paths){
   if(!(path.EndsWith(".png",StringComparison.OrdinalIgnoreCase)||path.EndsWith(".jpg",StringComparison.OrdinalIgnoreCase)||path.EndsWith(".asset")))continue;
   var assets=AssetDatabase.LoadAllAssetsAtPath(path);var sprites=assets.OfType<Sprite>().ToArray();
   if(sprites.Length>0){foreach(var sprite in sprites)Exhibit(galleryRoot.transform,sprite,null,path+" / "+sprite.name,index++);}
   else {var texture=assets.OfType<Texture2D>().FirstOrDefault();if(texture!=null)Exhibit(galleryRoot.transform,null,texture,path,index++);}
  }
  for(int row=0;row<=index/12;row++){
   var floor=new GameObject("Exhibition walkway "+row);floor.layer=DemoBuilder.GetLayer();floor.transform.position=new Vector2(34,-row*8-1);floor.AddComponent<BoxCollider2D>().size=new Vector2(78,.3f);
   MainRoomArtBuilder.Wood(floor.transform,new Rect(-5,-row*8-1.15f,78,.3f));
  }
  string galleryPath=R+"/Scenes/Debug_AssetSpace.unity";EditorSceneManager.SaveScene(gallery,galleryPath);EditorSceneManager.CloseScene(gallery,true);Register(galleryPath);
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);AssetDatabase.SaveAssets();Debug.Log("Structured debug created; visual exhibits: "+index+"; asset inventory: "+paths.Length);
 }
 static void Exhibit(Transform parent,Sprite sprite,Texture2D texture,string name,int index){
  var position=new Vector2(index%12*6,2-index/12*8);var go=new GameObject(name);go.transform.SetParent(parent);go.transform.position=position;
  var sr=go.AddComponent<SpriteRenderer>();
  // Unsliced images use their imported texture through a saved sprite asset.
  if(sprite==null){string folder=R+"/Generated/Gallery";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder(R+"/Generated","Gallery");string path=folder+"/Texture"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(texture))+".asset";sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite==null){sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.one*.5f,100);AssetDatabase.CreateAsset(sprite,path);}}
  sr.sprite=sprite;float size=Mathf.Max(sprite.bounds.size.x,sprite.bounds.size.y);go.transform.localScale=Vector3.one*(size>0?4/size:1);
  var label=new GameObject("Label");label.transform.SetParent(parent);label.transform.position=position+Vector2.down*2.6f;var text=label.AddComponent<TextMesh>();text.font=PresentationBuilder.Font;text.fontSize=28;text.characterSize=.07f;text.anchor=TextAnchor.UpperCenter;text.text=System.IO.Path.GetFileName(name);text.GetComponent<MeshRenderer>().sharedMaterial=PresentationBuilder.Font.material;
 }
 static void Register(string path){EditorBuildSettings.scenes=EditorBuildSettings.scenes.Where(s=>s.path!=path).Concat(new[]{new EditorBuildSettingsScene(path,true)}).ToArray();}
}
}
