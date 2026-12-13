using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace OneMoreTime.EditorTools {
public static partial class ChapterOneExpansionBuilder {
 static void IceDeck(BuildContext c,string name,float left,float top,float width){
  var g=MonochromeBlock(c,name,new Rect(left,top-.18f,width,.18f),false);StyleIceDeck(g,left,top,width);
 }
 static void StyleIceDeck(GameObject g,float left,float top,float width){
  ResizeIce(g.transform,new Rect(left,top-.18f,width,.18f));
  if(g.GetComponent<OneWayPlatform>()==null)g.AddComponent<OneWayPlatform>();
  foreach(var sr in g.GetComponentsInChildren<SpriteRenderer>(true)){
   bool rim=sr.name=="Upper facet";sr.color=rim?new Color(.9f,.98f,1):new Color(.48f,.76f,.85f);
   if(rim){sr.transform.position=new Vector3(left+width/2,top-.02f,0);sr.transform.localScale=new Vector3(width/sr.sprite.bounds.size.x,.04f/sr.sprite.bounds.size.y,1);}
  }
  g.GetComponent<ChapterEraGroup>().CaptureAppearance();
 }
 [MenuItem("Tools/One More Time/Fix Area 5 Room 3 Ice Platform Behavior")]
 public static void FixFiveThreeIceDecks(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before saving.");
  var scene=SceneManager.GetSceneByPath(AreaFiveThreePath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save existing scene edits first.");
  if(!loaded)scene=EditorSceneManager.OpenScene(AreaFiveThreePath,OpenSceneMode.Additive);
  try{
   var flow=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<ChapterOneRoom>(true)).Single();
   foreach(var t in flow.GetComponentsInChildren<Transform>(true)){
    if(t.name=="Present ledge 1")StyleIceDeck(t.gameObject,52.2f,60.8f,1.2f);
    if(t.name=="Present ledge 2")StyleIceDeck(t.gameObject,51.4f,69.8f,1);
   }
   flow.ApplyEra();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);}
 }
 static void AddFiveThreeRiver15(BuildContext c,TundraLandscape landscape){
  // The drawn L-shaped river spills down the hollow's right wall, then turns left.
  var river=Water(c,"Past river 15",91.2f,93.2f,88,87.5f);
  EraArt(c,river.gameObject,true,false);
  var fall=Fall(c,"Past river 15 wall cascade",92.85f,88,.35f,8);
  EraArt(c,fall,true,false);
  foreach(var g in new[]{river.gameObject,fall})foreach(var f in g.GetComponentsInChildren<WaterFeature>(true)){f.sortingOrder=5;f.Refresh();}
  MonochromeBlock(c,"Present river 15 frozen wall",new Rect(92.85f,88,.35f,8),false);
  // The lip spills a second time into the full width of the tree hollow.
  var drop=Fall(c,"River 15 lower spill",91.2f,86,.35f,2);
  var basin=Water(c,"River 15 basin",83.2f,93.2f,86,83);
  foreach(var g in new[]{drop,basin.gameObject}){
   foreach(var f in g.GetComponentsInChildren<WaterFeature>(true)){f.sortingOrder=5;f.Refresh();}
   EraArt(c,g,true,false);
  }
  MonochromeBlock(c,"Frozen hollow basin",new Rect(83.2f,83,10,3),false);
  MonochromeBlock(c,"Frozen hollow spill",new Rect(91.2f,86,2,1.5f),false);
  landscape.pastOnlyWater=landscape.pastOnlyWater.Where(w=>w!=null).Concat(c.waters).Distinct().ToArray();
  c.flow.waters=c.flow.waters.Where(w=>w!=null).Concat(c.waters).Distinct().ToArray();
  c.room.waterHazards=c.room.waterHazards.Where(w=>w!=null).Concat(c.waters).Distinct().ToArray();
 }
 [MenuItem("Tools/One More Time/Restore Area 5 Room 3 River 15")]
 public static void RestoreFiveThreeRiver15(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before saving.");
  var scene=SceneManager.GetSceneByPath(AreaFiveThreePath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save existing scene edits first.");
  if(!loaded)scene=EditorSceneManager.OpenScene(AreaFiveThreePath,OpenSceneMode.Additive);
  try{
   var landscape=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TundraLandscape>(true)).Single();var flow=landscape.flow;
   foreach(var t in landscape.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Past river 15"||t.name=="Past river 15 wall cascade"||t.name=="Present river 15 frozen wall"||t.name=="River 15 lower spill"||t.name=="River 15 basin"||t.name=="Frozen hollow basin"||t.name=="Frozen hollow spill").ToArray())Object.DestroyImmediate(t.gameObject);
   var upper=landscape.transform.Find("Upper half managed");var c=new BuildContext{root=upper,terrain=upper.Find("Terrain"),scenery=upper.Find("Scenery"),flow=flow,room=flow.room,replay=flow.replay};
   c.eras.AddRange(flow.eraGroups.Where(g=>g!=null));AddFiveThreeRiver15(c,landscape);
   flow.eraGroups=c.eras.ToArray();flow.waters=flow.waters.Where(w=>w!=null).Concat(c.waters).Distinct().ToArray();flow.room.waterHazards=flow.room.waterHazards.Where(w=>w!=null).Concat(c.waters).Distinct().ToArray();
   flow.ApplyEra();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("Restored L-shaped river at 5-3 marker 15.");
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);}
 }
 [MenuItem("Tools/One More Time/Adjust Area 5 Room 3 Ice Climb")]
 public static void AdjustFiveThreeIceClimb(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before saving.");
  var scene=SceneManager.GetSceneByPath(AreaFiveThreePath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save existing scene edits first.");
  if(!loaded)scene=EditorSceneManager.OpenScene(AreaFiveThreePath,OpenSceneMode.Additive);
  try{
   var landscape=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TundraLandscape>(true)).Single();var root=landscape.transform;var flow=landscape.flow;
   Transform Find(string name)=>root.GetComponentsInChildren<Transform>(true).Single(t=>t.name==name);
   var c=new BuildContext{root=root,terrain=Find("Present ledge 1").parent,flow=flow,room=flow.room,replay=flow.replay};
   foreach(var name in new[]{"Present ledge 1","Present ledge 2"})Object.DestroyImmediate(Find(name).gameObject);
   c.eras.AddRange(flow.eraGroups.Where(g=>g!=null));
   IceDeck(c,"Present ledge 1",52.2f,60.8f,1.2f);IceDeck(c,"Present ledge 2",51.4f,69.8f,1);
   var low=Find("Past ledge 1");low.position=new Vector3(low.position.x,58.3f-.09f,low.position.z);
   ResizeIce(Find("Half-unit ice step lower"),new Rect(73.2f,78,2,.5f));
   ResizeIce(Find("Half-unit ice step upper"),new Rect(73.2f,81.5f,2,.5f));
   var wedge=Find("Spiked hanging wedge");var bounds=wedge.GetComponent<MeshRenderer>().bounds;float delta=81-bounds.min.y;
   foreach(var hazard in landscape.climb.spikes){var p=hazard.transform.position;if(p.x>68.9f&&p.x<72.7f&&p.y>=bounds.min.y-.3f&&p.y<=bounds.max.y+.3f)hazard.transform.position+=Vector3.up*delta;}
   wedge.position+=Vector3.up*delta;
   flow.eraGroups=c.eras.ToArray();flow.ApplyEra();Physics2D.SyncTransforms();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
   Debug.Log("Saved 5-3 ice ledges, raised past step and spike wedge, and widened vertical ice spacing.");
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);}
 }
 [MenuItem("Tools/One More Time/Fix Area 5 Room 3 Spike Visibility")]
 public static void FixFiveThreeSpikeVisibility(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before saving spikes.");
  var scene=SceneManager.GetSceneByPath(AreaFiveThreePath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save existing scene edits first.");
  if(!loaded)scene=EditorSceneManager.OpenScene(AreaFiveThreePath,OpenSceneMode.Additive);
  try{
   var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(R+"/Generated/SteelSpike.asset")??SpikeArtBuilder.EnsureSprite();int count=0;
   foreach(var hazard in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<CaveHazard>(true)).Where(h=>h.name=="Spike strip")){
    var art=hazard.transform.Find("Spike").GetComponent<SpriteRenderer>();art.sprite=sprite;art.enabled=true;art.color=Color.white;art.sortingOrder=8;
    art.transform.localPosition=Vector3.zero;art.transform.localRotation=Quaternion.identity;art.transform.localScale=new Vector3(.5f/sprite.bounds.size.x,.32f/sprite.bounds.size.y,1);count++;
   }
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("Repaired visible spike sprites: "+count);
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);}
 }
 [MenuItem("Tools/One More Time/Apply Area 5 Room 3 Playtest Fixes")]
 public static void ApplyFiveThreePlaytestFixes(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before saving fixes.");
  var scene=SceneManager.GetSceneByPath(AreaFiveThreePath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save current 5-3 edits before applying fixes.");
  if(!loaded)scene=EditorSceneManager.OpenScene(AreaFiveThreePath,OpenSceneMode.Additive);
  try{
   var landscape=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TundraLandscape>(true)).Single();var root=landscape.transform;var climb=landscape.climb;
   Transform Find(string name)=>root.GetComponentsInChildren<Transform>(true).First(t=>t.name==name);
   ResizeIce(Find("Tall present ice wall"),new Rect(20.6f,-30,1,41.4f));
   ResizeIce(Find("Mist ice 1"),new Rect(55.8f,11.9f,6,1.6f));ResizeIce(Find("Mist ice 2"),new Rect(69.2f,17.8f,2,1.6f));ResizeIce(Find("Mist ice 3"),new Rect(76.9f,15,2.4f,1.6f));
   var rectangular=root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="Upper downwind ice 1");if(rectangular!=null)Object.DestroyImmediate(rectangular.gameObject);
   var shuttle=Find("Four second diagonal shuttle").GetComponent<RoomPlatform>();ResizeDeck(shuttle.transform,71.2f,40.3f,1.8f);shuttle.travel=new Vector2(-8.4f,4.6f);shuttle.movementBlocker=climb.waterfallIce.GetComponent<BoxCollider2D>();
   InstallSpillway(root.Find("Terrain"),climb);
   float oldOne=climb.downOneGravity,oldHalf=climb.downHalfGravity;var tuning=landscape.flow.room.player.tuning;
   climb.downOneGravity=GravityForHeight(tuning.jumpSpeed,tuning.gravity,1.6f);climb.downHalfGravity=GravityForHeight(tuning.jumpSpeed,tuning.gravity,.8f);
   for(int i=0;i<climb.upperWinds.Length;i++){var z=climb.upperWinds[i];if(!z.past){if(Mathf.Approximately(z.gravity,oldOne))z.gravity=climb.downOneGravity;else if(Mathf.Approximately(z.gravity,oldHalf))z.gravity=climb.downHalfGravity;}climb.upperWinds[i]=z;}
   var flow=landscape.flow;flow.eraGroups=flow.eraGroups.Where(g=>g!=null).ToArray();
   AddMountainInterior(landscape);flow.ApplyEra();Physics2D.SyncTransforms();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
   Debug.Log("5-3 playtest fixes saved: expanded ice, mountain fill, redirected shuttle, 1.6/0.8 jump zones.");
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);}
 }
 static void ResizeIce(Transform t,Rect rect){t.localScale=Vector3.one;t.position=rect.center;t.GetComponent<BoxCollider2D>().size=rect.size;foreach(var sr in t.GetComponentsInChildren<SpriteRenderer>(true)){bool facet=sr.name=="Upper facet";var size=facet?new Vector2(rect.width,.14f):rect.size;sr.transform.position=facet?new Vector2(rect.center.x,rect.yMax-.07f):rect.center;sr.transform.localScale=new Vector3(size.x/sr.sprite.bounds.size.x,size.y/sr.sprite.bounds.size.y,1);}}
 static void ResizeDeck(Transform t,float x,float top,float width){t.position=new Vector2(x,top-.09f);var box=t.GetComponent<BoxCollider2D>();box.size=new Vector2(width,.18f);box.offset=Vector2.zero;var timber=t.Find("Weathered timber").GetComponent<SpriteRenderer>();timber.size=new Vector2(width,.5f);timber.transform.position=new Vector2(x,top-.25f);}
 static void AddMountainInterior(TundraLandscape landscape){
  var root=landscape.transform;var old=root.Find("Mountain interior extension");if(old!=null)Object.DestroyImmediate(old.gameObject);
  var holder=Group(root,"Mountain interior extension");var present=Group(holder,"Present mountain tiles");var past=Group(holder,"Past mountain tiles");
  string[] faces={"Sakura hollow floor","Sakura hollow right wall","Upper overhang","Final climb wall","Waterfall foot rock","Cloud-side wall"};
  foreach(var box in root.GetComponentsInChildren<BoxCollider2D>(true))if(box.name.StartsWith("Cliff contour")||faces.Contains(box.name)){
   foreach(var sr in box.GetComponentsInChildren<SpriteRenderer>(true))sr.enabled=false;
   Vector2 center=box.transform.TransformPoint(box.offset),size=Vector2.Scale(box.size,box.transform.lossyScale);Fill(new Rect(center-size/2,size));
  }
  foreach(var rect in new[]{new Rect(120,-40,40,220),new Rect(94,-40,26,135),new Rect(108,95,12,15.5f),new Rect(112,110.5f,8,69.5f)}){
   var solid=Group(holder,"Solid mountain continuation");solid.position=rect.center;solid.gameObject.layer=DemoBuilder.GetLayer();solid.gameObject.AddComponent<BoxCollider2D>().size=rect.size;Fill(rect);
  }
  landscape.presentArt=landscape.presentArt.Where(g=>g!=null).Concat(new[]{present.gameObject}).ToArray();landscape.pastArt=landscape.pastArt.Where(g=>g!=null).Concat(new[]{past.gameObject}).ToArray();
  void Fill(Rect rect){foreach(bool era in new[]{false,true})for(float x=rect.xMin;x<rect.xMax-.001f;x+=24)for(float y=rect.yMin;y<rect.yMax-.001f;y+=24){var size=new Vector2(Mathf.Min(24,rect.xMax-x),Mathf.Min(24,rect.yMax-y));Tiled(era?past:present,"Continuous mountain fill",SakuraArt+(era?"Spring/PNG/GrassFill.png":"Snow/PNG/SnowFill.png"),new Vector2(x,y)+size/2,size);}}
 }
}
}
