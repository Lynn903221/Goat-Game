using UnityEngine;
using UnityEditor;
using System.Linq;
using System.IO;
namespace Area04ArtPreview.EditorTools {
public static class GroundedFurniture {
 public static void Apply(GameObject root,int room){
 var all=root.GetComponentsInChildren<ManorSkin>(true);
 foreach(var s in all.Where(s=>new[]{"Library","PackingCase","CameraTrunk","Taper"}.Contains(s.name.Split('/')[0].Trim())))
 foreach(var r in s.targets)r.gameObject.SetActive(false);
 var group=new GameObject("Furnishings / fixed floors only");
 group.transform.SetParent(root.transform,false);
 void Put(string id,float x,float y,float width){
 var path=Directory.GetFiles("Assets/GoatFiveLevels/04_Manor",id+"_*.png",SearchOption.AllDirectories).Single();
 var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
 var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));
 var pixels=tex.GetPixels32();int bottom=System.Array.FindIndex(pixels,c=>c.a>20)/tex.width;
 var r=new GameObject(id).AddComponent<SpriteRenderer>();r.transform.SetParent(group.transform,false);
 r.sprite=sprite;r.sharedMaterial=all.First(s=>s.name.StartsWith("ManorFloorTile")).targets[0].sharedMaterial;
 r.sortingOrder=-1;r.color=new Color(.73f,.67f,.69f,1);
 float scale=Mathf.Min(width/sprite.bounds.size.x,3.35f/sprite.bounds.size.y);
 r.transform.localScale=Vector3.one*scale;
 r.transform.localPosition=new Vector3(x-sprite.bounds.center.x*scale,y+(sprite.pivot.y-bottom)*scale/sprite.pixelsPerUnit,0);
 Object.DestroyImmediate(tex);
 }
 if(room==1){
 Put("Bookcase",1,0,2.6f);Put("Armchair",3.5f,0,1.8f);Put("Table",19,0,2.6f);Put("Chair",21,0,1.3f);Put("Wardrobe",28,0,2.3f);
 Put("Bench",48,16,2.6f);Put("Bookcase",80,16,2);Put("Armchair",119,16,1.7f);
 }else if(room==2){
 Put("Bench",1,0,2.7f);Put("Wardrobe",9,0,2);Put("Table",34,8,3);Put("Chair",36.5f,8,1.4f);Put("Sideboard",54,17,2.6f);
 Put("Bed",67,14,4);Put("Armchair",74,14,1.8f);Put("Bookcase",85,23,2.3f);Put("Bench",112,29,3);
 }else{
 Put("Armchair",-9,0,1.7f);Put("Bench",12,0,3);Put("Wardrobe",-13,14,2);Put("Sideboard",1,14,2.6f);
 Put("Table",19,14,3);Put("Chair",21.6f,14,1.4f);Put("Bookcase",30,14,2.5f);Put("Bench",1,27,3);Put("Armchair",38,27,1.8f);Put("Sideboard",46,37.2f,2.5f);
 }
 DressWalls(root,room);
 }
 static Rect Box(Renderer r,float pad=0){
  var b=r.bounds;
  return Rect.MinMaxRect(b.min.x-pad,b.min.y-pad,b.max.x+pad,b.max.y+pad);
 }
 public static void DressWalls(GameObject root,int room){
  var skins=root.GetComponentsInChildren<ManorSkin>(true);
  var solids=skins.Where(s=>s.kind==ManorSkin.Kind.Surface||s.kind==ManorSkin.Kind.Haunted).ToArray();
  var platforms=solids.Select(s=>Box(s.targets[0],.12f)).ToList();
  var blocked=platforms.ToList();
  foreach(var s in skins){
   if(s.kind==ManorSkin.Kind.Haunted)blocked.Add(Box(s.targets[0],2.2f));
   if(s.kind==ManorSkin.Kind.Lamp||s.kind==ManorSkin.Kind.Gate||s.kind==ManorSkin.Kind.Cable)
    foreach(var r in s.targets)blocked.Add(Box(r,.35f));
   if(s.name.StartsWith("Rays /"))s.gameObject.SetActive(false);
   if(s.name.StartsWith("ManorBeamHorizontal")&&s.targets[0].bounds.size.x<6){
    s.gameObject.SetActive(false);continue; // old procedural window sill
   }
   if(s.name.StartsWith("Manor")||s.name.StartsWith("WebCorner")){
    if(!s.name.StartsWith("ManorWallpaper"))foreach(var r in s.targets)blocked.Add(Box(r,.1f));
   }
  }
  foreach(var r in root.GetComponentsInChildren<SpriteRenderer>(true))
   if(r.transform.parent.name.StartsWith("Actual painting")||r.name.StartsWith("Wreckage support"))blocked.Add(Box(r,.3f));
  var furniture=root.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Furnishings / fixed floors only");
  foreach(var r in furniture.GetComponentsInChildren<SpriteRenderer>(true)){
   var b=Box(r);
   bool under=platforms.Any(p=>p.xMin<b.xMax+.25f&&p.xMax>b.xMin-.25f&&p.yMax>b.yMin+.5f&&p.yMin<b.yMax+7);
   if(under||blocked.Any(p=>p.Overlaps(new Rect(b.xMin,b.yMin+.25f,b.width,b.height-.25f))))r.gameObject.SetActive(false);
   else blocked.Add(Box(r,.2f));
  }
  var limits=room==1?new Rect(-6,-7,134,39):room==2?new Rect(-5,-6,129,47):new Rect(-24,-6,83,48);
  bool Free(Rect b)=>limits.Contains(b.min)&&limits.Contains(b.max)&&!blocked.Any(p=>p.Overlaps(b));
  foreach(var w in skins.Where(s=>s.name.StartsWith("Window casing"))){
   var layers=w.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>!r.name.Contains("MoonBeam")).ToArray();
   var bounds=layers[0].bounds;
   foreach(var r in layers)bounds.Encapsulate(r.bounds);
   bool placed=false;
   foreach(float dy in new[]{0f,1f,-1f,2f,-2f,3f,-3f,4f})
   {
    foreach(float dx in new[]{0f,2f,-2f,3.5f,-3.5f}){
     var b=new Rect((Vector2)bounds.min+new Vector2(dx-.3f,dy-.3f),(Vector2)bounds.size+Vector2.one*.6f);
     if(!Free(b))continue;
     w.transform.position+=new Vector3(dx,dy,0);
     blocked.Add(b);placed=true;break;
    }
    if(placed)break;
   }
   if(!placed)w.gameObject.SetActive(false);
  }
  var trim=new GameObject("Wall trim / decorative only").transform;
  trim.SetParent(root.transform,false);
  var renderers=root.GetComponentsInChildren<SpriteRenderer>(true);
  var post=renderers.First(r=>r.name=="ColumnModule");
  var rail=renderers.First(r=>r.name=="BeamHorizontal");
  var web=renderers.First(r=>r.name=="WebLargeLeft");
  void Detail(SpriteRenderer source,float x,float y,float width,float height,bool flip=false){
   var r=new GameObject("Inset "+source.name).AddComponent<SpriteRenderer>();
   r.transform.SetParent(trim,false);r.sprite=source.sprite;r.sharedMaterial=source.sharedMaterial;
   r.sortingOrder=-24;r.color=new Color(.53f,.43f,.49f,.54f);
   if(source==web)r.flipX=flip;
   else{r.drawMode=SpriteDrawMode.Tiled;r.size=new Vector2(width,height);}
   r.transform.position+=new Vector3(x,y,0)-r.bounds.center;
  }
  int i=room;
  foreach(var wall in skins.Where(s=>s.name.StartsWith("ManorWallpaper"))){
   Vector2 c=wall.targets[0].bounds.center;
   foreach(int side in new[]{-1,1}){
    int variant=(++i*7+i/3)%5;
    float x=c.x+side*3.5f,y=c.y+(variant%2==0?1.6f:-1.4f);
    var area=new Rect(x-1.5f,y-2,3,4);
    if(!Free(area))continue;
    Detail(post,x-1.15f,y,.35f,3.5f);
    Detail(post,x+1.15f,y,.35f,3.5f);
    Detail(rail,x,y+1.65f,2.5f,.25f);
    if(variant%2==0)Detail(rail,x,y-1.65f,2.5f,.25f);
    if(variant==1||variant==3)Detail(web,x,y+.52f,2,2,side>0);
    blocked.Add(area);
   }
  }
 }
}}
