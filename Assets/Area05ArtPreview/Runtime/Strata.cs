using System.Collections.Generic;
using UnityEngine;

namespace Area05ArtPreview {
// A shared world-space pattern, cropped to the exact rectangles of the authored banks.
// The second copy on each axis lets fractional banks straddle the repeat boundary.
public sealed class Strata {
 const int Cells=32, Ppu=16, Period=Cells*Ppu;
 struct Patch {
  public SpriteRenderer renderer;
  public Sprite original, replacement;
  public Vector2 size;
  public SpriteDrawMode mode;
 }
 readonly List<Patch> patches=new List<Patch>();
 readonly Texture2D[] atlas=new Texture2D[2];
 public int Count=>patches.Count;
 static int Wrap(int v,int n)=>(v%n+n)%n;
 static uint Hash(int x,int y,int seed){
  unchecked{
   uint h=(uint)(x*73856093 ^ y*19349663 ^ seed*83492791);
   h=(h^(h>>16))*0x7feb352dU;h=(h^(h>>15))*0x846ca68bU;
   return h^(h>>16);
  }
 }
 public static int[,] Layout(int era){
  var map=new int[Cells,Cells];
  for(int y=0;y<Cells;y++)for(int x=0;x<Cells;x++){
   int v=(int)(Hash(x,y,91+era)&7);
   while((x>0&&v==map[x-1,y])||(y>0&&v==map[x,y-1])||
         (x==Cells-1&&v==map[0,y])||(y==Cells-1&&v==map[x,0])||
         (x>1&&v==map[x-2,y])||(y>1&&v==map[x,y-2]))v=(v+3)&7;
   map[x,y]=v;
  }
  return map;
 }
 // Eight different proportions, shear angles and bevels. Shared polygon edges
 // are chosen once per pixel, including across neighbouring renderer seams.
 static readonly int[] Skew={-3,1,4,-1,2,-4,0,3};
 static readonly int[] Height={10,14,8,12,10,9,15,11};
 static readonly int[] Facet={4,2,5,3,6,3,2,4};
 struct Rock {public int x,y,kind,shade;}
 static Texture2D Bake(int era){
  var map=Layout(era);
  var seeds=new Rock[Cells+2,Cells+2];
  for(int j=-1;j<=Cells;j++)for(int i=-1;i<=Cells;i++){
   int x=Wrap(i,Cells),y=Wrap(j,Cells);
   uint h=Hash(x,y,37+era);int kind=map[x,y];
   seeds[i+1,j+1]=new Rock{x=i*Ppu+3+(int)(h%11),y=j*Ppu+3+(int)((h>>5)%11),kind=kind,shade=(int)((h>>11)%15)-7};
  }
  var pixels=new Color32[Period*Period*4];
  for(int y=0;y<Period;y++)for(int x=0;x<Period;x++){
   int gx=x/Ppu,gy=y/Ppu,best=int.MaxValue,shade=0;
   for(int j=gy;j<=gy+2;j++)for(int i=gx;i<=gx+2;i++){
    Rock s=seeds[i,j];int k=s.kind;
    int dy=y-s.y,dx=x-s.x;
    int a=Mathf.Abs(dx*10+dy*Skew[k]),b=Mathf.Abs(dy)*Height[k];
    int d=Mathf.Max(a,b)+(Mathf.Min(a,b)*Facet[k])/8;
    if(d>=best)continue;
    best=d;
    int slope=dy*8+dx*Skew[(k+2)&7];
    shade=s.shade+(slope>Facet[k]*6?9:slope< -28?-8:0);
    if(dx>3&&slope<8)shade-=4;
   }
   // Broad mineral colour changes over multiple units, with no per-tile border.
   int macro=Mathf.RoundToInt(3*Mathf.Sin((x+2*y)*Mathf.PI*2/Period)+4*Mathf.Cos((2*x-y)*Mathf.PI*2/Period));
   int v=shade+macro;
   var c=era==0?new Color32((byte)(87+v),(byte)(115+v),(byte)(144+v),255):
    new Color32((byte)(91+v),(byte)(78+v),(byte)(89+v),255);
   int n=x+y*Period*2;
   pixels[n]=pixels[n+Period]=pixels[n+Period*Period*2]=pixels[n+Period+Period*Period*2]=c;
  }
  var tex=new Texture2D(2*Period,2*Period,TextureFormat.RGBA32,false);
  tex.name=era==0?"Frost rock":"Sakura bedrock";
  tex.filterMode=FilterMode.Point;tex.wrapMode=TextureWrapMode.Clamp;
  tex.SetPixels32(pixels);tex.Apply(false,true);return tex;
 }
 public Strata(Transform root){
  foreach(var r in root.GetComponentsInChildren<SpriteRenderer>(true)){
   if(!r.sprite||!r.name.EndsWith(" fill")||r.drawMode!=SpriteDrawMode.Tiled)continue;
   int era=r.sprite.name=="SnowFill"?0:r.sprite.name=="GrassFill"?1:-1;
   if(era<0)continue;
   if(!atlas[era])atlas[era]=Bake(era);
   var min=(Vector2)r.transform.position-r.size*.5f;
   int x=Mathf.RoundToInt(min.x*Ppu),y=Mathf.RoundToInt(min.y*Ppu);
   var rect=new Rect(Wrap(x,Period),Wrap(y,Period),Mathf.RoundToInt((min.x+r.size.x)*Ppu)-x,Mathf.RoundToInt((min.y+r.size.y)*Ppu)-y);
   var sprite=Sprite.Create(atlas[era],rect,Vector2.one*.5f,Ppu,0,SpriteMeshType.FullRect);
   sprite.name=atlas[era].name+" / "+r.name;
   patches.Add(new Patch{renderer=r,original=r.sprite,replacement=sprite,mode=r.drawMode,size=r.size});
  }
 }
 public void Show(bool value){
  foreach(var p in patches)if(p.renderer){
   p.renderer.sprite=value?p.replacement:p.original;
   p.renderer.drawMode=value?SpriteDrawMode.Sliced:p.mode;
   p.renderer.size=p.size;
  }
 }
 public void Dispose(){
  Show(false);
  foreach(var p in patches)Object.Destroy(p.replacement);
  foreach(var t in atlas)if(t)Object.Destroy(t);
 }
}
}
