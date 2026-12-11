using UnityEngine;
namespace OneMoreTime {
// A directional crystal responds to a replay at its sensor, never to a saved outline.
public sealed class CaveMemoryGate:MonoBehaviour {
 public Rect sensor;public BoxCollider2D solid;public SpriteRenderer graphic,sensorGraphic;
 public bool requiresBackward,requiresHeld,bridge;public float lingerSeconds=6;
 public float Remaining{get;private set;}public bool Active{get;private set;}
 public void Tick(CaveRoom room,float dt){
  bool playing=room.replay.Memory!=null&&room.echo.Active&&!room.Recording&&room.replay.State!=RewindPlaytest.Mode.Rewinding;
  bool source=playing&&sensor.Contains(room.echo.Pose.position)&&(!requiresBackward||room.replay.PlaybackBackwards)&&(!requiresHeld||room.replay.PlaybackHeld);
  Remaining=source?lingerSeconds:Mathf.Max(0,Remaining-dt);
  bool occupied=new Bounds(solid.transform.position+(Vector3)solid.offset,solid.size).Intersects(new Bounds(room.player.Position+Vector2.up*room.player.tuning.height*.5f,new Vector3(room.player.tuning.width,room.player.tuning.height,1)));
  Active=source||Remaining>0||(!bridge&&Active&&occupied);Present();
 }
 public void ResetState(){Remaining=0;Active=false;Present();}
 public struct State {public float remaining;public bool active;}
 public State Capture()=>new State{remaining=Remaining,active=Active};
 public void Restore(State s){Remaining=s.remaining;Active=s.active;Present();}
 void Present(){if(solid!=null)solid.enabled=bridge?Active:!Active;if(graphic!=null)graphic.color=Active?new Color(.4f,1,.85f,bridge?1:.15f):new Color(.35f,.55f,.7f,bridge?.22f:1);if(sensorGraphic!=null)sensorGraphic.color=Active?GameUI.Gold:GameUI.Mint;}
}
}
