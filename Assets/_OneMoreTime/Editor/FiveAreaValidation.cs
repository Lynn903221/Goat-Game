using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
namespace OneMoreTime.EditorTools {
public static class FiveAreaValidation {
 const string Evidence="Artifacts/QA/FiveAreas-20261211";
 static string Describe(string path){
  var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
  try {var roots=scene.GetRootGameObjects();var managed=roots.Single(x=>x.name=="Five Area Managed");var room=managed.GetComponent<CaveRoom>();
   foreach(var t in roots.SelectMany(x=>x.GetComponentsInChildren<Transform>(true)))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script: "+path+" / "+t.name);
   foreach(var sr in managed.GetComponentsInChildren<SpriteRenderer>(true))if(sr.sprite==null)throw new Exception("Missing sprite: "+path+" / "+sr.name);
   return string.Join(",",new[]{managed.GetComponentsInChildren<Transform>(true).Length,room.mushrooms.Length,room.hazards.Length,room.crumbles.Length,room.checkpoints.Length,room.memoryGates.Length});
  }finally{EditorSceneManager.CloseScene(scene,true);}
 }
 public static void Validate(){
  Directory.CreateDirectory(Evidence);EditorSceneManager.OpenScene("Assets/_OneMoreTime/Scenes/MainMenu.unity");
  var paths=GameStructure.RoomScenes.Skip(6).Select(GameStructure.ScenePath).ToArray();var before=paths.ToDictionary(p=>p,Describe);
  var guids=paths.ToDictionary(p=>p,AssetDatabase.AssetPathToGUID);
  var scene=EditorSceneManager.OpenScene(paths[0],OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);var sentinel=new GameObject("Unmanaged preservation probe");EditorSceneManager.SaveScene(scene);EditorSceneManager.CloseScene(scene,true);
  try {
   CaveRoomBuilder.BuildFiveAreas();
   foreach(var p in paths){if(before[p]!=Describe(p))throw new Exception("Generation count drift: "+p);if(guids[p]!=AssetDatabase.AssetPathToGUID(p))throw new Exception("Scene GUID changed: "+p);}
   scene=EditorSceneManager.OpenScene(paths[0],OpenSceneMode.Additive);if(!scene.GetRootGameObjects().Any(x=>x.name=="Unmanaged preservation probe"))throw new Exception("Generator removed unmanaged content");EditorSceneManager.CloseScene(scene,true);
   File.WriteAllText(Evidence+"/generation-validation.txt","PASS: six scene counts and GUIDs stable on rebuild; unmanaged root preserved; no missing scripts or sprites.\n"+string.Join("\n",before.Select(x=>x.Key+": transforms,mushrooms,hazards,crumbles,checkpoints,memoryGates="+x.Value)));
  }finally {
   scene=EditorSceneManager.OpenScene(paths[0],OpenSceneMode.Additive);foreach(var go in scene.GetRootGameObjects().Where(x=>x.name=="Unmanaged preservation probe"))Object.DestroyImmediate(go);EditorSceneManager.SaveScene(scene);EditorSceneManager.CloseScene(scene,true);EditorSceneManager.OpenScene("Assets/_OneMoreTime/Scenes/MainMenu.unity");
  }
 }
}
}
