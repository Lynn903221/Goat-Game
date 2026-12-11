using System.IO;
using UnityEditor;
using UnityEngine;
namespace OneMoreTime.EditorTools {
// Original small pixel sprites. No external artwork or generated GUIDs.
public static class CaveArtBuilder {
 const string Folder="Assets/_OneMoreTime/Art/Cave";
 public static Sprite Get(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(Folder+"/"+name+".png");
 public static void Build(){
  Directory.CreateDirectory(Folder);
  foreach(string name in new[]{"Rock","Mushroom","Crystal","CrystalPlatform","Moss","Fragile","Stalactite","Star","Glow","AmberGlow"}){
   var t=new Texture2D(32,32,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Point;
   for(int y=0;y<32;y++)for(int x=0;x<32;x++){
    Color c=Color.clear;float dx=x-15.5f;
    if(name=="Rock"){int n=(x*37+y*19+x*y*7)%17;c=new Color(.15f+n*.002f,.17f+n*.002f,.23f+n*.003f);if(y==31)c=new Color(.40f,.46f,.54f);if((y%8==0&&x%16>1)||(x+(y/8%2)*8)%16==0)c*=.72f;}
    if(name=="Mushroom"){
     if(y>3&&y<17&&Mathf.Abs(dx)<4)c=new Color(.17f,.48f,.56f);
     if(y>=14&&y<=26&&dx*dx/210f+(y-15)*(y-15)/145f<1)c=y<17?new Color(.12f,.5f,.62f):new Color(.28f,.85f,.88f);
     if(y>=20&&y<24&&x>8&&x<13)c=new Color(.78f,1,1);
     if(y>=16&&y<18&&Mathf.Abs(dx)<12)c=new Color(.65f,1,.94f);
     if(y<5&&Mathf.Abs(dx)<8)c=new Color(.12f,.32f,.40f);
    }
    if(name=="Crystal"||name=="CrystalPlatform"||name=="Fragile"){
     bool platform=name!="Crystal";bool shape=platform?(y>=9&&y<=23&&x>1&&x<30):(y>2&&y<30&&Mathf.Abs(dx)<(y<21?y*.36f:(32-y)*.7f));
     if(shape){c=name=="Fragile"?new Color(.56f,.30f,.72f):new Color(.17f,.62f,.78f);if(x<14)c=name=="Fragile"?new Color(.78f,.51f,.92f):new Color(.44f,.87f,.97f);if(y==23||x==3)c=new Color(.74f,.97f,1);if(name=="Fragile"&&Mathf.Abs(x-(y/4%2==0?15:18))<1)c=new Color(.22f,.15f,.34f);}
    }
    if(name=="Moss"&&y>=20&&y<28-(x%5))c=x%3==0?new Color(.48f,.77f,.35f):new Color(.19f,.40f,.24f);
    if(name=="Stalactite"&&y>1&&Mathf.Abs(dx)<y*.40f){c=x<14?new Color(.65f,.35f,.44f):new Color(.35f,.23f,.34f);if(x<10&&y>20)c=new Color(.87f,.57f,.55f);}
    if(name=="Star"){float angle=Mathf.Atan2(y-15.5f,dx);float r=Mathf.Sqrt(dx*dx+(y-15.5f)*(y-15.5f));if(r<7+5*Mathf.Cos(angle*5))c=new Color(1,.79f,.3f);}
    if(name=="Glow"||name=="AmberGlow"){float r=Mathf.Sqrt(dx*dx+(y-15.5f)*(y-15.5f))/16;c=name=="AmberGlow"?new Color(1,.62f,.2f,Mathf.Pow(Mathf.Max(0,1-r),2)*.32f):new Color(.15f,.8f,.85f,Mathf.Pow(Mathf.Max(0,1-r),2)*.16f);}
    t.SetPixel(x,y,c);
   }
   t.Apply();string path=Folder+"/"+name+".png";File.WriteAllBytes(path,t.EncodeToPNG());Object.DestroyImmediate(t);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
   var im=(TextureImporter)AssetImporter.GetAtPath(path);im.textureType=TextureImporterType.Sprite;im.spritePixelsPerUnit=32;var settings=new TextureImporterSettings();im.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;im.SetTextureSettings(settings);im.filterMode=FilterMode.Point;im.mipmapEnabled=false;im.alphaIsTransparency=true;im.textureCompression=TextureImporterCompression.Uncompressed;im.SaveAndReimport();
  }
 }
}
}
