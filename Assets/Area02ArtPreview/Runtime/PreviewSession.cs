using System.Linq;using UnityEngine;using UnityEngine.SceneManagement;using UnityEngine.InputSystem;using OneMoreTime;
namespace Area02ArtPreview{
// Scoped presentation session. It never changes campaign data, collisions or controller settings.
public static class PreviewSession{
 public static PreviewLibrary Library{get;private set;}public static bool NewArt=true;static bool tourRequested;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){Library=null;NewArt=true;tourRequested=false;SceneManager.sceneLoaded-=Loaded;SceneManager.sceneLoaded+=Loaded;}
 public static void Begin(PreviewLibrary library){Library=library;NewArt=true;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
tourRequested=true;
#endif
MainGameProgress.StartOver();GameStructure.StartArea(2);}
 public static void End(){Library=null;NewArt=true;tourRequested=false;}
 public static void Attach(PreviewLibrary library){tourRequested=false;Library=library;if(library.rooms.Any(r=>r.sceneName==SceneManager.GetActiveScene().name))Loaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);}
 // A single scene callback owns both paths. Never start a journey from here.
 static void Loaded(Scene scene,LoadSceneMode mode){
  int slot=GameStructure.Slot(scene.name);
  if(slot<0 || slot/3!=2-1 || scene.path!=GameStructure.ScenePath(scene.name)){
   if(mode==LoadSceneMode.Single)End();
   return;
  }
  bool preview=Library!=null;
  var data=preview?Library:CampaignArt.Load<PreviewLibrary>(2);
  if(!data)return;
  var style=data.rooms.FirstOrDefault(r=>r.sceneName==scene.name);
  if(style==null || !style.overlay){Debug.LogError("Missing art for "+scene.path);return;}
  var room=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MainRoom>(true)).FirstOrDefault();
  if(!room || room.GetComponent<PreviewRoomStyle>())return;
  if(!preview)NewArt=true;
  room.gameObject.AddComponent<PreviewRoomStyle>().Apply(style,data);
  if(preview && tourRequested)room.gameObject.AddComponent<PreviewTour>().Configure(room,data);
 }
}
}
