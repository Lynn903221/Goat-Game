using System.Collections.Generic;
using UnityEngine;
namespace OneMoreTime {
// Render-only copies reveal the other era without toggling any real objects,
// colliders, scripts or causal state. The live player remains above the window.
[DefaultExecutionOrder(1000)]
public sealed class ReplayEraWindow:MonoBehaviour {
 public RewindPlaytest replay;
 public float radius=2.6f;
 const int OverlayOrder=10000;
 sealed class Copy {
  public SpriteRenderer source,view;
  public ChapterEraGroup group;public int groupIndex;
  public int era=-1,damIndex=-1,climbGate=-1;public bool damIce;
 }
 sealed class MeshCopy {public MeshRenderer source,view;}
 readonly List<MeshCopy> meshCopies=new List<MeshCopy>();
 readonly List<Copy> copies=new List<Copy>();
 GameObject root;Material material,rimMaterial;Sprite white;
 SpriteRenderer sky,rim;TundraLandscape landscape;EraDam dam;
 bool lifted;int playerOrder,echoOrder;int playerLayer,echoLayer;
 void Build(){
  var meshes=new List<MeshRenderer>();var sources=new List<SpriteRenderer>();var groups=new List<ChapterEraGroup>();
  foreach(var obj in gameObject.scene.GetRootGameObjects()){
   sources.AddRange(obj.GetComponentsInChildren<SpriteRenderer>(true));
   meshes.AddRange(obj.GetComponentsInChildren<MeshRenderer>(true));
   groups.AddRange(obj.GetComponentsInChildren<ChapterEraGroup>(true));
   if(landscape==null)landscape=obj.GetComponentInChildren<TundraLandscape>(true);
  }
  dam=landscape!=null?landscape.dam:null;
  root=new GameObject("Replay era window - visuals only");root.transform.SetParent(transform,false);
  material=new Material(Resources.Load<Shader>("ReplayEraWindow"));
  rimMaterial=new Material(material);rimMaterial.SetFloat("_Rim",1);
  white=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),Vector2.one*.5f,Texture2D.whiteTexture.width);
  sky=Quad("Recorded era sky",material,OverlayOrder-1000);
  rim=Quad("Aura rim",rimMaterial,OverlayOrder+2000);
  foreach(var source in meshes){
   var mesh=source.GetComponent<MeshFilter>();if(mesh==null||source.GetComponent<TextMesh>()!=null)continue;
   var obj=new GameObject(source.name+" [era mesh]");obj.transform.SetParent(root.transform,false);obj.AddComponent<MeshFilter>().sharedMesh=mesh.sharedMesh;
   var view=obj.AddComponent<MeshRenderer>();view.sharedMaterial=material;meshCopies.Add(new MeshCopy{source=source,view=view});
  }
  foreach(var source in sources){
   if(source==replay.visual.renderer2D||source.GetComponentInParent<EchoSurface>()!=null)continue;
   var c=new Copy{source=source,groupIndex=-1};
   foreach(var group in groups){int index=System.Array.IndexOf(group.artwork,source);if(index>=0){c.group=group;c.groupIndex=index;break;}}
   if(landscape!=null){if(InRoots(source.transform,landscape.presentArt))c.era=0;else if(InRoots(source.transform,landscape.pastArt))c.era=1;}
   if(dam!=null)for(int i=0;i<dam.pastFlows.Length;i++){
    if(source.transform.IsChildOf(dam.pastFlows[i].transform)){c.damIndex=i;c.damIce=false;}
    if(source.transform.IsChildOf(dam.presentIce[i].transform)){c.damIndex=i;c.damIce=true;}
   }
   if(landscape!=null&&landscape.climb!=null){
    if(source.transform.IsChildOf(landscape.climb.waterfall.transform))c.climbGate=0;
    if(source.transform.IsChildOf(landscape.climb.waterfallIce.transform))c.climbGate=1;
   }
   var obj=new GameObject(source.name+" [era view]");obj.transform.SetParent(root.transform,false);
   c.view=obj.AddComponent<SpriteRenderer>();c.view.sharedMaterial=material;
   var pocket=source.GetComponentInParent<MistClearPocket>();if(pocket!=null){var props=new MaterialPropertyBlock();props.SetVector("_HoleCenter",pocket.center);props.SetFloat("_HoleRadius",pocket.radius);c.view.SetPropertyBlock(props);}
   copies.Add(c);
  }
 }
 static bool InRoots(Transform t,GameObject[] roots){foreach(var r in roots)if(r!=null&&t.IsChildOf(r.transform))return true;return false;}
 SpriteRenderer Quad(string name,Material mat,int order){var obj=new GameObject(name);obj.transform.SetParent(root.transform,false);var r=obj.AddComponent<SpriteRenderer>();r.sprite=white;r.sharedMaterial=mat;r.sortingOrder=order;return r;}
 void LateUpdate(){
  bool active=replay!=null&&replay.echo.Active&&replay.Memory!=null&&replay.CurrentEraPast!=replay.RecordedInPast;
  if(!active){if(root!=null)root.SetActive(false);RestoreOrder();return;}
  if(root==null)Build();root.SetActive(true);
  bool past=replay.RecordedInPast;Vector3 center=(Vector3)replay.echo.Pose.position+Vector3.up*.65f;
  material.SetVector("_Center",center);material.SetFloat("_Radius",radius);
  rimMaterial.SetVector("_Center",center);rimMaterial.SetFloat("_Radius",radius);
  sky.transform.position=rim.transform.position=center;sky.transform.localScale=rim.transform.localScale=Vector3.one*(radius*2);
  sky.color=landscape!=null?(past?landscape.pastSky:landscape.presentSky):replay.view.backgroundColor;
  rim.color=past?new Color(1,.78f,.46f,.65f):new Color(.68f,.87f,1,.65f);
  foreach(var c in copies){
   if(c.source==null){c.view.enabled=false;continue;}
   bool show=c.source.enabled&&c.source.gameObject.activeInHierarchy;
   Color color=c.source.color;int order=c.source.sortingOrder;
   if(c.era>=0)show=c.era==(past?1:0);
   if(c.group!=null){
    bool matches=c.group.activeInPast==past;
    show=(c.era<0||c.era==(past?1:0))&&(matches||!c.group.hideWhenInactive);
    if(c.groupIndex<c.group.activeColors.Length)color=c.group.activeColors[c.groupIndex];
    if(c.groupIndex<c.group.activeOrders.Length)order=c.group.activeOrders[c.groupIndex];
    if(!matches){color=new Color(color.r*.42f,color.g*.42f,color.b*.42f,color.a*.5f);order=Mathf.Min(-12,order-15);}
   }
   if(c.damIndex>=0)show=((c.damIndex%2==1)==dam.SelectedB)&&(c.damIce?!past:past);
   if(c.climbGate>=0)show=!landscape.climb.WaterfallOff&&(c.climbGate==0?past:!past);
   c.view.enabled=show;if(!show)continue;
   c.view.sprite=c.source.sprite;c.view.color=color;c.view.flipX=c.source.flipX;c.view.flipY=c.source.flipY;
   c.view.drawMode=c.source.drawMode;c.view.size=c.source.size;c.view.tileMode=c.source.tileMode;
   c.view.sortingOrder=OverlayOrder+Mathf.Clamp(order,-900,900);
   c.view.transform.SetPositionAndRotation(c.source.transform.position,c.source.transform.rotation);
   c.view.transform.localScale=c.source.transform.lossyScale;
  }
  foreach(var c in meshCopies){
   c.view.enabled=c.source!=null&&c.source.enabled&&c.source.gameObject.activeInHierarchy;if(!c.view.enabled)continue;
   c.view.sortingOrder=OverlayOrder+Mathf.Clamp(c.source.sortingOrder,-900,900);c.view.transform.SetPositionAndRotation(c.source.transform.position,c.source.transform.rotation);c.view.transform.localScale=c.source.transform.lossyScale;
  }
  if(!lifted){playerOrder=replay.visual.renderer2D.sortingOrder;playerLayer=replay.visual.renderer2D.sortingLayerID;echoOrder=replay.echo.visual.renderer2D.sortingOrder;echoLayer=replay.echo.visual.renderer2D.sortingLayerID;lifted=true;}
  replay.visual.renderer2D.sortingLayerID=replay.echo.visual.renderer2D.sortingLayerID=0;
  replay.visual.renderer2D.sortingOrder=OverlayOrder+3000;
  replay.echo.visual.renderer2D.sortingOrder=OverlayOrder+2500;
 }
 void RestoreOrder(){if(!lifted||replay==null)return;replay.visual.renderer2D.sortingOrder=playerOrder;replay.visual.renderer2D.sortingLayerID=playerLayer;replay.echo.visual.renderer2D.sortingOrder=echoOrder;replay.echo.visual.renderer2D.sortingLayerID=echoLayer;lifted=false;}
 void OnDisable(){if(root!=null)root.SetActive(false);RestoreOrder();}
 void OnDestroy(){RestoreOrder();if(root!=null)Destroy(root);if(material!=null)Destroy(material);if(rimMaterial!=null)Destroy(rimMaterial);if(white!=null)Destroy(white);}
}
}
