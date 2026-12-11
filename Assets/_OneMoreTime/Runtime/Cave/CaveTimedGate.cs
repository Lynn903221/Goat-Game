using UnityEngine;
namespace OneMoreTime {
public sealed class CaveTimedGate : MonoBehaviour {
 public PressurePlate plate;public BoxCollider2D solid;public SpriteRenderer graphic;
 public float openSeconds=6;
 public float Remaining{get;private set;}
 public bool Open{get;private set;}public bool Passed{get;private set;}
 public bool EchoPressing{get;private set;}
 bool pressedLast;
 public void ResetState(){Remaining=0;Open=Passed=EchoPressing=pressedLast=false;plate.ResetState();Present();}
 public void Tick(PlayerMotor2D player,EchoSurface echo,MemorySnapshot memory,PlaybackState playback,float dt){
  bool live=plate.Accepts(player.Position,player.Grounded);
  EchoPressing=memory!=null&&memory.Kind==MemoryKind.Trace&&playback==PlaybackState.Playing&&echo.Active&&plate.Accepts(echo.Pose.position,echo.Pose.grounded);
  plate.RestoreRewind((live?1:0)+(EchoPressing?1:0));
  Remaining=plate.Pressed&&!pressedLast?openSeconds:Mathf.Max(0,Remaining-dt);pressedLast=plate.Pressed;
  var b=new Bounds(solid.transform.position+(Vector3)solid.offset,solid.size);
  bool occupied=b.Intersects(new Bounds(player.Position+Vector2.up*player.tuning.height*.5f,new Vector3(player.tuning.width,player.tuning.height,1)));
  bool wasOpen=Open;Open=Remaining>0||(Open&&occupied);
  if((wasOpen||Open)&&player.Position.x>b.max.x+player.tuning.width*.5f&&player.Position.y>=b.min.y&&player.Position.y<b.max.y)Passed=true;Present();
 }
 void Present(){solid.enabled=!Open;if(graphic!=null)graphic.color=Open?new Color(.35f,1,.75f,.17f):new Color(.7f,.6f,.48f);}
 public struct RewindState {public float remaining;public bool open,passed,echo,pressed;public int sources;}
 public RewindState CaptureRewind()=>new RewindState{remaining=Remaining,open=Open,passed=Passed,echo=EchoPressing,pressed=pressedLast,sources=plate.Sources};
 public void RestoreRewind(RewindState s){Remaining=s.remaining;Open=s.open;Passed=s.passed;EchoPressing=s.echo;pressedLast=s.pressed;plate.RestoreRewind(s.sources);Present();}

}
}
