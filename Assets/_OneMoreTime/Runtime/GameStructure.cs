using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace OneMoreTime {
// One source of truth for displayed areas, progression and direct practice entry.
public static class GameStructure {
 public static readonly string[] Parts={"森林","瀑布","洞窟","宅邸","雪地／櫻花林"};
 public static readonly string[] Abilities={"定格","錄影與回放","進階回放","閃光","懷舊濾鏡"};
 public static readonly string[] RoomScenes={"Main_Room01","Main_Room02","Main_Room03","Main_Room05","Main_Room06","Main_Room08",
  "Area03_Room01","Area03_Room02","Area03_Room03","Area04_Room01","Area04_Room02","Area04_Room03"};
 public static readonly int[] ExistingRooms={1,2,3,5,6,8};
 public const int AvailableAreas=4;
 static bool selectionRequested;
 public static bool ConsumeSelectionRequest(){bool value=selectionRequested;selectionRequested=false;return value;}
 public static void OpenSelection(){selectionRequested=true;SceneFlow.Load(0);}
 public static string ScenePath(string scene)=>"Assets/_OneMoreTime/Scenes/"+(scene.StartsWith("Area")?"Campaign/":"")+scene+".unity";
 public static string CurrentLabel {get{int slot=Slot(SceneManager.GetActiveScene().name);return slot>=0?Label(slot):"";}}
 public static int Slot(string scene)=>Array.IndexOf(RoomScenes,scene);
 public static string Label(int slot)=>Parts[slot/3]+" "+(slot/3+1)+"-"+(slot%3+1);
 public static string Next(string scene){if(scene=="Main_Room04")return "Main_Room05";if(scene=="Main_Room07")return "Main_Room08";return scene;}
 public static void PrepareArea(int area){if(area>=2)MainGameProgress.GrantReplay();if(area>=4)MainGameProgress.GrantReplayUpgrade();}
 public static void StartArea(int area){
  if(area<1||area>AvailableAreas)return;
  if(!MainGameProgress.IsMainJourney)MainGameProgress.StartOver();
  CaveChapter.Leave();PrepareArea(area);Time.timeScale=1;SceneManager.LoadScene(RoomScenes[(area-1)*3]);
 }
 public static bool Advance(string current){
  int slot=Slot(current);if(slot<0||slot+1>=RoomScenes.Length)return false;
  PrepareArea((slot+1)/3+1);Time.timeScale=1;SceneManager.LoadScene(RoomScenes[slot+1]);return true;
 }
 public static void OpenRoom(int slot){if(slot<0||slot>=RoomScenes.Length)return;CaveChapter.Leave();MainGameProgress.BeginDebug();PrepareArea(slot/3+1);Time.timeScale=1;SceneManager.LoadScene(RoomScenes[slot]);}
 public static void OpenAbility(int tier){if(tier<1||tier>5)return;if(tier==4){OpenRoom(9);return;}CaveChapter.Leave();MainGameProgress.BeginDebug();PrepareArea(tier);if(tier==3)MainGameProgress.GrantReplayUpgrade();Time.timeScale=1;SceneManager.LoadScene("Debug_Ability"+tier);}
 public static void OpenAssets(){CaveChapter.Leave();MainGameProgress.BeginDebug();Time.timeScale=1;SceneManager.LoadScene("Debug_AssetSpace");}
}
}
