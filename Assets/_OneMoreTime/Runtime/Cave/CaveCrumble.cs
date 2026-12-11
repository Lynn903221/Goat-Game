using UnityEngine;
namespace OneMoreTime {
public sealed class CaveCrumble : MonoBehaviour {
 public BoxCollider2D solid;public SpriteRenderer graphic;
 public float breakDelay=.72f;
 [Tooltip("0: reset only on death/retry. Positive: also regrow after this many seconds.")]
 public float regrowDelay;
 public float Remaining{get;private set;}=-1;public bool Collapsed{get;private set;}
 float regrow;
 public void Tick(PlayerMotor2D player,float dt){
  if(Collapsed){if(regrowDelay>0){regrow+=dt;if(regrow>=regrowDelay&&Mathf.Abs(player.Position.x-transform.position.x)>solid.size.x/2+player.tuning.width)ResetState();}return;}
  if(Remaining<0&&player.Grounded&&player.GroundCollider==solid)Remaining=breakDelay;
  if(Remaining<0)return;Remaining-=dt;graphic.color=Mathf.FloorToInt(Remaining*20)%2==0?new Color(1,.5f,.85f):Color.white;
  if(Remaining<=0){Collapsed=true;solid.enabled=false;graphic.enabled=false;}
 }
 public void ResetState(){Remaining=-1;Collapsed=false;regrow=0;solid.enabled=true;graphic.enabled=true;graphic.color=Color.white;}
 public struct RewindState {public float remaining,regrow;public bool collapsed;public Color color;}
 public RewindState CaptureRewind()=>new RewindState{remaining=Remaining,regrow=regrow,collapsed=Collapsed,color=graphic.color};
 public void RestoreRewind(RewindState s){Remaining=s.remaining;regrow=s.regrow;Collapsed=s.collapsed;solid.enabled=graphic.enabled=!Collapsed;graphic.color=s.color;}

}
}
