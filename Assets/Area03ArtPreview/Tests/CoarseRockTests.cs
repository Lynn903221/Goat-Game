#if UNITY_EDITOR
using System;using System.IO;using System.Linq;using NUnit.Framework;using UnityEngine;using UnityEditor;
namespace Area03ArtPreview.Tests{public class CoarseRockTests{
 Texture2D Load(string f){var t=new Texture2D(2,2,TextureFormat.RGBA32,false);ImageConversion.LoadImage(t,File.ReadAllBytes(f));return t;}
 [Test]public void SixVariantsShareXYEdgesAndStableDistributionHasNoAdjacentRepeats(){var root="Assets/Area03ArtPreview/CoarseRockRevision/PNG/";var all=Enumerable.Range(0,6).Select(i=>Load(root+"RockMass"+i+".png")).ToArray();try{foreach(var t in all){Assert.AreEqual(64,t.width);Assert.AreEqual(64,t.height);Assert.LessOrEqual(t.GetPixels32().Distinct().Count(),5);for(int i=0;i<64;i++){Assert.AreEqual(all[0].GetPixel(0,i),t.GetPixel(63,i));Assert.AreEqual(all[0].GetPixel(i,0),t.GetPixel(i,63));}var path=root+t.name;}
 var type=Type.GetType("Area03ArtPreview.EditorTools.CoarseRockRevision, Area03ArtPreview.Editor");Assert.NotNull(type);var method=type.GetMethod("Choice");Func<int,int,int> choose=(x,y)=>(int)method.Invoke(null,new object[]{x,y});for(int y=-10;y<22;y++)for(int x=-3;x<57;x++){int v=choose(x,y);Assert.AreEqual(v,choose(x,y));Assert.AreNotEqual(v,choose(x+1,y));Assert.AreNotEqual(v,choose(x,y+1));}
 for(int i=1;i<6;i++)CollectionAssert.AreNotEqual(all[0].GetPixels32(),all[i].GetPixels32());}finally{foreach(var t in all)UnityEngine.Object.DestroyImmediate(t);}}
 [Test]public void GroundedSpikeStrataAndRoofSilhouettesKeepTheirAlphaMasks(){
  const string root="Assets/Area03ArtPreview/";
  // 7d554ce fills below spikes and cuts pits. Pin alpha only, in Unity bottom-up order.
  var masks=new[]{
   "2af02f03a62ffca135cb9ade60381608d56a5e28d01e17ce3cdf18b9fd0663cb",
   "2f6dc1f2cf8d564eee9ce056ca281415e2950d1c53700878ed964a536c93e211",
   "72b64997559efe5e742b65040caaefce5c8e9a102885474077c5df823b9abe65"
  };
  using(var sha=System.Security.Cryptography.SHA256.Create()){
   for(int n=1;n<=3;n++){
    var before=Load(root+"CoarseRockRevision/ReviewOnly_PreviousTexture/Room0"+n+"_JoinedStrata.png");
    var after=Load(root+"RockRevision/PNG/Room0"+n+"_JoinedStrata.png");
    try{
     Assert.AreEqual(before.width,after.width);Assert.AreEqual(before.height,after.height);
     var hash=sha.ComputeHash(after.GetPixels32().Select(p=>p.a).ToArray());
     Assert.AreEqual(masks[n-1],BitConverter.ToString(hash).Replace("-","").ToLowerInvariant(),"Room "+n);
    }finally{UnityEngine.Object.DestroyImmediate(before);UnityEngine.Object.DestroyImmediate(after);}
   }
  }
 var original=Load("Assets/_OneMoreTime/Art/Cave/SixRooms/Basalt2.png");for(int v=0;v<6;v++){var roof=Load(root+"CoarseRockRevision/PNG/RockRoof"+v+".png");CollectionAssert.AreEqual(original.GetPixels32().Select(p=>p.a),roof.GetPixels32().Select(p=>p.a));UnityEngine.Object.DestroyImmediate(roof);}UnityEngine.Object.DestroyImmediate(original);}
 [Test]public void ReplacementSpritesKeepEveryExistingTerrainRendererBounds(){for(int n=1;n<=3;n++){var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Area03ArtPreview/Generated/Room0"+n+"_Overlay.prefab");var go=UnityEngine.Object.Instantiate(asset);try{foreach(var r in go.GetComponentsInChildren<SpriteRenderer>(true)){string original=r.name=="WallTile"?"Assets/GoatFiveLevels/03_Cave/循環背景素材/PNG/WallTile_eb9e741283a8.png":r.name=="RockPlatformMiddle"?"Assets/GoatCaveManorUpdate/03_Cave/循環背景素材/石平台/PNG/RockPlatformMiddle.png":null;if(original==null)continue;var current=r.sprite;var after=r.bounds;r.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(original);var before=r.bounds;r.sprite=current;Assert.Less(Vector3.Distance(before.min,after.min),.001f,r.name+" lower extent shifted");Assert.Less(Vector3.Distance(before.max,after.max),.001f,r.name+" upper extent shifted");}}finally{UnityEngine.Object.DestroyImmediate(go);}}}

}}
#endif
