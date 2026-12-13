using UnityEngine;
namespace Area02ArtPreview{
[DefaultExecutionOrder(500)]public sealed class PreviewBackdrop:MonoBehaviour{
 public Camera view;public Vector2 follow;public Vector2 offset;public float repeatWidth;public bool cameraSky;Vector3 initial;
 void Awake(){initial=transform.localPosition;}
 void LateUpdate(){if(view==null)return;var c=view.transform.position;float x=c.x*follow.x;if(repeatWidth>0)x=Mathf.Floor(x/repeatWidth)*repeatWidth;transform.localPosition=new Vector3(initial.x+x+offset.x,initial.y+c.y*follow.y+offset.y,initial.z);}
}
}
