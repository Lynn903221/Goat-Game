using System.Collections.Generic;
using UnityEngine;
namespace Area05ArtPreview {
// Only sprite data is replaced. Source renderers retain their transforms, sorting,
// animated visibility, property blocks and collider relationships.
public sealed class SurfaceMix {
 enum MaterialKind { None, River, Depth, Ice, Frost, Snow, Grass, Brick, Post, Lintel, Deck, Timber, Rope, Bank }
 struct Patch {
  public SpriteRenderer r;
  public Sprite original,mixed;
  public Vector2 size;
  public SpriteDrawMode mode;
 }
 readonly List<Patch> items=new List<Patch>();
 readonly Dictionary<MaterialKind,int[,]> layouts=new Dictionary<MaterialKind,int[,]>();
 public int Count=>items.Count;
 static MaterialKind Kind(SpriteRenderer r){
  switch(r.sprite.name){
   case "FrozenRiver_M15":return r.GetComponent<FifthSkin>()?MaterialKind.River:MaterialKind.Depth;
   case "IceBlockClear_M15":case "IceBlockCrack_M15":case "IceBlockFrost_M15":return MaterialKind.Ice;
   case "IceFloorClear_M15":case "IceFloorFrost_M15":return MaterialKind.Frost;
   case "SnowMiddle":case "SnowLeft":case "SnowRight":return MaterialKind.Snow;
   case "GrassMiddle":case "GrassLeft":case "GrassRight":return MaterialKind.Grass;
   case "StoneFill":return MaterialKind.Brick;
   case "DamPost":return MaterialKind.Post;
   case "DamLintel":return MaterialKind.Lintel;
   case "BridgeDeckMiddle":return MaterialKind.Deck;
   case "WeatheredWoodPlatform_0":return MaterialKind.Timber;
   case "BridgeMiddle":return MaterialKind.Rope;
   case "GrassFill":return r.name=="Rock"&&r.transform.parent.name=="Stream ledge"?MaterialKind.Bank:MaterialKind.None;
   default:return MaterialKind.None;
  }
 }
 static Color32 Ink(int hex,int light=0,int a=255)=>new Color32((byte)Mathf.Clamp((hex>>16)+light,0,255),(byte)Mathf.Clamp(((hex>>8)&255)+light,0,255),(byte)Mathf.Clamp((hex&255)+light,0,255),(byte)a);
 static int Mod(int v,int n)=>((v%n)+n)%n;
 static int Div(int v,int n)=>(v-Mod(v,n))/n;
 static int Noise(int x,int y){
  unchecked{uint h=(uint)(x*1181783497+y*1327217885);h^=h>>15;h*=0x85ebca6bu;return (int)((h^(h>>13))&0x7fffffff);}
 }
 static int Variant(int[,] layout,int x,int y)=>layout[Div(x,16)&31,Div(y,16)&31];
 // A continuous field of sloped facets. The glints have separate anchors,
 // so no tile has an obligatory border, crack or highlight.
 static Color32 Crystal(int x,int y,int depth,int[,] layout,MaterialKind kind){
  bool river=kind==MaterialKind.River||kind==MaterialKind.Depth;
  bool deep=kind==MaterialKind.Depth;
  int step=river?29:19;
  int gx=Div(x,step),gy=Div(y,step);
  int best=int.MaxValue,light=0;
  for(int j=gy-1;j<=gy+1;j++)for(int i=gx-1;i<=gx+1;i++){
   int seed=Noise(i+117,j-207);
   int u=x-i*step-step/5-seed%(step*3/5);
   int v=y-j*step-step/5-(seed>>7)%(step*3/5);
   int axis=(seed>>16)%9-4;
   int a=Mathf.Abs(u*9+v*axis),b=Mathf.Abs(v*10-u*(river?2:axis));
   int distance=Mathf.Max(a,b)+Mathf.Min(a,b)*(2+seed%5)/8;
   if(distance>=best)continue;
   best=distance;
   light=((seed>>10)%21)-10;
   if(v*7-u*axis>step*(1+seed%3))light+=river?6:11;
   if(u*6+v*axis< -step*2)light-=5;
  }
  int k=Variant(layout,x,y);
  int dx=Mod(x,16),dy=Mod(y,16);
  int px=3+(k*3)%7,py=3+(k*5)%10;
  if(dx>=px&&dx<px+2+k%5&&dy==py+(dx-px)/(river?6:3))light+=deep?12:31;
  if(!river&&k%3==0&&dx>2&&dx<12&&dy==4+(dx-2)/2+(dx>7?2:0))light-=17;
  if(deep)return Ink(0x477fa4,light-depth/7,247);
  if(depth==0)return Ink(river?0xdaf8ff:0xd4f4fa,0,249);
  if(depth==1)return Ink(river?0x9bdce8:0xa9dce9,light,246);
  if(river)return Ink(0x488cad,light+Mathf.Max(0,11-depth)*2,237);
  return Ink(kind==MaterialKind.Ice?0x7ec2dc:0x90c5d8,light,248);
 }
 static Color32 Cap(int x,int depth,int row,int[,] layout,bool snow){
  int k=Variant(layout,x,row),dx=Mod(x,16);
  int lip=4+(k%3)+(Mathf.Abs(dx-(3+k))<3?2:0);
  int tint=Noise(Div(x+depth/3,7),row)%11-5;
  if(depth<2)return Ink(snow?0xe4f5ff:0x779461,tint);
  if(depth<lip)return Ink(snow?0xb8d6e9:0x587658,tint);
  if(depth==lip)return Ink(snow?0x829fb9:0x475745,tint);
  int face=Div(x+depth/2,12);
  return Ink(snow?0x597692:0x5b4f5a,(Noise(face,row)%15)-8+(depth<lip+3?6:0));
 }
 static Color32 Masonry(int x,int y,int d,int dx,int[,] layout,MaterialKind kind){
  bool pier=kind==MaterialKind.Post,lintel=kind==MaterialKind.Lintel,deck=kind==MaterialKind.Deck;
  if(pier&&(dx<4||dx>11)||deck&&d>7||lintel&&d>5&&dx>2&&dx<13)return default;
  int row=Div(y,7),shift=Noise(row,29)%15;
  int k=Variant(layout,x,y);
  int local=Mod(x+shift,17),level=Mod(y,7);
  bool seam=level==0||local==0;
  int light=Noise(Div(x+shift,17),row)%18-9;
  if(level==5&&local>2&&local<7+k)light+=9;
  if(level==2&&local>9&&local<12+k%4)light-=8;
  if(pier){
   int q=Mod(y+Noise(Div(x,16),3)%9,13);
   seam=q==0;
   light=(Noise(x/16,Div(y,13))%17)-8+(dx<6?16:dx>9?-18:0);
   if(dx==4+k%6&&q==3+k%5)light+=23;
   if(q==1&&dx<8+k%4)light+=12;
   if(q>5&&q<9&&dx==5+k%5+(q-6)/2)light-=14;
  }
  if(!pier&&d==0)return Ink(0xc3bba4,light);
  if(!pier&&d==1)return Ink(0xa19887,light);
  return seam?Ink(0x4b4546):Ink(0x827974,light);
 }
 static Color32 Wood(int x,int d,int row,int[,] layout,bool bridge){
  int k=Variant(layout,x,row);
  int post=Mod(x,32);
  if(bridge&&d<23){
   if(d>9&&post>=14&&post<=16)return Ink(d==13||d==15?0xd1a068:post==14?0xad8055:0x67452f);
   if(d>12&&post==0)return Ink(0x855535);
   int rope=11+Mathf.Abs(post-15)/7;
   if(d==rope||d==rope+1)return Ink(d==rope?0xb38553:0x6e4930);
   return default;
  }
  if(bridge)d-=23;
  if(d>(bridge?5:7))return default;
  int pl=Div(x,12),q=Mod(x,12);
  int tint=Noise(pl,row)%19-9;
  if(d==(bridge?5:7)||q==0)return Ink(0x51382e);
  if(d==0)return Ink(0xd7aa70,tint);
  if(d==1&&q==2)return Ink(0x644434);
  if(d==2+k%3&&q>1&&q<4+k)return Ink(0x885231,tint);
  return Ink(d<4?0xab7146:0x785038,tint);
 }
 public SurfaceMix(Transform root){
  foreach(var r in root.GetComponentsInChildren<SpriteRenderer>(true)){
   if(!r.sprite)continue;
   var kind=Kind(r);if(kind==MaterialKind.None)continue;
   var old=r.sprite;var pivot=old.pivot/old.rect.size;
   Vector2 size=r.drawMode==SpriteDrawMode.Simple?(Vector2)old.bounds.size:r.size;
   var min=(Vector2)r.transform.position-Vector2.Scale(size,pivot);
   int left=Mathf.RoundToInt(min.x*16),bottom=Mathf.RoundToInt(min.y*16);
   int w=Mathf.Max(1,Mathf.RoundToInt((min.x+size.x)*16)-left);
   int h=Mathf.Max(1,Mathf.RoundToInt((min.y+size.y)*16)-bottom);
   if(!layouts.TryGetValue(kind,out var layout))layouts.Add(kind,layout=Strata.Layout((int)kind+10));
   var pixels=new Color32[w*h];
   for(int j=0;j<h;j++)for(int i=0;i<w;i++){
    int x=left+i,y=bottom+j,d=h-1-j;
    Color32 c;
    switch(kind){
     case MaterialKind.Ice:case MaterialKind.Frost:case MaterialKind.River:case MaterialKind.Depth:
      c=Crystal(x,y,d,layout,kind);break;
     case MaterialKind.Grass:case MaterialKind.Snow:case MaterialKind.Bank:
      c=Cap(x,d,bottom+h,layout,kind==MaterialKind.Snow);break;
     case MaterialKind.Timber:case MaterialKind.Rope:
      c=Wood(x,d,bottom+h,layout,kind==MaterialKind.Rope);break;
     default:c=Masonry(x,y,d,i,layout,kind);break;
    }
    pixels[j*w+i]=c;
   }
   var tex=new Texture2D(w,h,TextureFormat.RGBA32,false){name="Mix "+kind,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
   tex.SetPixels32(pixels);tex.Apply(false,true);
   var sprite=Sprite.Create(tex,new Rect(0,0,w,h),pivot,16,0,SpriteMeshType.FullRect);
   sprite.name=tex.name;
   items.Add(new Patch{r=r,original=old,mixed=sprite,mode=r.drawMode,size=r.size});
  }
 }
 public void Show(bool on){
  foreach(var p in items)if(p.r){
   p.r.sprite=on?p.mixed:p.original;
   p.r.drawMode=on?SpriteDrawMode.Sliced:p.mode;
   p.r.size=p.size;
  }
 }
 public void Dispose(){
  Show(false);
  foreach(var p in items){Object.Destroy(p.mixed.texture);Object.Destroy(p.mixed);}
 }
}
}
