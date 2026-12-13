using UnityEngine;
namespace OneMoreTime {
public sealed class PressurePlate : MonoBehaviour {
 [Tooltip("Restore this object's recorded state during a world rewind.")] public bool affectedByRewind=true;
 public bool eraRestricted,activeInPast;
 public bool AcceptsPlayer(PlayerMotor2D player)=>Accepts(player.Position,player.Grounded)&&(!eraRestricted||player.CurrentEraPast==activeInPast);
 public bool AcceptsEcho(EchoSurface echo,bool currentPast)=>echo!=null&&echo.Active&&Accepts(echo.Pose.position,echo.Pose.grounded)&&(!eraRestricted||(echo.EraBound?echo.RecordedEraPast:currentPast)==activeInPast);
 public float width=1.4f;public SpriteRenderer graphic;public bool Pressed{get;private set;}public int Sources{get;private set;}
 public bool Accepts(Vector2 feet,bool grounded){return grounded&&Mathf.Abs(feet.y-transform.position.y)<=.06f&&Mathf.Abs(feet.x-transform.position.x)<(width+.7f)/2;}
 public void Evaluate(PlayerMotor2D player,EchoSurface echo,EchoSurface other){Evaluate(player,echo);if(other!=echo&&AcceptsEcho(other,player.CurrentEraPast))Sources++;Pressed=Sources>0;if(graphic!=null)graphic.color=Pressed?new Color(.51f,.95f,.71f):new Color(.94f,.72f,.37f);}
 public void Evaluate(PlayerMotor2D player,EchoSurface echo){Sources=(AcceptsPlayer(player)?1:0)+(AcceptsEcho(echo,player.CurrentEraPast)?1:0);Pressed=Sources>0;if(graphic!=null)graphic.color=Pressed?new Color(.51f,.95f,.71f):new Color(.94f,.72f,.37f);}
 public void ResetState(){Sources=0;Pressed=false;}
 public void RestoreRewind(int sources){Sources=sources;Pressed=sources>0;if(graphic!=null)graphic.color=Pressed?new Color(.51f,.95f,.71f):new Color(.94f,.72f,.37f);}
}
}
