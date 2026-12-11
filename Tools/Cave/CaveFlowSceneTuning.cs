using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using OneMoreTime;
using OneMoreTime.EditorTools;
public static class CaveFlowSceneTuning {
 public static string Apply(){
  if(EditorApplication.isPlaying)throw new System.Exception("Stop Play first");
  var previous=SceneManager.GetActiveScene();
  for(int n=3;n<=5;n++){
   string path=CaveRoomBuilder.Folder+"/Cave_Room0"+n+".unity";var scene=SceneManager.GetSceneByPath(path);bool loaded=scene.IsValid()&&scene.isLoaded;if(loaded&&scene.isDirty)throw new System.Exception("Save scene first: "+path);
   if(!loaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);var root=scene.GetRootGameObjects().First(g=>g.GetComponent<CaveRoom>()!=null);var room=root.GetComponent<CaveRoom>();
   if(n==3)foreach(var h in room.hazards.Where(h=>h.falling&&((Mathf.Abs(h.transform.position.x-54)<.1f&&Mathf.Abs(h.transform.position.y-24.5f)<1)||(Mathf.Abs(h.transform.position.x-64)<.1f&&h.transform.position.y<40)||(Mathf.Abs(h.transform.position.x-55)<.1f))))h.triggerDistance=6.5f;
   if(n==4){var h=room.hazards.First(h=>h.falling&&h.transform.position.y>40);h.transform.position=new Vector3(68,h.transform.position.y,0);foreach(var t in root.GetComponentsInChildren<Transform>().Where(t=>t.name=="Cave ceiling"&&Mathf.Abs(t.position.x-72)<.1f))t.position=new Vector3(68,t.position.y,0);}
   if(n==5){var graphic=room.timedGate.plate.graphic;graphic.sprite=PresentationBuilder.White();graphic.color=GameUI.Gold;}
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);if(!loaded)EditorSceneManager.CloseScene(scene,true);
  }
  if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);return "Applied room-local flow tuning to 3/4/5 via Unity API";
 }
}
