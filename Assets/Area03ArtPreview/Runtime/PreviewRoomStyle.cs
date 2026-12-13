using System.Linq;using UnityEngine;using UnityEngine.InputSystem;using OneMoreTime;
namespace Area03ArtPreview{
[DefaultExecutionOrder(1100)]public sealed class PreviewRoomStyle:MonoBehaviour{
 public GameObject Overlay{get;private set;}public bool ShowingNew=>PreviewSession.NewArt;Renderer[] hidden;bool[] enabledBefore;PreviewLibrary library;CaveRoom room;bool initialized;
 public void Apply(RoomStyle style,PreviewLibrary data){room=GetComponent<CaveRoom>();library=data;hidden=style.hiddenRoots.Select(p=>CaveArtPath.Resolve(room.transform,p)?.GetComponent<Renderer>()).Where(r=>r!=null).Distinct().ToArray();enabledBefore=hidden.Select(r=>r.enabled).ToArray();Overlay=Instantiate(style.overlay,transform);Overlay.name="Area03 editable art overlay / no physics";foreach(var b in Overlay.GetComponentsInChildren<CaveSkin>(true))b.Bind(room);initialized=true;SetArt(PreviewSession.NewArt);}
 public void SetArt(bool value){PreviewSession.NewArt=value;if(!initialized)return;Overlay.SetActive(value);for(int i=0;i<hidden.Length;i++)if(hidden[i]!=null){var c=hidden[i].GetComponent<CaveCrumble>();hidden[i].enabled=value?false:c!=null?!c.Collapsed:enabledBefore[i];}}
 void LateUpdate(){if(!initialized)return;var k=Keyboard.current;if(k!=null&&k.f8Key.wasPressedThisFrame)SetArt(!ShowingNew);if(ShowingNew)foreach(var r in hidden)if(r!=null)r.enabled=false;}
}
}
