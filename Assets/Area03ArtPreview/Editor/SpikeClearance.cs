using UnityEngine;
using UnityEditor;
using System.IO;
namespace Area03ArtPreview.EditorTools {
 public static class SpikeClearance {
  // World-space cutouts confined to the depth layer. Retain the roof beneath upper shelves.
  public static int Cut(Color32[] pixels,int width,int n,int left,int bottom){
   int changed=0;
   void Pit(float x0,float x1,float y,float ceiling){
    for(int x=Mathf.RoundToInt(x0*32)-left;x<Mathf.RoundToInt(x1*32)-left;x++)
    for(int j=Mathf.RoundToInt(y*32)-bottom;j<Mathf.RoundToInt(ceiling*32)-bottom;j++){
     int k=j*width+x;
     if(pixels[k].a==0)continue;
     pixels[k]=default;changed++;
    }
   }
   switch(n){
    case 1:
     Pit(31,41,3,8.25f);Pit(38,41,8.25f,11.25f);
     Pit(55,58,14,18.5f);Pit(58,60,14,15.75f);
     Pit(82,83,16,18);Pit(83,84,16,16.75f);break;
    case 2:
     Pit(21,26,4,9.25f);Pit(40,45,21,23.25f);
     Pit(63,73,17,21.25f);break;
    case 3:
     Pit(8,20,-5,-.75f);Pit(19.3f,19.85f,12,13);
     Pit(55,60,1,5.25f);Pit(55,58,5.25f,8);break;
   }
   return changed;
  }
  public static string Apply(){
   string report="";
   for(int n=1;n<=3;n++){
    var path="Assets/Area03ArtPreview/RockRevision/PNG/Room0"+n+"_JoinedStrata.png";
    var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes(path));
    var data=tex.GetPixels32();int count=Cut(data,tex.width,n,-6*32,-20*32);
    report+=n+"="+count+" ";
    if(count>0){tex.SetPixels32(data);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());AssetDatabase.ImportAsset(path);}
    Object.DestroyImmediate(tex);
   }
   return report;
  }
 }
}
