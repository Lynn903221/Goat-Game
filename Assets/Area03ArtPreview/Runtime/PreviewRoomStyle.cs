using System.Linq;using UnityEngine;using UnityEngine.InputSystem;using OneMoreTime;
namespace Area03ArtPreview{
[DefaultExecutionOrder(1100)]public sealed class PreviewRoomStyle:MonoBehaviour{
 public GameObject Overlay{get;private set;}public bool ShowingNew=>PreviewSession.NewArt;Renderer[] hidden;bool[] enabledBefore;PreviewLibrary library;CaveRoom room;bool initialized;
 public void Apply(RoomStyle style,PreviewLibrary data){room=GetComponent<CaveRoom>();library=data;hidden=style.hiddenRoots.Select(p=>CaveArtPath.Resolve(room.transform,p)?.GetComponent<Renderer>()).Where(r=>r!=null).Distinct().ToArray();enabledBefore=hidden.Select(r=>r.enabled).ToArray();Overlay=Instantiate(style.overlay,transform);Overlay.name="Area03 editable art overlay / no physics";MushroomArt.Dress(room,Overlay);GroundSpikes();WellCrystal.Dress(room,Overlay);foreach(var b in Overlay.GetComponentsInChildren<CaveSkin>(true))b.Bind(room);initialized=true;SetArt(PreviewSession.NewArt);}
 void GroundSpikes(){
  var skins=Overlay.GetComponentsInChildren<CaveSkin>(true);
  var ledge=skins.SelectMany(s=>s.targets).First(r=>r.name=="RockPlatformMiddle");
  var stones=Enumerable.Range(0,4).Select(i=>Resources.Load<Sprite>("CaveStone"+i)).ToArray();
  var crystal=Enumerable.Range(0,4).Select(i=>Resources.Load<Sprite>("ManorGlass"+i)).ToArray();
  foreach(var h in room.hazards.Where(h=>!h.falling&&(h.name=="Static spikes"||h.name=="Deadly furniture and lamp wreckage"))){
   var b=h.volume.bounds;
   bool rubble=h.name.StartsWith("Deadly"),wall=b.size.y>1;
   var row=skins.Where(s=>rubble?s.name.StartsWith("Broken crystal debris"):s.kind==CaveSkin.Kind.Hazard&&CaveArtPath.Resolve(room.transform,s.targetPath)==h.transform)
    .OrderBy(s=>wall?s.targets[0].bounds.center.y:s.targets[0].bounds.center.x).ToArray();
   if(row.Length==0)continue;
   float length=wall?b.size.y:b.size.x,depth=wall?b.size.x:b.size.y;
   int count=rubble?row.Length:Mathf.Clamp(Mathf.RoundToInt(length/(wall?.86f:1f)),1,row.Length);
   // The old artwork used one renderer per 0.65u. Only the art is thinned.
   for(int i=count;i<row.Length;i++)row[i].targets[0].gameObject.SetActive(false);
   int seed=Mathf.RoundToInt(b.center.x*37+b.center.y*83);
   var dice=new System.Random(seed);
   float cursor=0;
   int previous=-1;
   for(int i=0;i<count;i++){
    float end=i==count-1?length:length*(i+1+(float)(dice.NextDouble()-.5)*.18f)/count;
    float width=end-cursor;
    int v;
    do{v=dice.Next(4);}while(v==previous||(!rubble&&(v&1)==1&&(previous&1)==1&&previous>=0));
    if(count==1)v=0;
    previous=v;
    float reach=count==1?1f:((i+seed)&1)==0?.97f+.03f*(float)dice.NextDouble():.79f+.11f*(float)dice.NextDouble();
    var r=row[i].targets[0];
    r.sprite=rubble&&crystal[v]?crystal[v]:stones[v];row[i].copyTint=false;r.color=Color.white;
    r.flipX=dice.Next(2)==1;
    float centre=cursor+width*.5f;
    const float seat=.035f;
    // The fixed side strip in Room01 faces left. Anchor it against the right wall.
    r.transform.rotation=wall?Quaternion.Euler(0,0,90):Quaternion.identity;
    r.transform.position=wall?new Vector3(b.max.x+seat,b.min.y+centre,.03f):new Vector3(b.min.x+centre,b.min.y-seat,.03f);
    r.transform.localScale=new Vector3(width/r.sprite.bounds.size.x,(depth*reach+seat)/r.sprite.bounds.size.y,1);
    r.sortingOrder=9;
    cursor=end;
   }
   if(rubble||wall)continue;
   foreach(var q in skins.Where(s=>s.name.StartsWith("Quartz vein")&&s.targets[0].bounds.Intersects(new Bounds(b.center,b.size+Vector3.forward*2))))q.targets[0].gameObject.SetActive(false);
   // A single stone lip bridges the transparent margin and the coarse strata.
   var edge=new GameObject("Ground spike ledge").AddComponent<SpriteRenderer>();
   edge.transform.SetParent(Overlay.transform,false);edge.sprite=ledge.sprite;edge.sharedMaterial=ledge.sharedMaterial;
   edge.drawMode=SpriteDrawMode.Tiled;edge.size=new Vector2(b.size.x,1);edge.sortingOrder=5;
   edge.transform.position=new Vector3(b.min.x,b.min.y-1,.04f);
  }
 }
 public void SetArt(bool value){PreviewSession.NewArt=value;if(!initialized)return;Overlay.SetActive(value);for(int i=0;i<hidden.Length;i++)if(hidden[i]!=null){var c=hidden[i].GetComponent<CaveCrumble>();hidden[i].enabled=value?false:c!=null?!c.Collapsed:enabledBefore[i];}}
 void LateUpdate(){if(!initialized)return;var k=PreviewSession.Library?Keyboard.current:null;if(k!=null&&k.f8Key.wasPressedThisFrame)SetArt(!ShowingNew);if(ShowingNew)foreach(var r in hidden)if(r!=null)r.enabled=false;}
}
}
