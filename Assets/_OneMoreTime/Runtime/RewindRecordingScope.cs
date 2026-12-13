using System.Collections.Generic;
using UnityEngine;
namespace OneMoreTime {
public sealed partial class RewindPlaytest {
 readonly HashSet<Component> recordedObjects=new HashSet<Component>();
 readonly List<Component> scopeCandidates=new List<Component>();
 readonly Dictionary<Component,Renderer[]> scopeRenderers=new Dictionary<Component,Renderer[]>();
 bool scopedRecording;
 public bool RestoringRetry{get;private set;}
 public bool IsRecorded(Component target){
  if(target==null)return false;
  if(!scopedRecording)return true;
  if(target is RewindParticipant participant&&participant.HasScopedChildren&&!(target is CrateSpawner))return true;
  if(target is CaveWorldMemory cave && !cave.HasScopedChildren)return true;
  // The cave's remote gate owns the timer and captured state of its visible plate.
  if(target is CaveTimedGate gate && gate.plate!=null && recordedObjects.Contains(gate.plate))return true;
  return recordedObjects.Contains(target);
 }
 public bool CanRestore(Component target)=>RestoringRetry||IsRecorded(target);
 public bool ShouldHold(Component target)=>scopedRecording&&(AwaitingReplay||State==Mode.Rewinding)&&IsRecorded(target);
 void BeginScope(){
  recordedObjects.Clear();scopeCandidates.Clear();scopeRenderers.Clear();scopedRecording=true;
  foreach(var root in gameObject.scene.GetRootGameObjects())foreach(var component in root.GetComponentsInChildren<MonoBehaviour>(true)){
   if(component is RoomPlatform||component is RewindCrate||component is FloatingObject2D||component is PressurePlate||component is LinkedDoor||component is RewindParticipant||component is CaveFog||component is CaveChandelier||component is CaveMushroom||component is CaveHazard||component is CaveCrumble||component is CaveTimedGate||component is CaveMemoryGate)Add(component);
  }
  foreach(var participant in scopeCandidates.ToArray()){
   if(participant is TundraClimb climb){Add(climb.waterfall.transform);Add(climb.waterfallIce.transform);Add(climb.spillwayLanding);}
   if(participant is EraDam dam){foreach(var g in dam.pastFlows)Add(g.transform);foreach(var g in dam.presentIce)Add(g.transform);}
  }
  ObserveScope();
  void Add(Component c){if(c==null||scopeRenderers.ContainsKey(c))return;scopeCandidates.Add(c);scopeRenderers[c]=c.GetComponentsInChildren<Renderer>(true);}
 }
 void ObserveScope(){
  if(!scopedRecording||view==null)return;
  float h=view.orthographicSize,w=h*view.aspect;var p=view.transform.position;var frame=new Rect(p.x-w,p.y-h,w*2,h*2);
  foreach(var target in scopeCandidates){
   if(target==null||recordedObjects.Contains(target)||!target.gameObject.activeInHierarchy)continue;
   if(target is CrateSpawner source){if(source.spawnPoint!=null&&frame.Contains(source.spawnPoint.position))recordedObjects.Add(target);continue;}
   if(target is RewindParticipant participant&&participant.HasScopedChildren)continue;
   if(target is CaveFog fog){if(frame.Overlaps(fog.area))recordedObjects.Add(target);continue;}
   var renderers=scopeRenderers[target];bool visible=false;
   foreach(var r in renderers){if(r==null||!r.enabled||!r.gameObject.activeInHierarchy)continue;var b=r.bounds;if(frame.Overlaps(new Rect(b.min,b.size))){visible=true;break;}}
   if(visible||renderers.Length==0&&frame.Contains(target.transform.position))recordedObjects.Add(target);
  }
 }
 void AdvanceUnrecorded(){
  EvaluatePlate();EvaluateDoor();
  foreach(var platform in platforms)if(!platform.affectedByRewind||!IsRecorded(platform))platform.Tick(StepSeconds);
  foreach(var crate in crates)if(!crate.affectedByRewind||!IsRecorded(crate))crate.Tick(player,0,StepSeconds);
  foreach(var participant in participants)if(participant.HasScopedChildren||!participant.affectedByRewind||!IsRecorded(participant))participant.Tick(StepSeconds);
 }
}
}
