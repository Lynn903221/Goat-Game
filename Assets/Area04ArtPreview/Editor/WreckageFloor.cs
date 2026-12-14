using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
using System.IO;
using System;
namespace Area04ArtPreview.EditorTools {
public static class WreckageFloor {
 public static void Apply(GameObject root,int n){
  var skins=root.GetComponentsInChildren<ManorSkin>(true);
  var floor=skins.First(s=>s.name.StartsWith("ManorFloorTile")).targets[0];
  var wall=skins.First(s=>s.name.StartsWith("ManorWainscotTile")).targets[0];
  SpriteRenderer Strip(Transform parent,SpriteRenderer template,float x,float top,float width,float height,int order){
   var r=new GameObject("Wreckage support "+template.name).AddComponent<SpriteRenderer>();
   r.transform.SetParent(parent,false);r.sprite=template.sprite;r.sharedMaterial=template.sharedMaterial;
   r.color=template.color;r.sortingOrder=order;r.drawMode=SpriteDrawMode.Tiled;r.size=new Vector2(width,height);
   var pivot=r.sprite.pivot/r.sprite.rect.size;
   r.transform.localPosition=new Vector3(x+width*pivot.x,top-height*(1-pivot.y),0);
   return r;
  }
  // Only fixed debris is grouped. Sprite bottoms have no transparent padding.
  foreach(var row in skins.Where(s=>s.name.StartsWith("Broken crystal debris")).GroupBy(s=>Mathf.RoundToInt(s.transform.localPosition.y))){
   float left=Mathf.Round(row.Min(s=>s.transform.localPosition.x)-.35f);
   float right=left+row.Count();
   float top=row.Min(s=>s.targets[0].bounds.min.y)-root.transform.position.y+.035f;
   Strip(root.transform,floor,left,top,right-left,1,1);
   Strip(root.transform,wall,left,top-1,right-left,2,-4);
  }
  // Weight origin is 0.6 above the lift centre. The deck top is 0.2 above it.
  foreach(var s in skins.Where(s=>s.kind==ManorSkin.Kind.Weight)){
   var r=Strip(s.transform,floor,-1.25f,-.16f,2.5f,.25f,6);
   s.targets=s.targets.Append(r).ToArray();
  }
 }
 public static void Patch(){
  if(EditorApplication.isPlaying||PrefabStageUtility.GetCurrentPrefabStage()!=null||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Editing");
  for(int n=1;n<=3;n++){
   string path="Assets/Area04ArtPreview/Generated/Room0"+n+"_Overlay.prefab";
   var root=PrefabUtility.LoadPrefabContents(path);
   try{
    if(root.GetComponentsInChildren<SpriteRenderer>(true).Any(r=>r.name.StartsWith("Wreckage support")))continue;
    Directory.CreateDirectory("LocalBackups/ManorSpikes");
    File.Copy(path,"LocalBackups/ManorSpikes/"+Path.GetFileName(path),false);
    Apply(root,n);
    if(root.GetComponentsInChildren<Collider2D>(true).Length!=0)throw new Exception("Unexpected collider");
    PrefabUtility.SaveAsPrefabAsset(root,path);
   }finally{PrefabUtility.UnloadPrefabContents(root);}
  }
 }
}}
