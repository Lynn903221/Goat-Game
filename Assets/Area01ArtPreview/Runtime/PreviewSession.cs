using System.Linq;using UnityEngine;using UnityEngine.SceneManagement;using UnityEngine.InputSystem;using OneMoreTime;
namespace Area01ArtPreview{
// Scoped presentation session. It never changes campaign data, collisions or controller settings.
public static class PreviewSession{
 public static PreviewLibrary Library{get;private set;}public static bool NewArt=true;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){Library=null;NewArt=true;SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;}
 public static void Begin(PreviewLibrary library){Library=library;NewArt=true;MainGameProgress.StartOver();GameStructure.StartArea(1);}
 public static void End(){Library=null;NewArt=true;}
 public static void Attach(PreviewLibrary library){Library=library;Loaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);}
 static void Loaded(Scene scene,LoadSceneMode mode){if(Library==null)return;var style=Library.rooms.FirstOrDefault(r=>r.sceneName==scene.name);if(style==null){Library=null;return;}var room=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MainRoom>(true)).FirstOrDefault();if(room==null||room.GetComponent<PreviewRoomStyle>()!=null)return;room.gameObject.AddComponent<PreviewRoomStyle>().Apply(style,Library);}
}
}
