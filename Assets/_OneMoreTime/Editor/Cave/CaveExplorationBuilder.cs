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
 [MenuItem("Tools/One More Time/Build Cave Rooms 6 and 7")]
 public static void BuildExplorationRooms(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play first");
  Directory.CreateDirectory(Folder);layer=DemoBuilder.GetLayer();ExplorationArt();
  BuildExploration(6);BuildExploration(7);BuildSelection();AssetDatabase.SaveAssets();
 }
 static void ExplorationArt(){
  string path=Root+"/Art/Cave/FogCloud.png";var t=new Texture2D(64,32,TextureFormat.RGBA32,false);
  for(int y=0;y<32;y++)for(int x=0;x<64;x++){float dx=(x-31.5f)/32,dy=(y-15.5f)/16;float r=dx*dx+dy*dy;float a=Mathf.Clamp01((1-r)*3);float n=.86f+((x*7+y*13)%11)*.014f;t.SetPixel(x,y,new Color(n,n,n,a));}
  t.Apply();File.WriteAllBytes(path,t.EncodeToPNG());Object.DestroyImmediate(t);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var im=(TextureImporter)AssetImporter.GetAtPath(path);im.textureType=TextureImporterType.Sprite;im.spritePixelsPerUnit=32;im.filterMode=FilterMode.Bilinear;im.mipmapEnabled=false;im.isReadable=false;im.SaveAndReimport();
 }
 static GameObject Shape(string name,Vector2 pos,Vector2 size,Color tint,int order=5){return PresentationBuilder.Image(root,name,PresentationBuilder.White(),pos,size,order,tint);}
 static void Wall(string name,Rect r,Color color){var g=Shape(name,r.center,r.size,color,1);g.layer=layer;g.AddComponent<BoxCollider2D>().size=Vector2.one;}
 static void Cabinet(Vector2 at,float height){
  Color wood=new Color(.22f,.15f,.13f);Wall("Old cabinet",new Rect(at.x-1,at.y,2,height),wood);
  for(float y=.5f;y<height;y+=1.3f){Shape("Inset wooden panel",at+new Vector2(0,y),new Vector2(1.6f,.9f),new Color(.34f,.25f,.2f),4);Shape("Brass handle",at+new Vector2(.5f,y),new Vector2(.16f,.12f),GameUI.Gold,5);}
 }
 static CaveChandelier Chandelier(Vector2 at,float ceiling){
  var g=new GameObject("Crystal chandelier - shakes then drops");g.transform.SetParent(root);g.transform.position=at;g.layer=layer;
  var c=g.AddComponent<BoxCollider2D>();c.size=new Vector2(2.8f,.28f);c.offset=Vector2.down*.14f;g.AddComponent<OneWayPlatform>();var h=g.AddComponent<CaveChandelier>();h.solid=c;
  var art=new GameObject("Swinging crystal lamp");art.transform.SetParent(g.transform,false);h.lamp=art.transform;
  var deck=Shape("Lamp crown",at+Vector2.down*.24f,new Vector2(2.9f,.22f),new Color(.31f,.79f,.87f),8);deck.transform.SetParent(art.transform,true);
  for(int i=0;i<5;i++){var p=at+new Vector2((i-2)*.48f,-.62f);var piece=Image("Hanging crystal",p,new Vector2(.36f,.85f),"Crystal",9,Cyan);piece.transform.SetParent(art.transform,true);}
  var rope=new GameObject("Suspension chain");rope.transform.SetParent(g.transform,false);var line=rope.AddComponent<LineRenderer>();line.sharedMaterial=Material();line.positionCount=2;line.useWorldSpace=true;line.SetPosition(0,new Vector3(at.x,ceiling,0));line.SetPosition(1,new Vector3(at.x,at.y-.15f,0));line.startWidth=line.endWidth=.045f;line.startColor=line.endColor=new Color(.47f,.76f,.77f);line.sortingOrder=3;h.chain=line;
  return h;
 }
 static void Fog(Rect area){
  var g=new GameObject("Flash-dispersible mist");g.transform.SetParent(root);var f=g.AddComponent<CaveFog>();f.area=area;var clouds=new List<SpriteRenderer>();
  // Overlapping soft clouds hide route geometry but never change collision.
  for(float x=area.xMin;x<=area.xMax;x+=area.width/3)for(int row=0;row<3;row++){
   var p=new Vector2(x,area.yMin+(row+.5f)*area.height/3);var cloud=Image("Mist bank",p,new Vector2(area.width*.85f,area.height*.72f),"FogCloud",70,new Color(.7f,.76f,.79f,.82f));cloud.transform.SetParent(g.transform,true);clouds.Add(cloud.GetComponent<SpriteRenderer>());
  }f.clouds=clouds.ToArray();
 }
 static void Debris(float x,float y,float width){
  // Hazard volumes, not OMTWorld support: broken furniture and fallen lamps cannot be stood on.
  var hazard=Hazard(new Rect(x,y,width,.75f),false,false);hazard.name="Deadly furniture and lamp wreckage";foreach(var child in hazard.GetComponentsInChildren<SpriteRenderer>())Object.DestroyImmediate(child.gameObject);
  for(int i=0;i<Mathf.CeilToInt(width);i++){
   var shard=Image("Broken crystal debris",new Vector2(x+i+.35f,y+.35f),new Vector2(.8f,1.1f),"Crystal",8,new Color(.31f,.66f,.72f));shard.transform.rotation=Quaternion.Euler(0,0,i%2==0?32:-24);
   if(i%3==0){var wood=Shape("Splintered chair leg",new Vector2(x+i+.4f,y+.65f),new Vector2(.19f,1.4f),new Color(.32f,.23f,.2f),9);wood.transform.rotation=Quaternion.Euler(0,0,25);}
  }
 }
 static void BuildExploration(int number){
  string path=Folder+"/Cave_Room0"+number+".unity";var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(path);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save scene before rebuilding: "+path);DemoBuilder.BackupScene(path);
  if(!loaded)scene=File.Exists(path)?EditorSceneManager.OpenScene(path,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
  try{
   SceneManager.SetActiveScene(scene);var old=scene.GetRootGameObjects().FirstOrDefault(x=>x.name=="Designer Cave Managed");if(old!=null)Object.DestroyImmediate(old);var g=new GameObject("Designer Cave Managed");root=g.transform;room=g.AddComponent<CaveRoom>();room.roomNumber=number;room.font=PresentationBuilder.Font;room.spawn=new Vector2(2,0);room.bounds=number==6?new Rect(-5,-7,127,81):new Rect(-6,-8,224,42);
   var goat=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/Player.prefab"),scene);goat.transform.SetParent(root);goat.transform.position=room.spawn;room.player=goat.GetComponent<PlayerMotor2D>();room.player.worldMask=1<<layer;room.player.tuning=AssetDatabase.LoadAssetAtPath<PlayerTuning>(Root+"/Config/AdventurePlayerTuning.asset");room.visual=goat.GetComponentInChildren<PlayerVisual>();
   var ghost=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/FreezeEcho.prefab"),scene);ghost.transform.SetParent(root);room.echo=ghost.GetComponent<EchoSurface>();
   var cam=new GameObject("Cave Camera");cam.transform.SetParent(root);room.view=cam.AddComponent<Camera>();room.view.tag="MainCamera";room.view.clearFlags=CameraClearFlags.SolidColor;room.view.backgroundColor=new Color(.035f,.045f,.065f);room.view.orthographic=true;cam.AddComponent<AudioListener>();
   var e=g.AddComponent<CaveExploration>();room.exploration=e;e.room=room;e.startsWithFlash=number==7;
   if(number==6)RoomSix(e);else RoomSeven(e);
   Hazard(new Rect(room.bounds.xMin,room.bounds.yMin-2,room.bounds.width,1),false,true);
   room.mushrooms=g.GetComponentsInChildren<CaveMushroom>();room.hazards=g.GetComponentsInChildren<CaveHazard>();room.crumbles=g.GetComponentsInChildren<CaveCrumble>();room.checkpoints=g.GetComponentsInChildren<RoomCheckpoint>();e.fog=g.GetComponentsInChildren<CaveFog>();e.chandeliers=g.GetComponentsInChildren<CaveChandelier>();
   if(number==7){string palette=Root+"/Prefabs/Cave";PrefabUtility.SaveAsPrefabAsset(e.chandeliers[0].gameObject,palette+"/FallingChandelier.prefab");PrefabUtility.SaveAsPrefabAsset(e.fog[0].gameObject,palette+"/FlashMist.prefab");}
   e.flashLight=Image("Flash illumination",room.spawn,new Vector2(24,24),"AmberGlow",69,Color.clear).GetComponent<SpriteRenderer>();
   foreach(var sr in g.GetComponentsInChildren<SpriteRenderer>(true))sr.sharedMaterial=Material();
   EditorSceneManager.SaveScene(scene,path);AddBuild(path);
  }finally{if(!loaded&&scene.IsValid())EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
 }
 static void RoomSix(CaveExploration e){
  Platform("Arrival",4,0,12,'R');Checkpoint(new Vector2(2,0));
  var nodes=new[]{new Vector2(8,0),new Vector2(12,6),new Vector2(6,11),new Vector2(12,16),new Vector2(6,21),new Vector2(12,26)};
  for(int i=0;i<nodes.Length;i++){var p=nodes[i];Platform("Mushroom well "+i,p.x,p.y,3.2f,'R');if(i<nodes.Length-1)Mushroom(p,nodes[i+1]);Glow(p+Vector2.up,8);}
  for(int i=0;i<10;i++){float x=i%2==0?8.5f:11.5f,y=28.5f+i*2.5f;Platform("Blue well foothold "+i,x,y,3,'C');}
  Checkpoint(new Vector2(11.5f,51));Platform("Manor landing",14,51,8,'R');
  Wall("Manor foundation",new Rect(17,49,98,2),new Color(.17f,.14f,.14f));Wall("Low manor ceiling",new Rect(17,64,98,1),new Color(.19f,.17f,.17f));
  for(int i=0;i<24;i++){float x=18+i*4;Shape("Manor wallpaper",new Vector2(x,57.5f),new Vector2(3.95f,13),new Color(.105f,.105f,.12f),-20);Shape("Faded wall rail",new Vector2(x,53.5f),new Vector2(3.95f,.1f),new Color(.28f,.22f,.18f),-18);}
  Cabinet(new Vector2(23,51),4);Cabinet(new Vector2(41,51),7);
  var steps=new[]{new Vector2(20,53),new Vector2(23,55.5f),new Vector2(26.5f,58),new Vector2(30,60),new Vector2(34,59),new Vector2(38,60),new Vector2(42,60),new Vector2(46,60),new Vector2(50,59),new Vector2(54,57),new Vector2(58,54)};
  foreach(var p in steps)Platform("Over furniture",p.x,p.y,3,'R');e.pickup=new Vector2(30,60.8f);e.chest=Shape("Flash camera case",e.pickup,new Vector2(1.3f,.9f),GameUI.Gold,10).GetComponent<SpriteRenderer>();Shape("Camera lens",e.pickup,new Vector2(.48f,.48f),new Color(.13f,.2f,.22f),11);
  Debris(48,51,10);Platform("Post rubble landing",64,51,8,'R');Checkpoint(new Vector2(64,51));
  foreach(var p in new[]{new Vector2(70,53),new Vector2(74,55),new Vector2(78,57),new Vector2(82,59),new Vector2(86,60),new Vector2(90,58),new Vector2(94,56),new Vector2(98,54)})Platform("Mist-hidden staircase",p.x,p.y,3.2f,'R');
  Fog(new Rect(72,51,31,13));Platform("Manor exit landing",108,51,14,'R');Checkpoint(new Vector2(106,51));room.goal=new Rect(110,51,3,3);Door(new Vector2(111.5f,51));
  for(int i=0;i<5;i++){var p=new Vector2(20+i*20,62);Image("Old warm sconce",p,new Vector2(.25f,.5f),"Star",5);Image("Warm interior light",p,new Vector2(18,18),"AmberGlow",-10);}
 }
 static void Door(Vector2 p){Shape("Door stone frame",p+Vector2.up*1.4f,new Vector2(1.5f,2.8f),new Color(.51f,.43f,.30f),7);Shape("Open doorway",p+Vector2.up*1.3f,new Vector2(1.05f,2.4f),new Color(.04f,.06f,.08f),8);Image("Exit light",p+Vector2.up,new Vector2(7,7),"AmberGlow",-6);}
 static void RoomSeven(CaveExploration e){
  Platform("Manor entrance",4,0,12,'R');Checkpoint(new Vector2(2,0));Cabinet(new Vector2(14,0),2.8f);Cabinet(new Vector2(22,0),5);
  // 7.1: broken stairs, the first falling chandelier, then an intermediate statue.
  foreach(var p in new[]{new Vector2(9,2),new Vector2(13,4),new Vector2(17,6),new Vector2(21,8),new Vector2(25,10)})Platform("Broken stair",p.x,p.y,3,'R');
  Chandelier(new Vector2(29,10),22);Platform("First safe ledge",33,10,3,'R');Platform("First statue landing",37,12,5,'R');Checkpoint(new Vector2(37,12));Star(new Vector2(24,11.5f));
  Chandelier(new Vector2(42,12),25);Chandelier(new Vector2(46.5f,13),25);Platform("Beyond swinging lamps",51,12,3,'R');Platform("Descent foothold",55.5f,10,3,'R');
  // Drop to 7.2; mist hides the landing and the second stretch of ruined furniture.
  Platform("Mist drop step",60,6,3,'R');Platform("7.2 landing",65,0,9,'R');Checkpoint(new Vector2(65,0));Fog(new Rect(54,-1,15,15));
  foreach(var p in new[]{new Vector2(71,2),new Vector2(75,4),new Vector2(79,6)})Platform("Hall ascent",p.x,p.y,3,'R');
  Chandelier(new Vector2(83,6),24);Chandelier(new Vector2(87.5f,6),24);Chandelier(new Vector2(92,5),24);
  Platform("Mist descent",97,2,3,'R');Platform("7.2 safe floor",102,0,9,'R');Checkpoint(new Vector2(102,0));Fog(new Rect(84,-1,18,13));
  // Broken lamps/chairs below are hazards, never standing surfaces.
  foreach(var p in new[]{new Vector2(108,2),new Vector2(112,4),new Vector2(116,6),new Vector2(120,7),new Vector2(124,6),new Vector2(128,4),new Vector2(132,6),new Vector2(136,7),new Vector2(140,6),new Vector2(144,5),new Vector2(148,7),new Vector2(152,8)})Platform("Above wreckage",p.x,p.y,3,'R');
  Debris(107,-1,46);Platform("7.3 safe plinth",157,6,5,'R');Checkpoint(new Vector2(157,6));Star(new Vector2(119,8.5f));Star(new Vector2(139,7.5f));
  // 7.3: final mist column and two lamps which must be left before they fall.
  Platform("Last upper step",162,8,3,'R');Platform("Last upper step",166,10,3,'R');Star(new Vector2(163,10));Chandelier(new Vector2(170.5f,9),27);Chandelier(new Vector2(175,7),27);
  Platform("Fog descent A",180,4,3.2f,'R');Platform("Fog descent B",184,1,3.2f,'R');Fog(new Rect(168,-1,24,27));Debris(160,-2,22);
  Platform("Final safe hallway",199,0,28,'R');Checkpoint(new Vector2(197,0));room.goal=new Rect(207,0,3,3);Door(new Vector2(208.5f,0));
  for(int i=0;i<48;i++){float x=i*4.5f;Shape("Distant manor wall",new Vector2(x,12),new Vector2(4.48f,30),new Color(.085f,.095f,.12f),-25);if(i%3==0)Shape("Abandoned window",new Vector2(x,17),new Vector2(1.6f,3),new Color(.12f,.19f,.22f),-24);}
  Wall("Manor roof",new Rect(-5,28,222,1),new Color(.19f,.2f,.23f));
 }
}
}
