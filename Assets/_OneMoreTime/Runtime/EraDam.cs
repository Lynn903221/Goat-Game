using UnityEngine;
namespace OneMoreTime {
// Shared causal state: the past's selected water outlets become the present's ice.
// Evaluation continues when the viewer is in the other era.
public sealed class EraDam:RewindParticipant {
 public override bool HasScopedChildren=>true;
 public TundraLandscape landscape;public PressurePlate plate;
 public GameObject[] pastFlows=new GameObject[0],presentIce=new GameObject[0];
 public BoxCollider2D[] iceSolids=new BoxCollider2D[0];
 public TextMesh counter;public TextMesh[] panelCounters=new TextMesh[0];
 public bool SelectedB{get;private set;}=true;
 float phase;
 struct State {public bool selectedB;public float phase;}
 public override bool HasTransformHistory=>false;
 public override void Tick(float dt){
  var room=landscape.flow;
  if(StateInScope(true))return;
  plate.Evaluate(room.room.player,room.replay.echo,room.room.shutter.echo);
  SelectedB=!plate.Pressed;
  phase+=dt;ApplyEra();
 }
 bool StateInScope(bool hold){
  var replay=landscape.flow.replay;
  bool Included(Component c)=>hold?replay.ShouldHold(c):replay.CanRestore(c);
  if(Included(plate))return true;
  foreach(var flow in pastFlows)if(Included(flow.transform))return true;
  foreach(var ice in presentIce)if(Included(ice.transform))return true;
  return false;
 }
 bool Open(int i)=>(i%2==1)==SelectedB;
 public void ApplyEra(){
  bool past=landscape.flow.Past;
  for(int i=0;i<pastFlows.Length;i++){
   bool open=Open(i);pastFlows[i].SetActive(past&&open);presentIce[i].SetActive(!past&&open);
   if(i<panelCounters.Length)panelCounters[i].text=(i%2==0?"A ":"B ")+(open?"1":"0");
   // Stream bands animate independently of the visible era.
   foreach(Transform body in pastFlows[i].transform)foreach(Transform band in body){var p=band.position;p.y=5.8f-Mathf.Repeat(phase*2+band.GetSiblingIndex()*2.4f,10.8f);band.position=p;}
  }
  if(counter!=null)counter.text=SelectedB?"A 0 / B 1":"A 1 / B 0";
 }
 public bool WouldEmbed(Rect body,bool past){
  if(past)return false;
  for(int i=0;i<iceSolids.Length;i++)if(Open(i)){
   var c=iceSolids[i];Vector2 center=c.transform.TransformPoint(c.offset);Vector2 size=Vector2.Scale(c.size,c.transform.lossyScale);
   if(body.Overlaps(new Rect(center-size/2,size)))return true;
  }
  return false;
 }
 public override object Capture()=>new State{selectedB=SelectedB,phase=phase};
 public override void Restore(object state){var s=(State)state;if(!StateInScope(false))return;SelectedB=s.selectedB;phase=s.phase;ApplyEra();}
}
}
