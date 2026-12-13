using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace OneMoreTime.EditorTools {
public static partial class ChapterOneExpansionBuilder {
 const string SummitEndingPath=R+"/Scenes/Campaign/Area05_SummitEnding.unity";
 static void BuildFiveThreeUpper(BuildContext c,TundraLandscape landscape,TundraClimb climb){
  c.room.roomBounds=new Rect(0,-1,120,126);
  var present=Group(c.scenery,"Upper present");var past=Group(c.scenery,"Upper past");
  landscape.presentArt=landscape.presentArt.Concat(new[]{present.gameObject}).ToArray();landscape.pastArt=landscape.pastArt.Concat(new[]{past.gameObject}).ToArray();
  // The first shelf aligns exactly with the previously supplied lower-half endpoint.
  MonochromeBlock(c,"Upper left step",new Rect(53.4f,73,7.9f,2),null);
  MonochromeBlock(c,"Upper high step",new Rect(61.3f,73,4.9f,5),null);
  MonochromeBlock(c,"Spike pit right wall",new Rect(76.2f,73,3,12),null);
  MonochromeBlock(c,"Upper checkpoint bank",new Rect(79.2f,73,4,14),null);
  MonochromeBlock(c,"Sakura hollow floor",new Rect(83.2f,79,10,4),null);
  MonochromeBlock(c,"Sakura hollow right wall",new Rect(93.2f,79,1,17),null);
  Wood(c,"Spike pit rest",67.2f,68.5f,74);
  IceStep(c,"Spike pit ice base",73.2f,75.1f,2);
  MonochromeBlock(c,"Half-unit ice step lower",new Rect(73.2f,78,2,.5f),false);
  MonochromeBlock(c,"Half-unit ice step upper",new Rect(73.2f,81.5f,2,.5f),false);
  UpperPolygon(c,"Spiked hanging wedge",new[]{new Vector2(69.3f,81),new Vector2(72.3f,81),new Vector2(72.3f,88),new Vector2(69.3f,85)},new Color(.42f,.46f,.49f),true);
  var spikes=new System.Collections.Generic.List<CaveHazard>();
  SpikeRun(c,spikes,new Vector2(56.3f,75),new Vector2(61.3f,75),Vector2.up);
  SpikeRun(c,spikes,new Vector2(66.2f,78),new Vector2(66.2f,73),Vector2.right);
  SpikeRun(c,spikes,new Vector2(66.2f,73),new Vector2(76.2f,73),Vector2.up);
  SpikeRun(c,spikes,new Vector2(76.2f,73),new Vector2(76.2f,84),Vector2.left);
  SpikeRun(c,spikes,new Vector2(69.3f,81),new Vector2(69.3f,85),Vector2.left);
  SpikeRun(c,spikes,new Vector2(69.3f,81),new Vector2(72.3f,81),Vector2.down);
  SpikeRun(c,spikes,new Vector2(72.3f,81),new Vector2(72.3f,88),Vector2.right);
  SpikeRun(c,spikes,new Vector2(69.3f,85),new Vector2(72.3f,88),new Vector2(-1,1).normalized);
  Checkpoint(c,"Upper wind checkpoint",81.7f,87);
  SakuraTree(c,present,past,89,86);
  EraArt(c,Wood(c,"Past tree branch",86.2f,88,91),true,true);
  MonochromeBlock(c,"Present hollow ice step",new Rect(91.2f,87.5f,2,.5f),false);
  AddFiveThreeRiver15(c,landscape);
  MonochromeBlock(c,"Present arrow ice",new Rect(83.2f,92,2.2f,2.2f),false);
  MonochromeBlock(c,"Present left wind ice",new Rect(65.2f,93,5,2),false);
  MonochromeBlock(c,"Wind turnaround tower",new Rect(69.3f,98,2.1f,3),null);
  MonochromeBlock(c,"Wind turnaround step",new Rect(68.3f,98,1,2),null);
  Wood(c,"Turnaround rest",66.2f,68.3f,98);
  EraArt(c,Wood(c,"Past rightward crossing 1",80.2f,83.3f,101),true,true);
  EraArt(c,Wood(c,"Past rightward crossing 2",95,99.2f,100),true,true);
  ArrowSign(c,"Go left",84.2f,94.2f,true);
  ArrowSign(c,"Turn right",70.2f,101,false);ArrowSign(c,"Continue right",81.5f,101,false);
  // Spike-lined overhang beneath the final alternating wind climb.
  MonochromeBlock(c,"Upper overhang",new Rect(94.2f,95,9.8f,2.3f),null);
  MonochromeBlock(c,"Final climb wall",new Rect(108,98.8f,12,10.8f),null);
  MonochromeBlock(c,"Waterfall foot rock",new Rect(104,95,4,3.8f),null);
  // The long approach is safe. Keep the spikes around the cascade itself.
  SpikeRun(c,spikes,new Vector2(104,97.3f),new Vector2(104,98.8f),Vector2.left);
  SpikeRun(c,spikes,new Vector2(104,98.8f),new Vector2(108,98.8f),Vector2.up);
  SpikeRun(c,spikes,new Vector2(108,98.8f),new Vector2(108,109.6f),Vector2.left);
  var fall=Fall(c,"Past water below final ice ledge",103,98.8f,5,3);EraArt(c,fall,true,false);
  IceDeck(c,"Present frozen final cascade",103,101.8f,5);
  IceDeck(c,"Present wind step 18",104,104.75f,4);
  IceDeck(c,"Present wind step 19",105,106.75f,3);
  IceDeck(c,"Present wind step 20",106,107.75f,2);
  IceDeck(c,"Present wind final step",107,108.45f,1);
  MonochromeBlock(c,"Summit launch step 1",new Rect(108,109,1,1),null);
  MonochromeBlock(c,"Summit launch step 2",new Rect(109,109.5f,1,1),null);
  MonochromeBlock(c,"Summit launch rim",new Rect(110,110,2,1),null);
  MonochromeBlock(c,"Cloud-side wall",new Rect(112,110,8,6),null);
  SpikeRun(c,spikes,new Vector2(112,110.5f),new Vector2(112,116),Vector2.left);
  climb.spikes=spikes.ToArray();
  var tune=c.room.player.tuning;float strong=6-1/JumpTime(tune.jumpSpeed,tune.gravity);
  float gravity2=GravityForHeight(tune.jumpSpeed,tune.gravity,2),gravity20=GravityForHeight(tune.jumpSpeed,tune.gravity,20);
  climb.upperWinds=new[]{
   Zone(new Rect(60,86,38,13),false,1,-strong),Zone(new Rect(60,86,38,13),true,gravity2,0),
   Zone(new Rect(60,99,43,11.5f),false,1,strong),Zone(new Rect(60,99,43,11.5f),true,1,-strong),
   Zone(new Rect(103,101.8f,17,3),false,gravity2,0),
   Zone(new Rect(103,104.8f,17,3),false,climb.downOneGravity,0),
   Zone(new Rect(103,107.8f,17,2.7f),false,climb.downHalfGravity,0),
   Zone(new Rect(80,110.5f,40,20),true,gravity20,0)};
  foreach(var zone in climb.upperWinds)WindMark(c,zone.past?past:present,zone.area,zone.drift!=0?Vector2.right*Mathf.Sign(zone.drift):zone.gravity<1?Vector2.up:Vector2.down);
  var cloudRoot=Group(c.scenery,"Thick summit transition cloud");var cloudSprite=AssetDatabase.LoadAssetAtPath<Sprite>(R+"/Art/Cave/FogCloud.png");
  for(int row=0;row<12;row++)for(int col=0;col<6;col++){
   var pos=new Vector2(97+col*2.7f+.4f*(row%2),116.5f+row*1.1f+.18f*Mathf.Sin(col*3+row));
   PresentationBuilder.Image(cloudRoot,"Cloud bank",cloudSprite,pos,new Vector2(6,3),80+col%3,new Color(.97f,.95f,.99f,.9f));
  }
  var transition=c.root.gameObject.AddComponent<SummitCloudTransition>();transition.flow=c.flow;
  var plume=Group(past,"Summit updraft");
  transition.updraft=plume;
  for(int i=0;i<54;i++){
   bool petal=i%3!=0;
   var size=petal?new Vector2(.18f,.09f):new Vector2(.04f,1.25f+.22f*(i%5));
   var tint=petal?Color.Lerp(new Color(1,.35f,.59f),new Color(1,.82f,.87f),(i%7)/7f):Color.white;
   PresentationBuilder.Image(plume,petal?"Sakura petal":"Rising gust",petal?LowPolyShape():PresentationBuilder.White(),new Vector2(98+i%13,111+i%5),size,6,tint);
  }
  transition.cloudArea=new Rect(96.5f,116,15.5f,5);
 }
 static TundraClimb.WindZone Zone(Rect r,bool past,float gravity,float drift)=>new TundraClimb.WindZone{area=r,past=past,gravity=gravity,drift=drift};
 static void ArrowSign(BuildContext c,string name,float x,float y,bool left){var sign=Group(c.scenery,name);
  sign.position=new Vector2(x,y);sign.localScale=Vector3.one*.8f;
  var sr=sign.gameObject.AddComponent<SpriteRenderer>();
  sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(R+"/Generated/WorldOne/WoodenExitSign.asset");
  sr.flipX=left;sr.sortingOrder=16;
 }
 static void SpikeRun(BuildContext c,System.Collections.Generic.List<CaveHazard> hazards,Vector2 a,Vector2 b,Vector2 normal){
  int count=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(a,b)/.5f));var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(R+"/Generated/SteelSpike.asset")??SpikeArtBuilder.EnsureSprite();
  for(int i=0;i<count;i++){var at=Vector2.Lerp(a,b,(i+.5f)/count)+normal*.13f;var t=Group(c.terrain,"Spike strip");t.position=at;t.rotation=Quaternion.Euler(0,0,Mathf.Atan2(normal.y,normal.x)*Mathf.Rad2Deg-90);
   var box=t.gameObject.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(.46f,.23f);var hazard=t.gameObject.AddComponent<CaveHazard>();hazard.volume=box;hazards.Add(hazard);
   var art=PresentationBuilder.Image(t,"Spike",sprite,at,new Vector2(.5f,.32f),8,Color.white);art.transform.localRotation=Quaternion.identity;
  }
 }
 static void UpperPolygon(BuildContext c,string name,Vector2[] points,Color color,bool solid){
  var t=Group(c.terrain,name);t.gameObject.layer=DemoBuilder.GetLayer();if(solid)t.gameObject.AddComponent<PolygonCollider2D>().points=points;
  // Convex polygon, triangulated as a fan; authored mesh assets have real Unity GUIDs.
  string path=R+"/Generated/"+name.Replace(" ","")+".asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(mesh==null){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}mesh.Clear();mesh.vertices=points.Select(p=>(Vector3)p).ToArray();mesh.colors=points.Select(p=>color).ToArray();mesh.uv=points.Select(p=>Vector2.zero).ToArray();var tris=new int[(points.Length-2)*3];for(int i=0;i<points.Length-2;i++){tris[i*3]=0;tris[i*3+1]=i+1;tris[i*3+2]=i+2;}mesh.triangles=tris;mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
  t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=t.gameObject.AddComponent<MeshRenderer>();string materialPath=R+"/Generated/SummitPolygon.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(material==null){material=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(material,materialPath);}renderer.sharedMaterial=material;renderer.sortingOrder=2;
 }
 [MenuItem("Tools/One More Time/Build Area 5 Room 3 Upper Half")]
 public static void UpdateAreaFiveThreeUpper()=>SaveUpperRoute(true);
 public static void PolishUpperRoute()=>SaveUpperRoute(false);
 static void SaveUpperRoute(bool rebuildEnding){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before saving the upper route.");
  var scene=SceneManager.GetSceneByPath(AreaFiveThreePath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save 5-3 edits first.");
  if(!loaded)scene=EditorSceneManager.OpenScene(AreaFiveThreePath,OpenSceneMode.Additive);
  var previous=SceneManager.GetActiveScene();SceneManager.SetActiveScene(scene);
  try{
   var landscape=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TundraLandscape>(true)).Single();var flow=landscape.flow;
   foreach(var transition in landscape.GetComponentsInChildren<SummitCloudTransition>(true))Object.DestroyImmediate(transition);
   var old=landscape.transform.Find("Upper half managed");if(old!=null)Object.DestroyImmediate(old.gameObject);
   var placeholder=landscape.transform.Find("Terrain/Cliff contour 16");if(placeholder!=null)Object.DestroyImmediate(placeholder.gameObject);
   var upper=Group(landscape.transform,"Upper half managed");var c=new BuildContext{root=upper,terrain=Group(upper,"Terrain"),scenery=Group(upper,"Scenery"),room=flow.room,replay=flow.replay,flow=flow};
   c.eras.AddRange(flow.eraGroups.Where(x=>x!=null));c.checkpoints.AddRange(flow.room.checkpoints.Where(x=>x!=null));
   landscape.presentArt=landscape.presentArt.Where(x=>x!=null).ToArray();landscape.pastArt=landscape.pastArt.Where(x=>x!=null).ToArray();
   BuildFiveThreeUpper(c,landscape,landscape.climb);
   flow.eraGroups=c.eras.ToArray();flow.room.checkpoints=c.checkpoints.ToArray();flow.replay.bounds=flow.room.roomBounds;
   var boundary=landscape.transform.Find("Terrain/Right limit");if(boundary!=null){boundary.position=new Vector3(120.3f,flow.room.roomBounds.center.y,0);boundary.GetComponent<BoxCollider2D>().size=new Vector2(.4f,186);}
   var left=landscape.transform.Find("Terrain/Left limit");if(left!=null){left.position=new Vector3(-.3f,flow.room.roomBounds.center.y,0);left.GetComponent<BoxCollider2D>().size=new Vector2(.4f,186);}
   AddMountainInterior(landscape);flow.ApplyEra();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Could not save 5-3.");if(rebuildEnding)BuildSakuraSummitEnding();AssetDatabase.SaveAssets();
   Debug.Log("5-3 upper route saved.");
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
 }
}
}
