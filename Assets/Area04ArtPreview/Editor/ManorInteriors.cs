using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace Area04ArtPreview.EditorTools {
public static class ManorInteriors {
 const string Folder="Assets/Area04ArtPreview/Fabrics/";
 static Sprite Fabric(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(Folder+name+".png");
 static Sprite Boards(int variant){
  string id="Oak"+variant,path=Folder+id+".png";
  if(File.Exists(path))return Fabric(id);
  // Eight world units per repeat. Each mark spans at least two texture pixels.
  var tex=new Texture2D(256,64,TextureFormat.RGBA32,false);
  var random=new System.Random(417+variant*913);
  for(int row=0;row<3;row++){
   int shift=(row*23+variant*17)%128;
   int first=0;
   for(int plank=0;plank<4;plank++){
    int end=plank==3?128:first+random.Next(26,37);
    int shade=random.Next(-4,6);
    int grain=random.Next(3,8);
    for(int u=first;u<end;u++)for(int v=0;v<(row==2?10:11);v++){
     int x=(u+shift)%128,y=row*11+v;
     int k=shade+(v==0?-12:v==1?7:u==first?-9:v==grain&&u>first+5&&u<first+14?4:0);
     var c=new Color32((byte)(62+k),(byte)(39+k),(byte)(37+k),255);
     for(int a=0;a<2;a++)for(int b=0;b<2;b++)tex.SetPixel(x*2+a,y*2+b,c);
    }
    first=end;
   }
  }
  tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
  AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
  var imp=(TextureImporter)AssetImporter.GetAtPath(path);
  imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;
  imp.spritePixelsPerUnit=32;imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;
  imp.textureCompression=TextureImporterCompression.Uncompressed;
  var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);
  settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);imp.SaveAndReimport();
  return Fabric(id);
 }
 static Rect Box(Renderer r,float pad=0)=>Rect.MinMaxRect(r.bounds.min.x-pad,r.bounds.min.y-pad,r.bounds.max.x+pad,r.bounds.max.y+pad);
 public static void Apply(GameObject root,int room){
  var all=root.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.gameObject.activeInHierarchy).ToArray();
  var panel=all.First(r=>r.name=="WainscotTile");
  var oldPanel=panel.sprite;
  var group=new GameObject("Manor / textiles and panelling").transform;
  group.SetParent(root.transform,false);
  SpriteRenderer Add(Sprite sprite,Vector2 centre,int order,Color tint,float scale=1){
   var r=new GameObject(sprite.name).AddComponent<SpriteRenderer>();r.transform.SetParent(group,false);
   r.sprite=sprite;r.sharedMaterial=panel.sharedMaterial;r.color=tint;r.sortingOrder=order;
   r.transform.localScale=Vector3.one*scale;r.transform.position=(Vector3)centre-r.bounds.center;
   return r;
  }
  int index=room;
  foreach(var r in all.Where(r=>r.name.EndsWith("WainscotTile"))){
   var b=r.bounds;r.sprite=Boards(index++%3);r.color=Color.white;
   r.size=b.size;r.transform.position+=b.center-r.bounds.center;
  }
  var wood=all.Where(r=>r.name=="FloorTile").ToArray();
  foreach(var r in wood){
   var b=Box(r);float top=b.yMax+.15f;
   int count=Mathf.FloorToInt((b.width-1)/2);
   if(count<2)continue;
   int cursor=0;
   while(count-cursor>=2){
    int len=Mathf.Min(count-cursor,room==2?3:4);
    for(int k=0;k<len;k++){
     var sprite=Fabric(k==0?"CarpetLeft":k==len-1?"CarpetRight":(cursor+k+room)%4==0?"CarpetTorn":"CarpetMiddle");
     var rug=Add(sprite,new Vector2(b.xMin+1.5f+2*(cursor+k),top-.055f),6,new Color(1.25f,1.04f,1.04f));
     rug.transform.localScale=new Vector3(1,2,1);
     rug.transform.position+=Vector3.up*(top+.025f-rug.bounds.max.y);
    }
    cursor+=len+1;
   }
  }
  var obstacles=all.Where(r=>!r.name.StartsWith("Inset ")&&r.name!="WallpaperTile"&&!r.name.Contains("MoonBeam")&&r.name!="Rain00"&&r.name!="Outside").Select(r=>Box(r,.22f)).ToList();
  var limits=room==1?new Rect(-6,-7,134,39):room==2?new Rect(-5,-6,129,47):new Rect(-24,-6,83,48);
  var colors=new[]{new Color(.57f,.47f,.48f),new Color(.48f,.43f,.58f),new Color(.53f,.49f,.54f)};
  foreach(var wall in all.Where(r=>r.name=="WallpaperTile")){
   var c=(Vector2)wall.bounds.center;
   int bay=Mathf.RoundToInt((c.x-limits.xMin-6)/12),tier=Mathf.RoundToInt((c.y-limits.yMin-6)/12);
   int n=bay+3*tier+room;
   wall.color=colors[room-1]*new Color(1,.94f+.05f*(n%4),.9f+.1f*(n%3),1);
   if(n%4==0){
    var pattern=Add(Fabric("WallpaperPeelingTile"),c,-25,wall.color*new Color(1,1,1,.62f));
    pattern.sortingOrder=wall.sortingOrder+1;
    pattern.drawMode=SpriteDrawMode.Tiled;pattern.size=wall.bounds.size;
    pattern.transform.position+=(Vector3)c-pattern.bounds.center;
   }
   var lining=Add(oldPanel,c+Vector2.down*4.8f,-24,new Color(.44f,.36f,.41f));
   lining.drawMode=SpriteDrawMode.Tiled;lining.size=new Vector2(12,2.4f);
   lining.transform.position+=(Vector3)(c+Vector2.down*4.8f)-lining.bounds.center;
   var cloth=Fabric(new[]{"TapestryGoat","TapestryNarrow","TapestryCrest"}[(bay+2*tier+room-1)%3]);
   float scale=room==2?1.5f:1.25f;
   Vector2 size=(Vector2)cloth.bounds.size*scale;
   foreach(float dx in new[]{0f,-3f,3f,-1.5f,1.5f}){
    bool ok=false;
    foreach(float dy in new[]{2.3f,3.6f,.5f,-1.5f,-3f}){
     var pos=c+new Vector2(dx,dy);
     var rect=new Rect(pos-size*.5f,size);
     if(!limits.Contains(rect.min)||!limits.Contains(rect.max)||obstacles.Any(b=>b.Overlaps(rect)))continue;
     foreach(var trim in all.Where(t=>t.name.StartsWith("Inset ")&&Box(t).Overlaps(rect)))trim.gameObject.SetActive(false);
     Add(cloth,pos,-19,new Color(.84f,.77f,.77f));obstacles.Add(rect);ok=true;break;
    }
    if(ok)break;
   }
  }
 }
}
}
