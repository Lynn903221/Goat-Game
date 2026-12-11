using UnityEngine;
using UnityEngine.SceneManagement;
namespace OneMoreTime {
// Only chapter progress crosses scenes. Players, checkpoints and memories remain room-local.
public static class CaveChapter {
 public const int RoomCount=7;
 static int requestedRoom;
 public static bool FlashUnlocked{get;private set;}
 public static void UnlockFlash(){FlashUnlocked=true;}
 public static float Elapsed{get;private set;}
 public static int Deaths{get;private set;}
 public static string Scene(int number)=>"Cave_Room0"+Mathf.Clamp(number,1,RoomCount);
 public static void Start(){FlashUnlocked=false;Elapsed=0;Deaths=0;requestedRoom=1;Time.timeScale=1;SceneManager.LoadScene(Scene(1));}
 public static void Standalone(int number){Leave();Time.timeScale=1;SceneManager.LoadScene(Scene(number));}
 public static void Leave(){FlashUnlocked=false;requestedRoom=0;Elapsed=0;Deaths=0;}
 public static bool ConsumeEntry(int number){bool valid=requestedRoom==number;requestedRoom=0;return valid;}
 public static void Tick(float dt){Elapsed+=dt;}
 public static void AddDeath(){Deaths++;}
 public static void Advance(int current){if(current>=RoomCount)return;requestedRoom=current+1;SceneManager.LoadScene(Scene(requestedRoom));}
}
}
