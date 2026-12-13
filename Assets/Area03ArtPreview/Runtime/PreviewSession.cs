using System.Linq;using UnityEngine;using UnityEngine.SceneManagement;using OneMoreTime;
namespace Area03ArtPreview{
public static class PreviewSession{
 public static PreviewLibrary Library{get;private set;}public static bool NewArt=true;static bool tourRequested;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){Library=null;NewArt=true;tourRequested=false;SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;}
 public static void Begin(PreviewLibrary data){Library=data;NewArt=true;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
 tourRequested=true;
#endif
 MainGameProgress.StartOver();GameStructure.StartArea(3);}
 public static void End(){Library=null;tourRequested=false;NewArt=true;}
 public static void Attach(PreviewLibrary data){Library=data;tourRequested=false;if(data.rooms.Any(r=>r.sceneName==SceneManager.GetActiveScene().name))Loaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);}
 static void Loaded(Scene scene,LoadSceneMode mode){if(Library==null)return;var style=Library.rooms.FirstOrDefault(r=>r.sceneName==scene.name);if(style==null){End();return;}var room=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<CaveRoom>(true)).FirstOrDefault();if(room==null||room.GetComponent<PreviewRoomStyle>()!=null)return;room.gameObject.AddComponent<PreviewRoomStyle>().Apply(style,Library);if(tourRequested)room.gameObject.AddComponent<PreviewTour>().Configure(room,Library);}
}}
