using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using OneMoreTime;
using OneMoreTime.EditorTools;
public static class CaveBuildValidation {
 static string Inspect(){string result="";for(int n=1;n<=5;n++){
  string path=CaveRoomBuilder.Folder+"/Cave_Room0"+n+".unity";var scene=SceneManager.GetSceneByPath(path);bool loaded=scene.IsValid()&&scene.isLoaded;if(!loaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
  int missing=all.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));if(missing>0)throw new Exception("Missing scripts: "+path);
  var room=all.Select(t=>t.GetComponent<CaveRoom>()).First(x=>x!=null);if(room.player==null||room.echo==null||room.view==null)throw new Exception("Missing cave reference");
  if(n>=4&&(room.resonance==null||room.resonance.support==null||room.resonance.graphic==null))throw new Exception("Missing resonance reference");
  if(n==5&&(room.timedGate==null||room.timedGate.plate==null||room.timedGate.solid==null||room.timedGate.graphic==null))throw new Exception("Missing timed gate reference");
  result+=n+": objects="+all.Length+", mushrooms="+room.mushrooms.Length+", hazards="+room.hazards.Length+", crumbles="+room.crumbles.Length+", checkpoints="+room.checkpoints.Length+", missing="+missing+"\n";if(!loaded)EditorSceneManager.CloseScene(scene,true);
 }return result;}
 public static string Run(){if(EditorApplication.isPlaying)throw new Exception("Stop Play first");var before=Inspect();CaveRoomBuilder.BuildLaterRooms();var after=Inspect();if(before!=after)throw new Exception("Generation not idempotent\n"+before+after);File.WriteAllText("Artifacts/QA/ChapterTwo-20261121/generation.txt","PASS: generation counts stable; missing-script/reference checks\n"+after);return after;}
}
