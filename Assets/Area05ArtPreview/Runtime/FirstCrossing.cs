using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Area05ArtPreview {
// Pixel coordinates use the shoreline as y=0 and increase downwards.
// Every sprite is attached to an era-specific visual group, never to the solids.
internal sealed class FirstCrossing {
 const int Ppu=16;
 const int Ink=0x322631,Shadow=0x513635,Wood=0x88543a,Sun=0xc88349,Edge=0xf4bf75;
 const int Rope=0xa87649,Twine=0xe0ae69,Iron=0x394053,Metal=0x93939a;
 readonly List<Sprite> generated=new List<Sprite>();
 readonly SpriteRenderer source,deck;
 sealed class Canvas {
  readonly Color32[] pixels;
  readonly int width,height,top;
  readonly bool cold;
  public Canvas(int w,int h,int origin,bool winter){
   width=w;height=h;top=origin;cold=winter;pixels=new Color32[w*h];
  }
  public void Pixel(int x,int y,int color){
   int row=height-1-y-top;
   if(x<0||x>=width||row<0||row>=height)return;
   int r=color>>16,g=(color>>8)&255,b=color&255;
   if(cold){r=r*7/10+13;g=g*7/10+17;b=b*7/10+29;}
   pixels[row*width+x]=new Color32((byte)r,(byte)g,(byte)b,255);
  }
  public void Fill(int x,int y,int w,int h,int c){
   for(int j=0;j<h;j++)for(int i=0;i<w;i++)Pixel(x+i,y+j,c);
  }
  public void Line(int x,int y,int endX,int endY,int color){
   int n=Mathf.Max(1,Mathf.Abs(endX-x),Mathf.Abs(endY-y));
   for(int i=0;i<=n;i++)Pixel(x+Mathf.RoundToInt((endX-x)*i/(float)n),y+Mathf.RoundToInt((endY-y)*i/(float)n),color);
  }
  public void Cord(int x,int y,int endX,int endY,int sag){
   int n=Mathf.Max(1,Mathf.Abs(endX-x),Mathf.Abs(endY-y));
   for(int i=0;i<=n;i++){
    float u=(float)i/n;
    int a=Mathf.RoundToInt(Mathf.Lerp(x,endX,u)),b=Mathf.RoundToInt(Mathf.Lerp(y,endY,u)+4*sag*u*(1-u));
    Pixel(a,b+1,Ink);Pixel(a,b,i%5==0?Rope:Twine);
   }
  }
  public void Post(int centre){
   int x=centre-3;
   Fill(x,-23,7,27,Ink);Fill(x+1,-22,5,25,Shadow);
   Fill(x+1,-21,3,24,Wood);Fill(x+1,-21,1,16,Sun);
   Fill(x,-23,7,2,Sun);Fill(x+1,-23,5,1,Edge);
   Fill(x,-7,7,4,Iron);Fill(x+1,-7,5,1,Metal);Pixel(x+3,-5,Metal);
   for(int i=0;i<3;i++){
    Line(x-1,-18+i*2,x+7,-19+i*2,Ink);
    Line(x-1,-19+i*2,x+7,-20+i*2,i==1?Rope:Twine);
   }
   if(cold){Fill(x-1,-24,9,2,0xc2dbeb);Fill(x,-25,6,2,0xfaffff);}
  }
  public Sprite Finish(string name,bool right){
   var tex=new Texture2D(width,height,TextureFormat.RGBA32,false){name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
   if(right)for(int y=0;y<height;y++)System.Array.Reverse(pixels,y*width,width);
   tex.SetPixels32(pixels);tex.Apply(false,true);
   var s=Sprite.Create(tex,new Rect(0,0,width,height),new Vector2(right?1:0,1f-(float)top/height),Ppu,0,SpriteMeshType.FullRect);
   s.name=name;return s;
  }
 }
 static Sprite Broken(bool right){
  var c=new Canvas(64,96,28,true);
  int breakX=right?27:22;
  int tip=right?44:38;
  c.Cord(4,-18,tip,14,right?10:7);
  c.Cord(tip,14,tip+5,32,5);
  c.Line(tip+5,32,tip+3,36,Rope);c.Line(tip+5,32,tip+7,35,Twine);
  c.Cord(4,-14,breakX+2,10,9);
  c.Post(4);
  // Short anchored timber, downward rake, and a splintered cross-section.
  for(int x=0;x<=breakX+3;x++){
   int y=1+(x*x)/(breakX*4);
   for(int j=0;j<9;j++){
    if(x>breakX+new[]{1,0,-2,2,3,-1,1,0,-3}[j])continue;
    int color=j==0?Sun:j==1?Wood:j==2||j==7?Ink:j==8?Shadow:j==4?Wood:Shadow;
    if(x==10||x==11)color=Ink;
    if(x>breakX-3&&j%3==0)color=Edge;
    c.Pixel(x,y+j,color);
   }
  }
  c.Fill(1,4,6,3,Iron);c.Fill(2,4,4,1,Metal);c.Pixel(4,6,Metal);
  c.Line(breakX-6,7,breakX+1,10,Ink);
  // The snapped underside is still tethered. Leave the real return foothold clear.
  int k=right?5:0;
  c.Cord(breakX-1,10,tip-2,28,7);
  for(int j=0;j<24;j++){
   int x=breakX-1+(j*(right?6:9))/16,y=9+j;
   c.Fill(x,y,7,1,Ink);c.Fill(x+1,y,5,1,Wood);c.Pixel(x+1,y,Sun);c.Pixel(x+5,y,Shadow);
   if(j==8||j==9||j==17)c.Fill(x,y,7,1,Shadow);
  }
  c.Line(31+k,31,33+k,36,Wood);c.Line(33+k,31,35+k,34,Shadow);
  c.Cord(tip,14,tip-2,27,1);
  for(int j=0;j<13;j++){
   int x=tip+1-j/3;
   c.Fill(x,15+j,5,1,Ink);c.Fill(x+1,15+j,3,1,Wood);c.Pixel(x+1,15+j,Sun);
  }
  c.Fill(tip,16,7,1,Twine);c.Fill(tip,18,6,1,Rope);
  return c.Finish(right?"East broken span":"West broken span",right);
 }
 static Sprite Complete(int width){
  var c=new Canvas(width,40,26,false);
  int last=4;
  for(int i=0;i<=12;i++){
   int x=4+Mathf.RoundToInt((width-9)*i/12f);
   if(i>0){
    c.Cord(last,-17,x,-17,4+i%2);
    int middle=(last+x)/2;
    c.Line(middle,-13,middle,0,Shadow);c.Line(middle+1,-13,middle+1,0,Twine);
    c.Line(last+2,10,last+11,4,Shadow);c.Line(x-2,10,x-11,4,Shadow);
   }
   c.Post(x);last=x;
  }
  var rng=new System.Random(51037);
  int cursor=0,previous=-1;
  while(cursor<width){
   int len=rng.Next(10,17),v;
   do{v=rng.Next(6);}while(v==previous);
   previous=v;
   int hue=new[]{0x97603d,0xaa6940,0x9f6443,0x865037,0xb57448,0x89523c}[v];
   c.Fill(cursor,0,len,9,Ink);
   c.Fill(cursor,0,len,1,Edge);
   c.Fill(cursor,1,len-1,1,Sun);
   c.Fill(cursor,2,len-1,4,hue);
   c.Fill(cursor,6,len,2,Shadow);
   c.Fill(cursor+2,3+v%2,len-6,1,v%3==0?Sun:Wood);
   c.Pixel(cursor+1,2,Shadow);c.Pixel(cursor+len-3,2,Shadow);
   cursor+=len;
  }
  for(int i=0;i<=12;i++){
   int x=4+Mathf.RoundToInt((width-9)*i/12f);
   c.Fill(x-2,1,5,9,Ink);c.Fill(x-1,1,3,8,Iron);
   c.Pixel(x,2,Metal);c.Pixel(x,7,Metal);
  }
  return c.Finish("Oak crossing",false);
 }
 SpriteRenderer Place(Transform group,Sprite art,Vector3 at,int order){
  generated.Add(art);
  var r=new GameObject(art.name).AddComponent<SpriteRenderer>();
  r.transform.SetParent(group,false);r.transform.position=at;r.sprite=art;r.sortingOrder=order;
  return r;
 }
 public FirstCrossing(SpriteRenderer original,Transform snow,Transform past){
  source=original;
  var box=source.GetComponentInParent<BoxCollider2D>();
  // The collider can be disabled in winter; use its local geometry, not Collider.bounds.
  var point=box.offset+Vector2.up*box.size.y*.5f;
  var left=box.transform.TransformPoint(point-Vector2.right*box.size.x*.5f);
  var right=box.transform.TransformPoint(point+Vector2.right*box.size.x*.5f);
  Place(snow,Broken(false),left,-3);
  Place(snow,Broken(true),right,-3);
  deck=Place(past,Complete(Mathf.RoundToInt((right.x-left.x)*Ppu)),left,source.sortingOrder);
 }
 public void Sync(){deck.enabled=source.enabled&&source.gameObject.activeInHierarchy;deck.sortingOrder=source.sortingOrder;}
 public void Dispose(){foreach(var sprite in generated){Object.Destroy(sprite.texture);Object.Destroy(sprite);}}
}
}
