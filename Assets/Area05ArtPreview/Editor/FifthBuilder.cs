using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using OneMoreTime;
namespace Area05ArtPreview.EditorTools{
public static class FifthBuilder{
 const string Root="Assets/Area05ArtPreview/",Gen=Root+"Generated/",Entry=Root+"Area05_ArtPreview.unity";
 static Sprite S(string id)=>AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Art/"+id+".png")??throw new Exception("Sprite "+id);
 static Transform Group(Transform parent,string name){
  var t=new GameObject(name).transform;t.SetParent(parent,false);return t;
 }
 static SpriteRenderer Draw(Transform parent,string id,float x,float bottom,int layer,float scale=1){
  var t=Group(parent,id);
  var r=t.gameObject.AddComponent<SpriteRenderer>();r.sprite=S(id);r.sortingOrder=layer;
  t.localScale=Vector3.one*scale;
  t.localPosition=new Vector3(x-r.sprite.bounds.center.x*scale,bottom-r.sprite.bounds.min.y*scale,0);
  return r;
 }
 static RoomStyle Dress(MainRoom room,int n,string path){
  var overlay=new GameObject("Snow and sakura "+n);
  try{
   var snow=Group(overlay.transform,"Snow");var past=Group(overlay.transform,"Sakura");
   var peaks=Group(overlay.transform,"Distant peaks");
   for(int i=-5;i<=5;i++){
    var mountain=Draw(peaks,"Mountains",i*23.94f,0,-90,2);
    mountain.flipX=(i&1)==1;
   }
   var hidden=new HashSet<string>();
   string Rel(SpriteRenderer r)=>ArtPath.From(room.transform,r.transform);
   void Hide(SpriteRenderer r)=>hidden.Add(Rel(r));
   int number=0;
   var sources=room.GetComponentsInChildren<SpriteRenderer>(true);
   foreach(var r in sources){
    if(!r.sprite)continue;
    var b=r.bounds;var x=b.center.x;var y=b.max.y;
    var parent=r.transform.parent;string label=parent.name;
    if(r.sprite.name=="SnowMiddle"){
     float w=b.size.x;
     if(w<1.5f)continue;
     int j=number++;
     var snowId=new[]{"SnowLowBank","SnowRoundHill","SnowWindWedge","SnowNestedMounds"}[j%4];
     float offset=Mathf.Min(w*.27f,3.2f);
     Draw(snow,snowId,x+offset,y-.1f,-6);
     Draw(past,"PetalMound",x+offset,y-.06f,-6);
     if(w>3&&!r.name.Contains("Buried")&&!r.name.Contains("First tree")){
      string tree=j%2==0?"TreeTall":"TreeBroad";
      Draw(snow,tree+"Snow",x-offset,y-.11f,-15,1.25f);
      Draw(past,tree,x-offset,y-.11f,-15,1.25f);
     }
     if(w>6&&j%2==0){
      Draw(snow,"StoneLanternSnow",x+.6f,y-.15f,-5,.75f);
      Draw(past,"StoneLantern",x+.6f,y-.15f,-5,.75f);
     }
    }
    if(label=="Bare frozen tree"||label=="Low-poly sakura tree"){
     if(r.name=="Trunk base"){
      bool winter=label.StartsWith("Bare");
      Draw(winter?snow:past,winter?"TreeBroadSnow":"TreeBroad",x-.225f,b.center.y-.91f,-7,2);
     }
     Hide(r);continue;
    }
    if(r.name=="Stone joint"||r.name=="Wall courses"){Hide(r);continue;}
    if(r.name=="Water behind route"||r.name=="Moving water band"){Hide(r);continue;}
    if(r.name=="Outlet frame"){
     Draw(past,"DamLintel",x,5.08f,1,1.5f);
     foreach(int side in new[]{-1,1})for(int k=0;k<11;k++){
      var pier=Draw(past,"DamPost",x+side*.91f,5.52f-1-k,-10);
      pier.color=new Color(.74f,.71f,.77f,1);
     }
    }
    if(r.name!="Monochrome block"||label.StartsWith("Cliff contour"))continue;
    bool stone=label.StartsWith("Past stone")||label=="Ancient stone dam";
    bool river=label.Contains("frozen surface");
    bool ice=label.ToLowerInvariant().Contains("ice")||label.ToLowerInvariant().Contains("frozen")||label.StartsWith("Present")||label.StartsWith("Mist");
    string id=stone?"StoneFill":river?"FrozenRiver_M15":ice?new[]{"IceBlockClear_M15","IceBlockFrost_M15","IceBlockCrack_M15"}[Mathf.Abs(Mathf.RoundToInt(x))%3]:"IceFloorFrost_M15";
    if(b.size.y<.5f&&!stone)id="IceFloorClear_M15";
    var target=Draw(overlay.transform,id,x,b.min.y,r.sortingOrder);
    target.name=label+" / "+id;
    target.drawMode=SpriteDrawMode.Tiled;target.size=b.size;
    target.transform.position+=b.center-target.bounds.center;
    var skin=target.gameObject.AddComponent<FifthSkin>();skin.path=Rel(r);skin.target=target;
    Hide(r);
    if(river){
     var deep=Draw(snow,"FrozenRiver_M15",x,-9,-6);
     deep.drawMode=SpriteDrawMode.Tiled;deep.size=new Vector2(b.size.x,b.min.y+9.03f);
     deep.transform.position+=new Vector3(x,(b.min.y-9)/2,0)-deep.bounds.center;
     deep.color=new Color(.61f,.79f,.95f,.9f);
    }
    if(label=="Ancient stone dam"){
     for(int i=0;i<20;i++)Draw(past,"BridgeDeckMiddle",b.min.x+.5f+i,y-1,3);
    }
   }
   if(n==2){
    var dam=room.GetComponent<ChapterOneRoom>().landscape.dam;
    var sample=room.GetComponentInChildren<WaterFeature>(true).GetComponent<SpriteRenderer>();
    for(int i=0;i<dam.pastFlows.Length;i++){
     // Use the real outlet coordinates. The authored stream parent has an off-axis scale.
     var ice=dam.presentIce[i].GetComponentInChildren<SpriteRenderer>(true);
     var t=Group(past,"Outlet "+i);t.position=ice.bounds.min;
     var render=t.gameObject.AddComponent<SpriteRenderer>();render.sprite=sample.sprite;render.sharedMaterial=sample.sharedMaterial;
     var water=t.gameObject.AddComponent<WaterFeature>();water.shape=WaterFeature.Shape.Waterfall;water.size=ice.bounds.size;
     water.sortingOrder=-8;water.opacity=.85f;water.Refresh();
     t.position+=ice.bounds.center-render.bounds.center;
     if((render.bounds.center-ice.bounds.center).sqrMagnitude>.0001f)throw new Exception("Water alignment failed");
     t.gameObject.AddComponent<OutletVisual>().index=i;
    }
   }
   if(n==3){
    foreach(var pos in new[]{new Vector2(45,11.4f),new Vector2(91,86),new Vector2(110,110.5f)}){
     Draw(snow,"SnowWindWedge",pos.x,pos.y-.14f,-8);
     Draw(past,"PetalMound",pos.x,pos.y-.08f,-8);
    }
   }
   if(overlay.GetComponentsInChildren<Collider2D>(true).Length!=0)throw new Exception("Unexpected collision");
   var prefab=PrefabUtility.SaveAsPrefabAsset(overlay,path);
   return new RoomStyle{overlay=prefab,sceneName=room.gameObject.scene.name,hiddenRoots=hidden.OrderBy(t=>t).ToArray()};
  }finally{UnityEngine.Object.DestroyImmediate(overlay);}
 }
 static string Hash(string p)=>BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(File.ReadAllBytes(p)));
 [MenuItem("Tools/Area 05/Create guarded preview")]
 public static void Build(){
  if(EditorApplication.isPlaying||PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new Exception("Play or prefab mode");
  for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new Exception("Unsaved scene");
  string guard=Root+"Editor/guard.txt",libPath=Gen+"PreviewLibrary.asset";
  var paths=Enumerable.Range(1,3).Select(i=>Gen+"Room0"+i+"_Overlay.prefab").Concat(new[]{libPath,Entry}).ToArray();
  if(paths.Any(File.Exists)&&(!File.Exists(guard)||!paths.All(File.Exists)||!File.ReadAllLines(guard).SequenceEqual(paths.Select(Hash))))throw new Exception("Edited files protected. Build cancelled.");
  var rooms=new List<RoomStyle>();
  for(int i=1;i<=3;i++){
   var s=EditorSceneManager.OpenPreviewScene("Assets/_OneMoreTime/Scenes/Campaign/Area05_Room0"+i+".unity");
   try{var r=s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MainRoom>(true)).Single();rooms.Add(Dress(r,i,paths[i-1]));}
   finally{EditorSceneManager.ClosePreviewScene(s);}
  }
  var lib=AssetDatabase.LoadAssetAtPath<PreviewLibrary>(libPath);
  if(!lib){lib=ScriptableObject.CreateInstance<PreviewLibrary>();AssetDatabase.CreateAsset(lib,libPath);}
  lib.font=AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath("e45bf12f015314c218edcb914f6fda88"));
  lib.rooms=rooms.ToArray();lib.flake=S("SnowParticle");lib.petal=S("PetalMound");
  EditorUtility.SetDirty(lib);AssetDatabase.SaveAssets();
  if(!File.Exists(Entry)){
  var mode=string.IsNullOrEmpty(SceneManager.GetActiveScene().path)?NewSceneMode.Single:NewSceneMode.Additive;
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,mode);
  try{var go=new GameObject("Area 05 art tour");SceneManager.MoveGameObjectToScene(go,scene);go.AddComponent<PreviewEntry>().library=lib;EditorSceneManager.SaveScene(scene,Entry);}
  finally{if(mode==NewSceneMode.Additive)EditorSceneManager.CloseScene(scene,true);}
  }
  File.WriteAllLines(guard,paths.Select(Hash));
 }
}}
