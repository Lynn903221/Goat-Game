using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace OneMoreTime.EditorTools {
public static partial class CaveRoomBuilder {
 const string TileDir=Root+"/Art/Cave/SixRooms/";
 [MenuItem("Tools/One More Time/Rebuild cave pairs and manor entrance")]
 public static void BuildCavePairs(){
  if(EditorApplication.isPlaying)throw new System.InvalidOperationException("Stop Play before rebuilding");
  for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new System.InvalidOperationException("Save open scenes first");
  if(string.IsNullOrEmpty(SceneManager.GetActiveScene().path))EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
  layer=DemoBuilder.GetLayer();ImportCaveTiles();
  for(int n=1;n<=3;n++)BuildAreaRoom(3,n);
  BuildAreaRoom(4,1);AssetDatabase.SaveAssets();Debug.Log("Cave pairs built");
 }
 static void ImportCaveTiles(){
  foreach(var wav in Directory.GetFiles(Root+"/Audio/Cavern","*.wav")){
   var importer=(AudioImporter)AssetImporter.GetAtPath(wav);
   var settings=importer.defaultSampleSettings;
   if(settings.preloadAudioData)continue;
   settings.preloadAudioData=true;importer.defaultSampleSettings=settings;importer.SaveAndReimport();
  }
  string gemPath=TileDir+"Sunstone.png";
  if(!File.Exists(gemPath)){
   var tex=new Texture2D(16,24,TextureFormat.RGBA32,false);
   for(int y=0;y<24;y++)for(int x=0;x<16;x++){
    float dx=x-7.5f;
    float width=y>16?(24-y)*.83f:1+y*.35f;
    Color color=dx< -2?new Color(1,.95f,.57f):dx>2?new Color(.98f,.51f,.09f):new Color(1,.79f,.16f);
    if(y==16||y==17&&dx<0)color=Color.white;
    tex.SetPixel(x,y,Mathf.Abs(dx)<width?color:Color.clear);
   }
   tex.Apply();File.WriteAllBytes(gemPath,tex.EncodeToPNG());Object.DestroyImmediate(tex);
   AssetDatabase.ImportAsset(gemPath,ImportAssetOptions.ForceSynchronousImport);
  }
  foreach(string path in Directory.GetFiles(TileDir,"*.png")){
   var t=(TextureImporter)AssetImporter.GetAtPath(path);
   if(t.spriteImportMode==SpriteImportMode.Single&&t.textureType==TextureImporterType.Sprite&&t.spritePixelsPerUnit==32&&t.filterMode==FilterMode.Point)continue;
   t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.spritePixelsPerUnit=32;t.filterMode=FilterMode.Point;t.mipmapEnabled=false;t.textureCompression=TextureImporterCompression.Uncompressed;
   var settings=new TextureImporterSettings();t.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;t.SetTextureSettings(settings);t.SaveAndReimport();
  }
 }
 static Sprite Tile(string key)=>AssetDatabase.LoadAssetAtPath<Sprite>(TileDir+key+".png");
 static SpriteRenderer Tiles(string key,float x,float y,float w,float h,int order){
  var g=new GameObject(key);g.transform.SetParent(root);g.transform.position=new Vector2(x,y);
  var sr=g.AddComponent<SpriteRenderer>();sr.sprite=Tile(key);sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(w,h);sr.sortingOrder=order;return sr;
 }
 static void BuildPair(int n){
  var j=room.journey=root.gameObject.AddComponent<CaveJourney>();j.room=room;
  room.roomTitle=j.Title;room.bounds=new Rect(-6,-8,n==3?119:110,50);
  room.view.backgroundColor=n==1?new Color(.075f,.13f,.19f):new Color(.018f,.026f,.065f);
  var stars=new List<SpriteRenderer>();var lights=new List<SpriteRenderer>();
  void Spark(float x,float y){stars.Add(Image("Collectible star",new Vector2(x,y),Vector2.one*.7f,"Star",12).GetComponent<SpriteRenderer>());}
  void LightAt(float x,float y){
   Image("Warm pool",new Vector2(x,y),Vector2.one*11,"AmberGlow",-6,new Color(1,.82f,.45f,.58f));
   for(int k=0;k<7;k++)lights.Add(Image("Firefly",new Vector2(x+Mathf.Sin(5*k+x)*3,y+Mathf.Cos(k*2+y)*2),Vector2.one*.16f,"Star",6).GetComponent<SpriteRenderer>());
  }
  GameObject Pad(float x,float y,float w=3,char kind='R'){
   var g=Platform("Shelf "+x+" "+y,x,y,w,kind);
   if(kind=='R')Ledge(n,x,y,w);
   if(kind=='F')g.GetComponent<CaveCrumble>().breakDelay=.48f;
   return g;
  }
  void Bounce(float x,float y,float tx,float ty){
   Mushroom(new Vector2(x,y),new Vector2(tx,ty));Glow(new Vector2(x,y+.7f),8);
  }
  void Mark(float x,float y){Checkpoint(new Vector2(x,y));}
  void Spikes(float x,float y,float w){Hazard(new Rect(x,y,w,.7f),false,false);if(w>1)Detail("Basalt0",x+w/2,y-5,w+.2f,10,-3);}
  void Switch(float x,float y){j.plate=Shape("Amber pressure plate",new Vector2(x,y+.09f),new Vector2(2,.18f),GameUI.Gold,9).GetComponent<SpriteRenderer>();}
  void Barrier(float x,float y){
   Wall("Crystal seal",new Rect(x-.45f,y,.9f,10),Cyan);j.wall=root.Find("Crystal seal").gameObject;
   var sr=j.wall.GetComponent<SpriteRenderer>();sr.color=new Color(.22f,.55f,.74f,.92f);sr.sortingOrder=8;
   for(int i=0;i<10;i++)Detail("CaveColumnShaft",x,y+i+.5f,.93f,1,9).transform.SetParent(j.wall.transform,true);
   Detail("Sunstone",x,y+1.55f,.57f,.9f,10).transform.SetParent(j.wall.transform,true);
  }
  void Icon(string key,Vector2 pos,out GameObject g){
   g=PresentationBuilder.Image(root,key,AbilityArt.Sprite(key),pos,Vector2.one*1.45f,12,Color.white);
   LightAt(pos.x,pos.y);
  }
  j.lantern=Image("Goat glow",room.spawn,Vector2.one*6,"Glow",-4,new Color(.52f,.85f,1,.62f)).GetComponent<SpriteRenderer>();
  if(n==1){
   j.boundary=47;
   Pad(3,0,8);Pad(9,1,3);Pad(13,2,5);Bounce(14,2,20,6);Pad(20,6,6);
   Hazard(new Rect(23,1,3,1),false,true);
   j.ripples=Enumerable.Range(0,4).Select(i=>Tile("CavePuddleStrip"+i)).ToArray();
   Detail("Basalt0",24.5f,-3,3.5f,10,-3);j.pond=Tiles("CavePuddleStrip0",24.5f,2.5f,3,1,7);
   Pad(28,6,5);Mark(27,6);Bounce(29,6,35,9);Pad(35,9,4);Bounce(35,9,41,12);
   Spikes(31,3,10);Spark(32,11);Pad(41,12,6);Bounce(43,12,36,16);Pad(36,16,4);
   Bounce(36,16,44,19);Spark(40,21.7f);Pad(46,19,9);Mark(47,19);
   Pad(53,17,4);Bounce(54,17,60,19);Spikes(55,14,5);Spark(56,21);
   Hazard(new Rect(57.6f,16,.5f,2.6f),false,false,90);
   Pad(64,19,12);Pad(68,20.1f,1.5f,'C');Mark(64,19);Icon(AbilityArt.ArcaneReplayTape,new Vector2(65,20),out j.upgrade);
   Pad(72,13,10);Spark(72,22);Pad(79,24,9);Mark(80,24);
   Pad(86,17,6);Spikes(82,16,2);j.gem=PresentationBuilder.Image(root,"Sunstone",Tile("Sunstone"),new Vector2(87,18),new Vector2(1,1.5f),10,Color.white);
   j.carriedGem=PresentationBuilder.Image(root,"Returning sunstone",Tile("Sunstone"),new Vector2(87,18),new Vector2(.7f,1),14,Color.white);
   LightAt(87,18);LightAt(85,22);Pad(93,24,12);Barrier(92,24);Goal(new Vector2(97,24));
  }else if(n==2){
   j.boundary=51;Pad(3,0,8);Bounce(5,0,10,4);Pad(10,4,4,'F');Pad(14,6,3,'F');
   Pad(18,7,5);Bounce(19,7,25,10);Spikes(21,4,5);Pad(26,10,6);Mark(26,10);
   Pad(31,11,4,'S');Pad(35,12,4);Bounce(36,12,30,15);Pad(30,15,4,'C');Mark(30,15);Spark(27,18);
   Pad(25,20,3,'S');Pad(22,21,4);Bounce(21,21,27,24);Spark(24,25);Pad(28,24,6);Mark(28,24);
   Pad(34,24,4,'F');Pad(38,24,4);Bounce(39,24,45,24);Spikes(40,21,5);
   Pad(46,24,6);Hazard(new Rect(47,31,1,1.5f),true,false);HangingMoss(new Vector2(48,32));
   Pad(52,24,4,'S');Pad(56,22,4);Bounce(56,22,61,24);Pad(61,24,5);Mark(61,24);
   Pad(66,23,3,'F');Pad(70,22,3,'F');Pad(76,22,8);Switch(78,22);Spikes(63,17,10);
   j.steps=new[]{Pad(64,26,3,'C'),Pad(68,28,3,'C'),Pad(72,30,3,'C')};
   Pad(78,32,8);Mark(78,32);Goal(new Vector2(80,32));
  }else{
   j.boundary=64;Pad(3,0,9);Switch(6,0);j.steps=new[]{Pad(10,1,3,'C'),Pad(14,2,3,'C'),Pad(18,1,3,'C')};
   Spark(12,4);Spark(16,5);Spikes(8,-5,12);Pad(24,0,9);Barrier(25,0);
   Pad(35,0,15);Mark(39,0);LightAt(39,1);
   Pad(35,2,3,'C');Pad(31,4,3);Bounce(31,4,26,8);Pad(26,8,4,'S');Pad(22,10.4f,3,'F');Pad(18,12,5);
   LightAt(31,6);LightAt(23,10);Spikes(19.3f,12,.55f);
   MemoryGate(new Rect(16,11.8f,3,2),new Rect(59,11,.8f,11),false,false,false,7);
   root.GetComponentInChildren<CaveMemoryGate>().pulse=true;
   Pad(45,2,4);Bounce(45,2,51,6);Pad(52,6,6);LightAt(48,5);LightAt(54,8);Spark(53.8f,9.4f);
   Spikes(55,1,5);Pad(61,11,9);Mark(63,11);LightAt(61,12);
   Pad(69,11,7);Bounce(70,11,75,15);Pad(75,15,4,'C');Spark(72,18);Mark(75,15);
   Pad(70,20,4);Bounce(70,20,76,25);LightAt(71,17);
   Pad(87,25,26);Mark(77,25);Tiles("ManorWallpaperTile",92,31,36,12,-15);Tiles("ManorWainscotTile",92,26,36,2,-12);
   Tiles("ManorBeamHorizontal",92,36,36,1,-8);
   for(int x=75;x<110;x+=6)Tiles("ManorColumnModule",x,30,1,11,-10);
   Cabinet(new Vector2(81,25),2);Cabinet(new Vector2(85,25),4);Pad(88,31,4,'C');
   var e=room.exploration=root.gameObject.AddComponent<CaveExploration>();e.room=room;
   e.pickup=new Vector2(88,32);Icon(AbilityArt.FlashModule,e.pickup,out var box);e.chest=box.GetComponent<SpriteRenderer>();
   for(int i=0;i<5;i++){
    var beam=Tiles("ManorBeamHorizontal",92+i,26+i*.5f,4,1,4);
    beam.transform.rotation=Quaternion.Euler(0,0,i%2==0?22:-34);
   }
   Pad(92,31,3,'C');Debris(92,25,5);Pad(96,30,4,'C');Pad(100,27,4,'C');Mark(100,27);
   Fog(new Rect(101,23,11,14));j.mistSteps=new[]{Pad(104,29,3,'C'),Pad(108,31,4,'C')};foreach(var step in j.mistSteps)step.SetActive(false);Goal(new Vector2(109,31));
   e.fog=root.GetComponentsInChildren<CaveFog>();e.chandeliers=new CaveChandelier[0];
   e.flashLight=Image("Flash illumination",room.spawn,Vector2.one*24,"AmberGlow",69,Color.clear).GetComponent<SpriteRenderer>();
  }
  foreach(var checkpoint in root.GetComponentsInChildren<RoomCheckpoint>()){
   var pos=(Vector2)checkpoint.transform.position;
   Image("Statue light",pos+Vector2.up,Vector2.one*5,"AmberGlow",-4,new Color(1,.82f,.6f,.48f));
  }
  j.stars=stars.ToArray();j.fireflies=lights.ToArray();j.steps??=new GameObject[0];j.ResetSwitch();
  Dress(j,n);
  foreach(var sprite in root.GetComponentsInChildren<SpriteRenderer>(true)){
   if(sprite.sprite==null)throw new System.InvalidOperationException("Missing cave sprite "+sprite.name);
  }
 }
}
}
