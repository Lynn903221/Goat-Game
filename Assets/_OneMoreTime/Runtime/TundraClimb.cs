using UnityEngine;
namespace OneMoreTime {
// Room 5-3 mechanics share the existing recording clock.
public sealed class TundraClimb:RewindParticipant {
 public override bool HasScopedChildren=>true;
 public TundraLandscape landscape;
 public PressurePlate waterfallPlate;
 public GameObject waterfall,waterfallIce;
 public BoxCollider2D spillwayLanding;
 public SpriteRenderer valveLamp;
 bool ValveHeld=>Replay.ShouldHold(spillwayLanding)||Replay.ShouldHold(waterfallPlate)||Replay.ShouldHold(waterfall.transform)||Replay.ShouldHold(waterfallIce.transform);
 public CaveMushroom[] mushrooms=new CaveMushroom[0];
 [System.Serializable] public struct WindZone {public Rect area;public bool past;public float gravity,drift;}
 public WindZone[] upperWinds=new WindZone[0];
 public CaveHazard[] spikes=new CaveHazard[0];
 public Rect[] deathAreas=new Rect[0];
 public Rect updraft=new Rect(22,0,5,7),leftWind=new Rect(54,10,26,11);
 public Rect downOne=new Rect(51,34,43,15),downHalf=new Rect(46,49,17,4);
 public float upwardGravity=1,downOneGravity=1,downHalfGravity=1,leftDrift=-2.59f;
 public bool WaterfallOff{get;private set;}
 Vector2 previous;
 RewindPlaytest Replay=>landscape.flow.replay;
 void Start(){previous=Replay.player.Position;Replay.MotorStepped+=AfterMotor;Replay.RetryRestored+=ResetPrevious;}
 void OnDestroy(){if(landscape==null)return;Replay.MotorStepped-=AfterMotor;Replay.RetryRestored-=ResetPrevious;}
 void ResetPrevious(){previous=Replay.player.Position;}
 public void PrepareMotor(){
  var player=Replay.player;var p=player.Position;bool past=landscape.flow.Past;
  player.GravityMultiplier=past&&updraft.Contains(p)?upwardGravity:!past&&downHalf.Contains(p)?downHalfGravity:!past&&downOne.Contains(p)?downOneGravity:1;
  // Cutting the flow vents the downdraft only in the final jump pocket.
  if(WaterfallOff && !past && p.x>=59 && p.x<64 && p.y>=45.7f && p.y<48.4f)
   player.GravityMultiplier=1;
  player.AirDriftX=!past&&leftWind.Contains(p)?leftDrift:0;
  foreach(var zone in upperWinds)if(zone.past==past&&zone.area.Contains(p)){player.GravityMultiplier=zone.gravity;player.AirDriftX=zone.drift;}
  player.GroundWindSpeed=player.AirDriftX!=0?Mathf.Sign(player.AirDriftX)*.1f:0;
 }
 void AfterMotor(InputFrame command,float dt){
  var player=Replay.player;
  if(!WaterfallOff && !ValveHeld){
   // Sample after movement too, so a landing followed by an immediate filter switch counts.
   waterfallPlate.Evaluate(player,Replay.echo,landscape.flow.room.shutter.echo);
   WaterfallOff|=waterfallPlate.Pressed;
   ApplyEra();
  }
  foreach(var mushroom in mushrooms)mushroom.Tick(player,previous,dt);
  foreach(var spike in spikes)if(spike.Hits(previous,player.Position,player.tuning))Replay.ExternalDeath=true;
  previous=player.Position;
  foreach(var rect in deathAreas)if(rect.Contains(player.Position))Replay.ExternalDeath=true;
 }
 public override void Tick(float dt){
  if(ValveHeld)return;
  waterfallPlate.Evaluate(Replay.player,Replay.echo,landscape.flow.room.shutter.echo);
  WaterfallOff|=waterfallPlate.Pressed;ApplyEra();
 }
 public void ApplyEra(){
  if(valveLamp!=null)valveLamp.color=WaterfallOff?new Color(.32f,1,.65f):new Color(1,.64f,.16f);
  waterfallPlate.graphic.enabled=landscape.flow.Past;
  bool past=landscape.flow.Past;
  waterfall.SetActive(past&&!WaterfallOff);waterfallIce.SetActive(!past&&!WaterfallOff);
 }
 sealed class State {public bool off;public CaveMushroom.RewindState[] mushrooms;}
 public override bool HasTransformHistory=>false;
 public override object Capture(){var states=new CaveMushroom.RewindState[mushrooms.Length];for(int i=0;i<states.Length;i++)states[i]=mushrooms[i].CaptureRewind();return new State{off=WaterfallOff,mushrooms=states};}
 public override void Restore(object state){var s=(State)state;if(Replay.CanRestore(waterfallPlate)||Replay.CanRestore(waterfall.transform)||Replay.CanRestore(waterfallIce.transform)||Replay.CanRestore(spillwayLanding)){WaterfallOff=s.off;}for(int i=0;i<mushrooms.Length;i++)if(Replay.CanRestore(mushrooms[i]))mushrooms[i].RestoreRewind(s.mushrooms[i]);ResetPrevious();ApplyEra();}
 public bool WouldEmbed(Rect body,bool past){if(past||WaterfallOff)return false;var box=waterfallIce.GetComponent<BoxCollider2D>();Vector2 center=box.transform.TransformPoint(box.offset),size=Vector2.Scale(box.size,box.transform.lossyScale);return body.Overlaps(new Rect(center-size/2,size));}
}
}
