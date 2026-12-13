using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace OneMoreTime.EditorTools {
public static partial class CaveRoomBuilder {
 [MenuItem("Tools/One More Time/Rebuild manor")]
 public static void RebuildManor(){
  if(EditorApplication.isPlaying)throw new System.InvalidOperationException("Stop Play before rebuilding");
  for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new System.InvalidOperationException("Save open scenes first");
  if(string.IsNullOrEmpty(SceneManager.GetActiveScene().path))EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
  layer=DemoBuilder.GetLayer();
  for(int n=1;n<=3;n++)BuildAreaRoom(4,n);
  AssetDatabase.SaveAssets();
 }
 static readonly Color Wine=new Color(.85f,.18f,.25f),Violet=new Color(.66f,.36f,1);
 static GameObject Shelf(float x,float y,float w=2.8f,Color? tint=null){
  var g=Platform("Carved oak",x,y,w,'C');
  var sr=g.GetComponent<SpriteRenderer>();sr.sprite=Tile("ManorBeamHorizontal");sr.size=new Vector2(w,.44f);
  sr.color=tint??new Color(1,.91f,.78f);
  var edge=Shape("Trim",new Vector2(x,y-.04f),new Vector2(w,.09f),tint??GameUI.Gold,5);
  edge.transform.SetParent(g.transform,true);
  return g;
 }
 static void Floor(float x,float y,float w){
  Shelf(x,y,w);
  Tiles("ManorFloorTile",x,y-.65f,w,1,1);
  Tiles("ManorWainscotTile",x,y-2,w,2,-4);
 }
 static GameObject Barrier(float x,float y,float h,Color tint){
  var door=Shape("Sealed door",new Vector2(x,y+h/2),new Vector2(.65f,h),tint,8);
  door.layer=layer;door.AddComponent<BoxCollider2D>().size=Vector2.one;return door;
 }
 static Transform Spirit(float x,float y){
  var body=new GameObject("Wandering spirit").transform;
  body.SetParent(root);body.position=new Vector2(x,y);
  void Part(float dx,float dy,float w,float h,Color color,int z){
   Shape("Wisp",new Vector2(x+dx,y+dy),new Vector2(w,h),color,z).transform.SetParent(body,true);
  }
  var pale=new Color(.85f,.89f,1,.94f);
  Part(0,0,1,.86f,pale,15);Part(0,.49f,.72f,.16f,pale,15);
  for(int k=-1;k<=1;k++)Part(k*.38f,-.51f,.23f,.2f,pale,15);
  for(int k=-1;k<=1;k+=2){Part(k*.21f,.12f,.13f,.24f,GameUI.Ink,16);Part(k*.33f,-.07f,.18f,.08f,Wine,16);}
  Image("Spirit halo",new Vector2(x,y),new Vector2(3,3),"Glow",12,new Color(.65f,.55f,1,.38f)).transform.SetParent(body,true);
  return body;
 }
 static void Haunted(float x,float y,float dx=0,float dy=0){
  var deck=Shelf(x,y,3,Wine);
  var start=(Vector2)deck.transform.position;
  deck.transform.GetChild(0).GetComponent<SpriteRenderer>().color=Color.clear;
  for(int i=1;i<=8&&(dx!=0||dy!=0);i++)Shape("Spirit path",start+new Vector2(dx,dy)*i/8,new Vector2(.11f,.11f),Wine,2);
  room.manor.haunted.Add(new ManorJourney.Haunted{start=start,end=start+new Vector2(dx,dy),deck=deck.GetComponent<SpriteRenderer>(),spirit=Spirit(x,y+1)});
 }
 static CaveChandelier Lamp(float x,float y,bool red=false){
  var lamp=Chandelier(new Vector2(x,y),room.bounds.yMax);
  if(red){
   room.manor.red.Add(lamp);room.manor.spirits.Add(Spirit(x,y+1));
   foreach(var part in lamp.lamp.GetComponentsInChildren<SpriteRenderer>())part.color=Wine;
   lamp.chain.startColor=lamp.chain.endColor=Wine;
  }
  return lamp;
 }
 static void Lift(float x,float y,float other){
  var g=Shelf(x,y,3.6f,GameUI.Gold);
  var lift=g.AddComponent<ManorLift>();room.manor.lifts.Add(lift);lift.home=g.transform.position;
  float top=y+5;
  var line=lift.cable=g.AddComponent<LineRenderer>();line.sharedMaterial=Material();line.positionCount=2;
  line.useWorldSpace=true;line.startWidth=line.endWidth=.075f;line.startColor=line.endColor=GameUI.Gold;line.sortingOrder=1;
  line.SetPosition(0,new Vector2(x,top));line.SetPosition(1,lift.home);
  if(other>x)Shape("Pulley cable",new Vector2((x+other)/2,top),new Vector2(other-x,.08f),GameUI.Gold,2);
  else line.SetPosition(0,new Vector2(x,top+7));
  Detail("Sunstone",x,other>x?top:top+7,.45f,.55f,6);
 }
 static GameObject Letter(string text,float x,float y,float size){
  var g=new GameObject("Inscription "+text);g.transform.SetParent(root);g.transform.position=new Vector2(x,y);
  room.manor.inscriptions.Add(new ManorJourney.Inscription{anchor=g.transform,text=text,size=Mathf.RoundToInt(30*size)});
  return g;
 }
 static void Painting(float x,float y,string secret,float width=2.6f){
  Shape("Gilt frame",new Vector2(x,y),new Vector2(width,3.3f),GameUI.Gold,-2);
  Shape("Canvas",new Vector2(x,y),new Vector2(width-.24f,3.06f),new Color(.11f,.18f,.2f),-1);
  var landscape=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/Art/ChapterOne/"+(x<0?"PastValley":"PresentValley")+".png");
  PresentationBuilder.Image(root,"Oil painting",landscape,new Vector2(x,y),new Vector2(width-.3f,2.94f),0,new Color(.53f,.52f,.65f));
  var clue=Letter(secret,x,y,width>4?.69f:1.4f);room.manor.clues.Add(clue);
  Shape("Exposed ink",new Vector2(x,y),new Vector2(width-.32f,width>4?1.25f:2.9f),new Color(.05f,.08f,.16f,.82f),8).transform.SetParent(clue.transform,true);
 }
 static void Plate(float x,float y){
  room.manor.plates.Add(Shape("Brass pressure plate",new Vector2(x,y+.08f),new Vector2(2,.16f),GameUI.Gold,7).GetComponent<SpriteRenderer>());
 }
 static void Window(float x,float y){
  var oak=new Color(.19f,.11f,.14f);
  Shape("Window casing",new Vector2(x,y),new Vector2(4.5f,6.5f),oak,-23);
  var sky=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"/Art/ChapterOne/PresentValley.png");
  PresentationBuilder.Image(root,"Midnight valley",sky,new Vector2(x,y),new Vector2(4,6),-22,new Color(.23f,.32f,.51f));
  for(int k=-1;k<=1;k++)Shape("Window mullion",new Vector2(x+k,y),new Vector2(.12f,6),oak,-21);
  for(int k=-1;k<=1;k++)Shape("Window sash",new Vector2(x,y+k*1.5f),new Vector2(4,.14f),oak,-21);
  Tiles("ManorBeamHorizontal",x,y-3.3f,5,.5f,-20);
  Detail("Rays",x+1,y-2,8,10,-15).color=new Color(.6f,.76f,1,.28f);
 }
 static void BuildManor(int n){
  var m=room.manor=root.gameObject.AddComponent<ManorJourney>();m.room=room;
  room.bounds=n==1?new Rect(-6,-7,134,39):n==2?new Rect(-5,-6,129,47):new Rect(-24,-6,83,48);
  room.spawn=n==1?new Vector2(20,0):new Vector2(1,0);
  room.roomTitle=n==1?"斷梯書房":n==2?"提線劇場":"守門人的畫廊";
  room.lesson="按閃光鍵驅散迷霧與鬼魂，照亮畫中的線索。";
  var b=room.bounds;
  for(float x=b.xMin;x<b.xMax;x+=12){
   for(float y=b.yMin;y<b.yMax;y+=12){
    Tiles("ManorWallpaperTile",x+6,y+6,12,12,-25).color=n==2?new Color(.72f,.68f,.88f):new Color(.8f,.76f,.74f);
    Tiles("ManorColumnModule",x,y+6,1,12,-18);
    Tiles("ManorBeamHorizontal",x+6,y+12,12,.5f,-17).color=new Color(.5f,.44f,.47f);
    int bay=Mathf.RoundToInt((x-b.xMin+y-b.yMin)/12);
    if(bay%3!=0)Detail("WebCorner",x+1.5f,y+10.7f,2.6f,2.5f,-16);
    if(bay%2==0)Window(x+6,y+7);
    else for(int k=-1;k<=1;k++)Detail("Library",x+6+k*2.8f,y+3.4f,2.8f,6.8f,-20).color=new Color(.48f,.41f,.53f);

    Detail("Taper",x,y+5,.8f,1.5f,-12);
    Image("Candlelight",new Vector2(x,y+5.5f),new Vector2(6,6),"AmberGlow",-13,new Color(1,.75f,.5f,.64f));
   }
  }
  if(n==1){
   Shape("Broken stair sign",new Vector2(18,.1f),new Vector2(1.6f,.2f),GameUI.Gold,5);
   Letter("←",18,1.1f,1.1f);
   Floor(14,0,34);Checkpoint(new Vector2(20,0));
   for(int i=0;i<5;i++)Shelf(23+i*.75f,.4f+i*.5f,1);
   Detail("PackingCase",15,1,3,2,2);Shelf(15,2,3);
   Detail("Library",11,2,4,4,2);Shelf(11,4,4);
   Detail("Library",7,4.1f,3,8.2f,2);Shelf(7,8.2f,3);Star(new Vector2(10,6));
   Lamp(3,9);Shelf(11,10);Shelf(15,9);Shelf(19,11);Lamp(23,11);
   Shelf(27,11);Shelf(31,13);Star(new Vector2(32,15));Shelf(35,17.2f,4);
   Lamp(39,17);Lamp(43,17);Floor(49,16,6);Checkpoint(new Vector2(49,16));
   Shelf(55,18);Shelf(59,19);Star(new Vector2(60,21));Shelf(63,23.2f);
   Lamp(67,23);Lamp(71,23);Lamp(75,22);Fog(new Rect(62,13,12,9));
   Floor(79,16,6);Detail("PackingCase",82,17,2,2,2);
   Shelf(82,18);Shelf(85,20);Shelf(88,22);Debris(82,15,19);
   Shelf(92,21);Star(new Vector2(93,23));Shelf(96,25.2f);Shelf(100,26);
   Shelf(104,25);Lamp(108,23);Lamp(112,21);Fog(new Rect(106,16,9,11));
   Shelf(116,19);Floor(121,16,8);Checkpoint(new Vector2(120,16));Goal(new Vector2(123,16));
  }else if(n==2){
   Floor(5,0,14);Lamp(6,5,true);Shelf(10,2);Shelf(13,4);Star(new Vector2(14,6));
   Haunted(17,8.2f);Debris(12,0,17);Lamp(21,9);Shelf(25,9);Shelf(29,11);Lamp(31,16,true);
   Floor(37.6f,8,13.2f);Shelf(34,10);Shelf(37,12);Shelf(34,14);
   Lift(37,15,46);Lift(46,8,37);Lamp(37,18,true);
   Floor(53,17,8);Checkpoint(new Vector2(51,17));
   Shelf(56,19);Shelf(53,21);Haunted(57,22,-1,1);Star(new Vector2(59,24));Lamp(61,26.2f);
   Floor(70.6f,14,15.2f);Shelf(75,16);Shelf(72,18);Shelf(75,20);Haunted(71,21,1,1);
   Lift(68,21,80);Lift(80,14,68);m.nursery=Lamp(68,23);m.nursery.shakeSeconds=.55f;
   m.weights=new Transform[2];
   for(int i=0;i<2;i++){
    var shards=new GameObject("Fallen chandelier").transform;shards.SetParent(root);m.weights[i]=shards;
    for(int j=-2;j<=2;j++){
     var shard=Image("Counterweight",new Vector2(.4f*j,0),new Vector2(.5f,.9f),"Crystal",7,i==0?Wine:Cyan);
     shard.transform.rotation=Quaternion.Euler(0,0,j*23);shard.transform.SetParent(shards,true);
    }
   }
   Fog(new Rect(66,18,10,8));Floor(86,23,8);Checkpoint(new Vector2(85,23));
   Shelf(90,25);Shelf(94,27);Star(new Vector2(95,29));Lamp(98,31.2f);Haunted(102,31);Lamp(106,31);
   Fog(new Rect(92,24,14,9));Debris(90,23,19);
   Floor(115,29,14);for(int i=0;i<4;i++)Lamp(109+i*2.4f,34+i%2,true);
   m.gate=Barrier(118,29,9,Wine);m.doorSpirit=Spirit(118,31);Goal(new Vector2(121,29));
  }else{
   Floor(3,0,28);
   Painting(-6,3,"3");Painting(-2,3,"1");Painting(2,3,"2");
   Plate(8,0);Plate(12,0);Plate(4,0);
   for(int i=0;i<6;i++)m.stairs.Add(Shelf(i%2==0?16:12,2+i*2,3,Violet));
   Floor(4,14,18);Floor(25,14,21);Checkpoint(new Vector2(19,14));
   m.gate=Barrier(-4,14,9,Violet);
   Floor(-10,14,12);Tiles("ManorCeilingTile",-10,22,12,1,2);
   Wall("Vault lintel",new Rect(-16,21.8f,12,.4f),GameUI.Ink);
   Wall("Vault back",new Rect(-16,14,.4f,8),GameUI.Ink);
   m.prize=Letter("GTA6",-10,15.5f,1.7f);Detail("CameraTrunk",-10,14.55f,2,1.1f,5);
   Painting(4,18,"1 左上    3 上方    2 右側",10);Fog(new Rect(-4,14,13,9));
   Shelf(22,16);Shelf(25,18);Haunted(22,20,2,1);Star(new Vector2(23,22));
   Shelf(18,21);Lamp(14,22);Lamp(10,23);Shelf(6,25);
   Floor(-1,27,11);Shelf(10,27);Shelf(13,29);Shelf(16,31,4);
   for(int i=0;i<4;i++)m.green.Add(Shelf(1+(i%2==0?2:-1),29+i*2,3,GameUI.Mint));
   Shelf(-4,37,4);Painting(-4,39.3f,"1");Plate(-4,37);
   Shelf(32,16);Shelf(35,18);Shelf(38,20);Debris(36,14,17);
   Lamp(42,20);Lamp(46,20);Lamp(50,20);Shelf(54,20,5);Painting(54,22.5f,"2");Plate(54,20);
   Shelf(25,24.2f);Shelf(28,26);Floor(40,27,19);Painting(33,29.5f,"3");Plate(33,27);Plate(16,31);
   Shelf(37,29);Shelf(41,31);Shelf(38,33);Star(new Vector2(42,35));Floor(49,37.2f,14);
   m.guardian=Spirit(49,38.5f).gameObject;m.exitBarrier=Barrier(53,37.2f,5,GameUI.Gold);Goal(new Vector2(55,37.2f));
  }
 }
}
}
