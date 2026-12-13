using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace OneMoreTime.EditorTools {
public static partial class ChapterOneExpansionBuilder {
 [MenuItem("Tools/One More Time/Build Sakura Summit Ending")]
 public static void BuildSakuraSummitEnding(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
  var previous=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(SummitEndingPath);bool loaded=scene.IsValid()&&scene.isLoaded;
  if(loaded&&scene.isDirty)throw new InvalidOperationException("Save ending scene edits first.");
  if(!loaded)scene=File.Exists(SummitEndingPath)?EditorSceneManager.OpenScene(SummitEndingPath,OpenSceneMode.Additive):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
  SceneManager.SetActiveScene(scene);
  try{
   var old=scene.GetRootGameObjects().FirstOrDefault(g=>g.name=="Sakura summit managed");if(old!=null)Object.DestroyImmediate(old);
   var root=Group(null,"Sakura summit managed");var c=new BuildContext{root=root,terrain=Group(root,"Summit terrain"),scenery=Group(root,"Sunset vista")};
   var present=Group(root,"Unused present terrain");var past=Group(root,"Permanent past terrain");
   SnowBank(c,present,past,"J landing floor",3,9,0,-8);SnowBank(c,present,past,"J inner step",9,12,1,-8);SnowBank(c,present,past,"Sakura summit cliff",12,28,2,-14);
   MonochromeBlock(c,"J left wall",new Rect(0,-8,3,18),null);present.gameObject.SetActive(false);
   // Giant tree reuses the established faceted sakura artwork, scaled about its roots.
   var treePast=Group(past,"Giant sakura tree");var treePresent=Group(present,"Unused tree");SakuraTree(c,treePresent,treePast,0,0);treePast.position=new Vector3(18,2,0);treePast.localScale=Vector3.one*2f;
   int canopyIndex=0;foreach(var renderer in treePast.GetComponentsInChildren<SpriteRenderer>())if(renderer.name.Contains("canopy")){
    var outline=new[]{new Vector2(-.5f,-.25f),new Vector2(-.35f,.25f),new Vector2(-.05f,.5f),new Vector2(.3f,.38f),new Vector2(.5f,.05f),new Vector2(.35f,-.4f),new Vector2(-.2f,-.5f)};var bounds=renderer.sprite.bounds;
    var points=outline.Select(v=>(Vector2)renderer.transform.TransformPoint(bounds.center+new Vector3(v.x*bounds.size.x,v.y*bounds.size.y))).ToArray();string canopyName="Summit sakura canopy "+canopyIndex++;
    UpperPolygon(c,canopyName,points,renderer.color,false);c.terrain.Find(canopyName).GetComponent<MeshRenderer>().sortingOrder=renderer.sortingOrder;renderer.enabled=false;
   }
   for(int i=0;i<96;i++){float t=i/95f;var color=Color.Lerp(new Color(1,.68f,.44f),new Color(.36f,.29f,.53f),t);PresentationBuilder.Image(c.scenery,"Sunset sky gradient",PresentationBuilder.White(),new Vector2(24,-5+i*.3f),new Vector2(100,.31f),-100,color);}
   PresentationBuilder.Image(c.scenery,"Low sunset glow",AssetDatabase.LoadAssetAtPath<Sprite>(R+"/Art/Cave/AmberGlow.png"),new Vector2(36,7.6f),new Vector2(12,12),-90,new Color(1,.64f,.39f,.5f));
   var sun=new Vector2[48];for(int i=0;i<sun.Length;i++){float angle=i*2*Mathf.PI/sun.Length;sun[i]=new Vector2(36,7.6f)+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*2.1f;}
   UpperPolygon(c,"Summit sunset disc",sun,new Color(1,.88f,.65f),false);c.terrain.Find("Summit sunset disc").GetComponent<MeshRenderer>().sortingOrder=-89;
   for(int layer=0;layer<4;layer++)for(int i=0;i<9;i++){
    float x=-8+i*9+layer*2,peak=6.3f-layer*1.55f+Mathf.Sin(i*2.3f+layer)*1.3f;string name="Sunset mountain "+layer+" "+i;
    UpperPolygon(c,name,new[]{new Vector2(x-11,-14),new Vector2(x+11,-14),new Vector2(x,peak)},new Color(.46f-layer*.05f,.37f-layer*.03f,.50f-layer*.025f),false);
    c.terrain.Find(name).GetComponent<MeshRenderer>().sortingOrder=-70+layer;
   }
   // Petals and soft clouds keep the sunrise landing visually connected to the ascent.
   var cloud=AssetDatabase.LoadAssetAtPath<Sprite>(R+"/Art/Cave/FogCloud.png");for(int i=0;i<8;i++)PresentationBuilder.Image(c.scenery,"Clouds below summit",cloud,new Vector2(5+i*6,-5-(i%2)),new Vector2(13,5),-15,new Color(1,.82f,.83f,.64f));
   for(int i=0;i<20;i++)PresentationBuilder.Image(c.scenery,"Fallen sakura petal",LowPolyShape(),new Vector2(13+i*.68f,2.02f+(i%3)*.025f),new Vector2(.16f,.06f),5,new Color(1,.65f,.78f,.85f));
   var player=Prefab(root,R+"/Prefabs/Player.prefab",new Vector2(5,14));var motor=player.GetComponent<PlayerMotor2D>();motor.tuning=AssetDatabase.LoadAssetAtPath<PlayerTuning>(R+"/Config/MainRoomPlayerTuning.asset");motor.worldMask=1<<DemoBuilder.GetLayer();
   var camera=Group(root,"Ending camera").gameObject.AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=5.625f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.72f,.44f,.53f);camera.transform.position=new Vector3(10,6,-10);camera.gameObject.AddComponent<AudioListener>();
   PresentationBuilder.Audio(root.gameObject);
   var ending=root.gameObject.AddComponent<SakuraSummitEnding>();ending.player=motor;ending.visual=player.GetComponentInChildren<PlayerVisual>();ending.view=camera;ending.font=PresentationBuilder.Font;ending.audioCue=root.GetComponent<GameAudio>();
   EditorSceneManager.SaveScene(scene,SummitEndingPath);if(!EditorBuildSettings.scenes.Any(s=>s.path==SummitEndingPath))EditorBuildSettings.scenes=EditorBuildSettings.scenes.Concat(new[]{new EditorBuildSettingsScene(SummitEndingPath,true)}).ToArray();AssetDatabase.SaveAssets();
  }finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);}
 }
}
}
