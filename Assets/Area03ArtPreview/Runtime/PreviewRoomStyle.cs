using System.Linq;using UnityEngine;using UnityEngine.InputSystem;using OneMoreTime;
namespace Area03ArtPreview{
[DefaultExecutionOrder(1100)]public sealed class PreviewRoomStyle:MonoBehaviour{
 public GameObject Overlay{get;private set;}public bool ShowingNew=>PreviewSession.NewArt;Renderer[] hidden;bool[] enabledBefore;PreviewLibrary library;CaveRoom room;bool initialized;
 public void Apply(RoomStyle style,PreviewLibrary data){room=GetComponent<CaveRoom>();library=data;hidden=style.hiddenRoots.Select(p=>CaveArtPath.Resolve(room.transform,p)?.GetComponent<Renderer>()).Where(r=>r!=null).Distinct().ToArray();enabledBefore=hidden.Select(r=>r.enabled).ToArray();Overlay=Instantiate(style.overlay,transform);Overlay.name="Area03 editable art overlay / no physics";GroundSpikes();foreach(var b in Overlay.GetComponentsInChildren<CaveSkin>(true))b.Bind(room);initialized=true;SetArt(PreviewSession.NewArt);}
 void GroundSpikes(){
  var skins=Overlay.GetComponentsInChildren<CaveSkin>(true);
  var ledge=skins.SelectMany(s=>s.targets).First(r=>r.name=="RockPlatformMiddle");
  var stones=Enumerable.Range(0,4).Select(i=>Resources.Load<Sprite>("CaveStone"+i)).ToArray();
  int[] pattern={0,2,1,3,1,0,3,2,0,1,2,3,0,2,3,1};
  foreach(var h in room.hazards.Where(h=>!h.falling&&(h.name=="Static spikes"||h.name=="Deadly furniture and lamp wreckage"))){
   var b=h.volume.bounds;
   if(b.size.y>1)continue;
   bool rubble=h.name.StartsWith("Deadly");
   var row=skins.Where(s=>rubble?s.name.StartsWith("Broken crystal debris"):s.kind==CaveSkin.Kind.Hazard&&CaveArtPath.Resolve(room.transform,s.targetPath)==h.transform).OrderBy(s=>s.targets[0].bounds.center.x).ToArray();
   if(row.Length==0)continue;
   float step=b.size.x/row.Length;
   for(int i=0;i<row.Length;i++){
    int v=pattern[(i+Mathf.RoundToInt(b.center.x))%pattern.Length];
    if(row.Length==1)v=3;
    var r=row[i].targets[0];r.sprite=stones[v];row[i].copyTint=false;r.color=Color.white;
    r.transform.rotation=Quaternion.identity;
    r.transform.position=new Vector3(b.min.x+(i+.5f)*step,b.min.y-.035f,.03f);
    r.transform.localScale=new Vector3(step/r.sprite.bounds.size.x,(v==2?.51f:v==1?.62f:.73f)/r.sprite.bounds.size.y,1);
    r.sortingOrder=9;
   }
   if(rubble)continue;
   foreach(var q in skins.Where(s=>s.name.StartsWith("Quartz vein")&&s.targets[0].bounds.Intersects(new Bounds(b.center,b.size+Vector3.forward*2))))q.targets[0].gameObject.SetActive(false);
   // A single stone lip bridges the transparent margin and the coarse strata.
   var edge=new GameObject("Ground spike ledge").AddComponent<SpriteRenderer>();
   edge.transform.SetParent(Overlay.transform,false);edge.sprite=ledge.sprite;edge.sharedMaterial=ledge.sharedMaterial;
   edge.drawMode=SpriteDrawMode.Tiled;edge.size=new Vector2(b.size.x,1);edge.sortingOrder=5;
   edge.transform.position=new Vector3(b.min.x,b.min.y-1,.04f);
  }
 }
 public void SetArt(bool value){PreviewSession.NewArt=value;if(!initialized)return;Overlay.SetActive(value);for(int i=0;i<hidden.Length;i++)if(hidden[i]!=null){var c=hidden[i].GetComponent<CaveCrumble>();hidden[i].enabled=value?false:c!=null?!c.Collapsed:enabledBefore[i];}}
 void LateUpdate(){if(!initialized)return;var k=Keyboard.current;if(k!=null&&k.f8Key.wasPressedThisFrame)SetArt(!ShowingNew);if(ShowingNew)foreach(var r in hidden)if(r!=null)r.enabled=false;}
}
}
