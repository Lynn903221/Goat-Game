using UnityEngine;
namespace Area05ArtPreview{
public sealed class FifthSkin:MonoBehaviour{
 public string path;
 public SpriteRenderer target;
 SpriteRenderer source;
 Vector3 offset;
 public void Bind(Transform root){
  source=ArtPath.Resolve(root,path).GetComponent<SpriteRenderer>();
  offset=transform.position-source.transform.position;
 }
 public void Sync(){
  target.enabled=source&&source.enabled&&source.gameObject.activeInHierarchy&&source.color.a>.001f;
  if(!target.enabled)return;
  transform.position=source.transform.position+offset;
  target.sortingOrder=source.sortingOrder;
  float shade=source.sortingOrder<=-12?.48f:1;
  target.color=new Color(shade,shade,shade,source.color.a);
 }
}}
