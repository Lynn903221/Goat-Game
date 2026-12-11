using UnityEngine;
namespace OneMoreTime {
public sealed class CaveHazard : MonoBehaviour {
 public BoxCollider2D volume;
 public bool falling;
 public float triggerDistance=2.2f,warningDelay=.42f,fallSpeed=0;
 public float Warning{get;private set;}=-1;
 public bool Spent{get;private set;}
 Vector3 origin;bool initialized;SpriteRenderer[] graphics;
 public void ResetState(){if(!initialized){origin=transform.position;initialized=true;graphics=GetComponentsInChildren<SpriteRenderer>();}transform.position=origin;Warning=-1;fallSpeed=0;Spent=false;gameObject.SetActive(true);if(falling)foreach(var sr in graphics)sr.color=Color.white;}
 public void Tick(Vector2 player,Vector2 echo,bool echoActive,float dt){
  if(!falling||Spent)return;
  if(Warning<0){bool near=Below(player)||(echoActive&&Below(echo));if(near)Warning=warningDelay;}
  else if(Warning>0)Warning=Mathf.Max(0,Warning-dt);
  if(Warning>=0&&falling&&graphics!=null){float flash=.5f+.5f*Mathf.Sin((warningDelay-Warning)*40);foreach(var sr in graphics)sr.color=Color.Lerp(Color.white,new Color(1,.35f,.15f),flash);}
  if(Warning==0){fallSpeed+=28*dt;transform.position+=Vector3.down*fallSpeed*dt;if(transform.position.y<origin.y-18){Spent=true;gameObject.SetActive(false);}}
 }
 bool Below(Vector2 p)=>Mathf.Abs(p.x-origin.x)<triggerDistance&&p.y<origin.y&&p.y>origin.y-12;
 public bool Hits(Vector2 previous,Vector2 current,PlayerTuning tuning){
  if(Spent)return false;
  // Swept player bounds prevent skipping a narrow spike/pool at mushroom speed.
  Vector2 a=previous+Vector2.up*tuning.height*.5f,b=current+Vector2.up*tuning.height*.5f;
  var bounds=volume.bounds;bounds.Expand(new Vector3(tuning.width-.10f,tuning.height-.12f,0));
  if(bounds.Contains(a)||bounds.Contains(b))return true;
  Vector2 delta=b-a;float length=delta.magnitude;return length>0&&bounds.IntersectRay(new Ray(a,new Vector3(delta.x,delta.y,0)/length),out float distance)&&distance<=length;
 }
 public struct RewindState {public Vector3 position;public float warning,speed;public bool spent,active;}
 public RewindState CaptureRewind()=>new RewindState{position=transform.position,warning=Warning,speed=fallSpeed,spent=Spent,active=gameObject.activeSelf};
 public void RestoreRewind(RewindState s){transform.position=s.position;Warning=s.warning;fallSpeed=s.speed;Spent=s.spent;gameObject.SetActive(s.active);if(graphics!=null)foreach(var sr in graphics)sr.color=Color.white;}

}
}
