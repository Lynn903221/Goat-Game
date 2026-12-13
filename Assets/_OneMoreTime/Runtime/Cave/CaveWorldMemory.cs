using UnityEngine;
namespace OneMoreTime {
// The shared recorder owns the clock. This adapter only snapshots cave mechanisms.
public sealed class CaveWorldMemory : RewindParticipant {
 public CaveRoom room;
 public override bool HasTransformHistory=>false;
 sealed class State {
  public CaveJourney.State journey;
  public ManorJourney.State manor;
  public CaveHazard.RewindState[] hazards;
  public CaveMushroom.RewindState[] mushrooms;
  public CaveCrumble.RewindState[] crumbles;
  public CaveTimedGate.RewindState gate;
  public CaveExploration.RewindState exploration;
  public CaveMemoryGate.State[] gates;
 }
 public override object Capture(){
  var s=new State{gates=new CaveMemoryGate.State[room.memoryGates.Length],hazards=new CaveHazard.RewindState[room.hazards.Length],mushrooms=new CaveMushroom.RewindState[room.mushrooms.Length],crumbles=new CaveCrumble.RewindState[room.crumbles.Length]};
  for(int i=0;i<s.hazards.Length;i++)s.hazards[i]=room.hazards[i].CaptureRewind();
  for(int i=0;i<s.mushrooms.Length;i++)s.mushrooms[i]=room.mushrooms[i].CaptureRewind();
  for(int i=0;i<s.crumbles.Length;i++)s.crumbles[i]=room.crumbles[i].CaptureRewind();
  for(int i=0;i<s.gates.Length;i++)s.gates[i]=room.memoryGates[i].Capture();
  if(room.timedGate!=null)s.gate=room.timedGate.CaptureRewind();
  if(room.exploration!=null)s.exploration=room.exploration.CaptureRewind();
  if(room.journey!=null)s.journey=room.journey.Capture();
  if(room.manor!=null)s.manor=room.manor.Capture();
  return s;
 }
 public override void Restore(object value){
  var s=(State)value;room.journey?.Restore(s.journey);room.manor?.Restore(s.manor);
  for(int i=0;i<s.gates.Length;i++)room.memoryGates[i].Restore(s.gates[i]);
  for(int i=0;i<s.hazards.Length;i++)room.hazards[i].RestoreRewind(s.hazards[i]);
  for(int i=0;i<s.mushrooms.Length;i++)room.mushrooms[i].RestoreRewind(s.mushrooms[i]);
  for(int i=0;i<s.crumbles.Length;i++)room.crumbles[i].RestoreRewind(s.crumbles[i]);
  if(room.timedGate!=null)room.timedGate.RestoreRewind(s.gate);
  if(room.exploration!=null)room.exploration.RestoreRewind(s.exploration);
 }
 public override void Tick(float dt){foreach(var h in room.hazards)h.Tick(room.player.Position,room.echo.Pose.position,room.echo.Active,dt);}
}
}
