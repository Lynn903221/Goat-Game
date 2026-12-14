using System.Linq;using UnityEngine;using UnityEngine.InputSystem;using OneMoreTime;
namespace Area04ArtPreview{[DefaultExecutionOrder(1100)]public sealed class PreviewRoomStyle:MonoBehaviour{
 public GameObject Overlay{get;private set;}public bool ShowingNew=>PreviewSession.NewArt;Renderer[] hidden;bool[] originalEnabled;CaveRoom room;ManorJourney.Inscription[] labels;bool ready;
 public void Apply(RoomStyle style,PreviewLibrary data){room=GetComponent<CaveRoom>();hidden=style.hiddenRoots.SelectMany(p=>{var t=CaveArtPath.Resolve(room.transform,p);return t!=null?t.GetComponents<Renderer>():new Renderer[0];}).Concat(room.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.name=="Freeze hint star")).Distinct().ToArray();originalEnabled=hidden.Select(r=>r.enabled).ToArray();labels=room.manor.inscriptions.ToArray();Overlay=Instantiate(style.overlay,transform);Overlay.name="Area04 editable art overlay / no physics";DressShards();PrepareGallery();foreach(var s in Overlay.GetComponentsInChildren<ManorSkin>(true))s.Bind(room);ready=true;SetArt(PreviewSession.NewArt);}
 CaveFog vaultFog;
 SpriteRenderer veil;
 Sprite veilSprite;
 void PrepareGallery(){
  if(room.areaRoom!=3)return;
  vaultFog=room.GetComponentsInChildren<CaveFog>().FirstOrDefault(f=>f.area.Contains(new Vector2(4,18)));
  if(!vaultFog)return;
  // Cover the picture and doorway behind the soft cloud edges, without changing flash reach.
  veil=new GameObject("Gallery mist core").AddComponent<SpriteRenderer>();
  veil.transform.SetParent(Overlay.transform,false);
  veil.transform.position=new Vector3(1.6f,18.5f,0);
  veil.transform.localScale=new Vector3(14.8f,9,1);
  var tex=Texture2D.whiteTexture;
  veil.sprite=veilSprite=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),Vector2.one*.5f,tex.width);
  veil.sharedMaterial=vaultFog.clouds[0].sharedMaterial;
  veil.sortingOrder=69;
  veil.color=new Color(.64f,.71f,.75f);
  SyncMist();
 }
 void SyncMist(){
  if(veil)veil.enabled=!vaultFog.Cleared&&vaultFog.clouds[0].enabled&&vaultFog.gameObject.activeInHierarchy;
 }

 void DressShards(){
  var skins=Overlay.GetComponentsInChildren<ManorSkin>(true);
  var glass=Enumerable.Range(0,4).Select(i=>Resources.Load<Sprite>("ManorGlass"+i)).ToArray();
  int[] order={1,0,2,3,2,1,3,0,1,2,0,3,1,0,2,1,3,2,0};
  foreach(var h in room.hazards.Where(h=>h.name=="Deadly furniture and lamp wreckage")){
   var b=h.volume.bounds;
   var row=skins.Where(s=>s.name.StartsWith("Broken crystal debris")&&Mathf.Abs(s.transform.position.y-b.center.y)<.5f).OrderBy(s=>s.transform.position.x).ToArray();
   float top=Overlay.GetComponentsInChildren<SpriteRenderer>().First(r=>r.name.StartsWith("Wreckage support Floor")&&Mathf.Abs(r.bounds.center.x-b.center.x)<.1f).bounds.max.y;
   foreach(var wood in skins.Where(s=>s.name.StartsWith("Splintered chair leg")&&Mathf.Abs(s.transform.position.y-b.center.y)<1)){
    var plank=wood.targets[0];
    plank.transform.position+=Vector3.up*(top+.035f-plank.bounds.center.y);
    plank.sortingOrder=7;
   }
   float x=b.min.x;
   for(int i=0;i<row.Length;i++){
    int v=order[(i+Mathf.RoundToInt(b.min.x))%order.Length];
    float end=i==row.Length-1?b.max.x:b.min.x+i+1+(v==0?-.18f:v==2?.13f:0);
    var r=row[i].targets[0];r.sprite=glass[v];r.color=Color.white;r.transform.rotation=Quaternion.identity;
    r.transform.position=new Vector3((x+end)/2,top-.025f,.03f);
    r.transform.localScale=new Vector3((end-x)/r.sprite.bounds.size.x,(b.max.y-top-(v==2?.26f:v==1?.1f:0))/r.sprite.bounds.size.y,1);
    x=end;
   }
  }
  int k=0;
  foreach(var s in skins.Where(s=>s.kind==ManorSkin.Kind.Weight)){
   var r=s.targets[1];r.sprite=glass[k++==0?3:1];r.transform.localPosition=new Vector3(0,.06f,0);r.transform.localScale=new Vector3(1.35f/r.sprite.bounds.size.x,1/r.sprite.bounds.size.y,1);
  }
 }
 public void SetArt(bool value){PreviewSession.NewArt=value;if(!ready)return;Overlay.SetActive(value);for(int i=0;i<hidden.Length;i++)if(hidden[i]!=null)hidden[i].enabled=value?false:originalEnabled[i];for(int i=0;i<labels.Length;i++){var label=labels[i];if(value&&room.manor.clues.Contains(label.anchor.gameObject)){label.text="";label.size=0;}room.manor.inscriptions[i]=label;}}
 void LateUpdate(){if(!ready)return;SyncMist();var k=PreviewSession.Library?Keyboard.current:null;if(k!=null&&k.f8Key.wasPressedThisFrame)SetArt(!ShowingNew);if(ShowingNew)foreach(var r in hidden)if(r!=null)r.enabled=false;}
 void OnDestroy(){if(veilSprite)Destroy(veilSprite);if(room!=null&&labels!=null)for(int i=0;i<labels.Length;i++)room.manor.inscriptions[i]=labels[i];}
}}
