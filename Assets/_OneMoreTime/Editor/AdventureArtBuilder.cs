using System.IO;
using UnityEditor;
using UnityEngine;
namespace OneMoreTime.EditorTools {
public static class AdventureArtBuilder {
 const string Dir=DemoBuilder.Root+"/Art/Adventure";
 static Texture2D canvas;
 static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
 static void Box(int x,int y,int w,int h,string color){for(int a=x;a<x+w;a++)for(int b=y;b<y+h;b++)if(a>=0&&a<canvas.width&&b>=0&&b<canvas.height)canvas.SetPixel(a,b,C(color));}
 static void Begin(int w,int h){canvas=new Texture2D(w,h,TextureFormat.RGBA32,false);canvas.SetPixels(new Color[w*h]);}
 static Sprite Save(string name){Directory.CreateDirectory(Dir);canvas.Apply();string path=Dir+"/"+name+".png";File.WriteAllBytes(path,canvas.EncodeToPNG());Object.DestroyImmediate(canvas);AssetDatabase.ImportAsset(path);var i=(TextureImporter)AssetImporter.GetAtPath(path);i.textureType=TextureImporterType.Sprite;i.spritePixelsPerUnit=32;i.filterMode=FilterMode.Point;i.mipmapEnabled=false;i.alphaIsTransparency=true;i.textureCompression=TextureImporterCompression.Uncompressed;var settings=new TextureImporterSettings();i.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;i.SetTextureSettings(settings);i.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);}
 public static Sprite Art(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(Dir+"/"+name+".png");
 public static void Generate(){
  Begin(64,16);Box(0,4,64,12,"302e32");Box(1,6,62,9,"81553d");Box(1,13,62,2,"c9945b");Box(0,4,64,2,"4c3630");
  for(int x=0;x<64;x+=16){Box(x,5,1,9,"47352e");Box(x+3,10,10,1,"aa7548");Box(x+6,7,7,1,"5d4031");Box(x+2,5,2,7,"59626a");Box(x+2,11,2,2,"c5bca3");Box(x+2,6,1,1,"252c37");}Box(8,0,5,4,"543e34");Box(50,0,5,4,"543e34");Save("WeatheredWoodPlatform");
  Begin(48,8);Box(0,0,48,4,"333e43");Box(3,3,42,4,"727f78");Box(5,6,38,2,"d5ad64");for(int x=8;x<42;x+=8)Box(x,4,3,2,"4b554f");Save("PressurePlate");
 }
 public static void Wood(Transform parent,Rect rect){var g=new GameObject("Weathered timber");g.transform.SetParent(parent);g.transform.position=new Vector2(rect.center.x,rect.yMax-.25f);var sr=g.AddComponent<SpriteRenderer>();sr.sprite=Art("WeatheredWoodPlatform");sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(rect.width,.5f);sr.sortingOrder=5;}
 public static void ApplyMaterials(GameObject root){
  // Explicit unlit sprite materials keep this room independent of scene lighting.
  string materials=DemoBuilder.Root+"/Generated/AdventureMaterials";Directory.CreateDirectory(materials);AssetDatabase.Refresh();
  foreach(var sr in root.GetComponentsInChildren<SpriteRenderer>(true)){
   if(sr.sprite==null)continue;
   string source=AssetDatabase.GetAssetPath(sr.sprite.texture);string key=AssetDatabase.AssetPathToGUID(source);
   bool grayscale=sr.name=="Grayscale player statue";
   string materialPath=materials+"/Sprite_"+key+(grayscale?"_Grayscale":"")+".mat";
   var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
   if(material==null){material=new Material(Shader.Find(grayscale?"OneMoreTime/Checkpoint Grayscale":"Sprites/Default"));material.mainTexture=sr.sprite.texture;AssetDatabase.CreateAsset(material,materialPath);}
   sr.sharedMaterial=material;
  }
 }

}
}
