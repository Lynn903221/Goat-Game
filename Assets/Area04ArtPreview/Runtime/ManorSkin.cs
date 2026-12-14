using UnityEngine;using OneMoreTime;
namespace Area04ArtPreview{
// Only reads authoritative game state. No collision, signal, countdown or history writes.
[DefaultExecutionOrder(950)]public sealed class ManorSkin:MonoBehaviour{
 public enum Kind{Decoration,Surface,Haunted,Lamp,Ghost,Plate,Gate,Clue,Cable,Weight}
 public Kind kind;public string targetPath;public SpriteRenderer[] targets;public Sprite[] frames;public float fps;public bool copyTint;public int index=-1;public Transform rotor;public SpriteRenderer caution;public Transform source;public float visualClock;public bool visualPlaying=true;
 CaveRoom room;SpriteRenderer original;Collider2D solid;CaveChandelier lamp;ManorLift lift;Vector3 offset;Color[] colors;float restLength;Quaternion rotation;
 LineRenderer suspension;
 void AttachChain(){
  if(kind!=Kind.Lamp||lamp==null||lamp.chain==null)return;
  suspension=new GameObject("Suspension / iron").AddComponent<LineRenderer>();
  suspension.transform.SetParent(transform,false);
  suspension.sharedMaterial=lamp.chain.sharedMaterial;
  suspension.useWorldSpace=true;
  suspension.positionCount=2;
  suspension.sortingOrder=8;
  suspension.startWidth=suspension.endWidth=.095f;
  suspension.startColor=suspension.endColor=new Color(.48f,.61f,.68f);
 }
 public void Bind(CaveRoom owner){room=owner;source=CaveArtPath.Resolve(room.transform,targetPath);if(source==null)throw new System.InvalidOperationException("Missing manor art source "+targetPath);original=source.GetComponent<SpriteRenderer>();solid=source.GetComponent<Collider2D>();lamp=source.GetComponentInParent<CaveChandelier>();lift=source.GetComponent<ManorLift>();AttachChain();offset=transform.position-source.position;colors=System.Array.ConvertAll(targets,r=>r.color);rotation=transform.rotation;if(lift!=null)restLength=Vector3.Distance(lift.cable.GetPosition(0),lift.cable.GetPosition(1));Present();}
 public void Sample(float t){visualClock=t;Present();}
 public void Present(){if(room==null||source==null)return;transform.position=source.position+offset;if(kind==Kind.Lamp)transform.rotation=source.rotation*rotation;bool visible=source.gameObject.activeInHierarchy;int frame=0;Color tint=copyTint&&original!=null?original.color:Color.white;
 if(kind==Kind.Surface&&solid!=null)visible&=solid.enabled;
 if(kind==Kind.Haunted){bool held=solid==null||!solid.enabled;frame=held?1:0;tint=held?new Color(1,1,1,.63f):Color.white;if(caution!=null)caution.enabled=visible&&held;}
 if(kind==Kind.Lamp&&lamp!=null){bool haunted=room.manor.red.Contains(lamp);frame=haunted?1:0;visible&=lamp.lamp.gameObject.activeInHierarchy;if(caution!=null){caution.enabled=visible&&!lamp.Falling;caution.color=haunted?new Color(.95f,.22f,.28f):new Color(.35f,.9f,1);}}
 if(suspension){
  suspension.enabled=visible&&!lamp.Falling;
  if(suspension.enabled){
   suspension.SetPosition(0,lamp.chain.GetPosition(0));
   suspension.SetPosition(1,source.position+Vector3.down*.25f);
  }
 }
 if(kind==Kind.Plate&&index>=0){var s=room.manor.Current;bool active=index<3?index<s.entry:index<6?index-3<s.sequence:s.stairTime>=0&&s.stairTime<4.41f;bool contact=s.contact==index;frame=active?2:contact?1:0;}
 if(kind==Kind.Gate&&solid!=null&&!solid.enabled)tint.a=.14f;
 if(fps>0&&frames!=null&&frames.Length>0)frame=Mathf.FloorToInt(visualClock*fps)%frames.Length;
 if(kind==Kind.Cable&&lift!=null){var a=lift.cable.GetPosition(0);var b=lift.cable.GetPosition(1);float length=Vector3.Distance(a,b);var r=targets[0];var axis=(a-b).normalized;float angle=Mathf.Atan2(-axis.x,axis.y)*Mathf.Rad2Deg;var q=Quaternion.Euler(0,0,angle);r.transform.SetPositionAndRotation(b+q*new Vector3(r.sprite.pivot.x/r.sprite.rect.width-.5f,(r.sprite.pivot.y/r.sprite.rect.height)*length,0),q);r.size=new Vector2(1,length);if(rotor!=null){rotor.position=a;rotor.rotation=Quaternion.Euler(0,0,(length-restLength)/.375f*Mathf.Rad2Deg);}}
 for(int i=0;i<targets.Length;i++){var r=targets[i];if(r==null)continue;r.enabled=visible;if(frames!=null&&frames.Length>0)r.sprite=frames[Mathf.Clamp(frame,0,frames.Length-1)];r.color=colors[i]*tint;}
 }
 void LateUpdate(){if(visualPlaying)visualClock+=Time.unscaledDeltaTime;Present();}
}}
