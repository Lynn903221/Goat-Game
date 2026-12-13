using UnityEngine;
namespace OneMoreTime {
public sealed class CaveMushroom : MonoBehaviour {
 public float flightTime;public Vector2 launchVelocity=new Vector2(7,18);
 public BoxCollider2D contact;
 public SpriteRenderer cap;
 public bool ceilingMounted;
 bool touching;float pulse;
 public int Bounces{get;private set;}
 public void ResetState(){touching=false;pulse=0;Bounces=0;}
 public bool Tick(PlayerMotor2D player,Vector2 previous,float dt){
  pulse=Mathf.Max(0,pulse-dt);if(cap!=null)cap.color=Color.Lerp(Color.white,new Color(.4f,1,1),pulse*3);
  var b=contact.bounds;var p=player.Position;
  bool overlap=p.x+player.tuning.width/2>b.min.x&&p.x-player.tuning.width/2<b.max.x&&p.y+player.tuning.height>b.min.y&&p.y<b.max.y;
  bool crossed=!ceilingMounted&&player.Velocity.y<=0&&previous.y>=b.max.y-.08f&&p.y<=b.max.y&&Mathf.Abs(p.x-b.center.x)<b.extents.x+player.tuning.width/2;
  if(!overlap&&!crossed){touching=false;return false;}
  if(!ceilingMounted&&(player.Velocity.y>0||previous.y<b.min.y-.1f))return false;
  if(touching)return false;touching=true;pulse=.3f;Bounces++;var velocity=launchVelocity;
  if(flightTime>0)velocity.x+=(transform.position.x-p.x)/flightTime;
  else if(launchVelocity.x==0)velocity.x=player.Velocity.x;
  player.Launch(velocity);return true;
 }
 public struct RewindState {public bool touching;public float pulse;public int bounces;}
 public RewindState CaptureRewind()=>new RewindState{touching=touching,pulse=pulse,bounces=Bounces};
 public void RestoreRewind(RewindState s){touching=s.touching;pulse=s.pulse;Bounces=s.bounces;if(cap!=null)cap.color=Color.Lerp(Color.white,new Color(.4f,1,1),pulse*3);}

}
}
