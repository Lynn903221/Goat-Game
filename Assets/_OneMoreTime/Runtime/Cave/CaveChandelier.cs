using UnityEngine;
namespace OneMoreTime {
// A one-way foothold until its first landing. Only artwork shakes; simulation owns the drop.
public sealed class CaveChandelier : MonoBehaviour {
 public BoxCollider2D solid;public Transform lamp;public LineRenderer chain;
 public float shakeSeconds=1.65f;
 public bool Triggered{get;private set;}public bool Falling{get;private set;}
 public float Remaining{get;private set;}
 Vector3 origin,lampOrigin;float speed;bool initialized;
 void Init(){if(initialized)return;initialized=true;origin=transform.position;lampOrigin=lamp.localPosition;}
 public void ResetState(){Init();transform.position=origin;lamp.localPosition=lampOrigin;lamp.localRotation=Quaternion.identity;Triggered=Falling=false;Remaining=shakeSeconds;speed=0;solid.enabled=true;if(chain!=null)chain.enabled=true;}
 public void Possess(){Init();Triggered=true;}
 public void Tick(PlayerMotor2D player,float dt){
  Init();if(!Triggered&&player.Grounded&&player.GroundCollider==solid)Triggered=true;
  if(!Triggered)return;
  if(!Falling){Remaining=Mathf.Max(0,Remaining-dt);lamp.localPosition=lampOrigin+Vector3.right*Mathf.Sin((shakeSeconds-Remaining)*32)*.06f;lamp.localRotation=Quaternion.Euler(0,0,Mathf.Sin((shakeSeconds-Remaining)*26)*4);
   if(Remaining<=0){Falling=true;solid.enabled=false;if(chain!=null)chain.enabled=false;}}
  if(Falling){speed+=24*dt;transform.position+=Vector3.down*speed*dt;if(transform.position.y<origin.y-22){lamp.gameObject.SetActive(false);}}
 }
 public void Restore(){lamp.gameObject.SetActive(true);ResetState();}
 public struct RewindState {public Vector3 position,lamp;public Quaternion rotation;public float speed,remaining;public bool triggered,falling,visible;}
 public RewindState CaptureRewind(){Init();return new RewindState{position=transform.position,lamp=lamp.localPosition,rotation=lamp.localRotation,speed=speed,remaining=Remaining,triggered=Triggered,falling=Falling,visible=lamp.gameObject.activeSelf};}
 public void RestoreRewind(RewindState s){Init();transform.position=s.position;lamp.localPosition=s.lamp;lamp.localRotation=s.rotation;speed=s.speed;Remaining=s.remaining;Triggered=s.triggered;Falling=s.falling;lamp.gameObject.SetActive(s.visible);solid.enabled=!Falling;if(chain!=null)chain.enabled=!Falling;}

}
}
