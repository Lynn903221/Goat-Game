using UnityEngine;
using UnityEngine.InputSystem;
namespace OneMoreTime {
// Dedicated cumulative ability lab; the existing replay clock owns all simulation.
public sealed class AbilityLab:MonoBehaviour {
 public CaveExploration photoflash;
 public int tier=1;public RewindPlaytest replay;public ShutterAbility shutter;public ChapterEraGroup[] eras;
 readonly KeyboardPlayerInput input=new KeyboardPlayerInput();readonly PastLensEffect lens=new PastLensEffect();
 bool recordingDeath;
 bool flashQueued;bool recording,filterQueued,directionQueued,shiftTracking,past;float shiftTime;
 void Start(){replay.RetryRestored+=RespawnInPresent;replay.Died+=OnDeath;replay.WorldRewindFinished+=AfterDeathRewind;replay.AutoTick=false;replay.externalHud=true;replay.SetReplayUpgradeAvailable(tier>=3);ApplyEra();if(photoflash!=null)photoflash.Init();}
 void OnDestroy(){replay.RetryRestored-=RespawnInPresent;replay.Died-=OnDeath;replay.WorldRewindFinished-=AfterDeathRewind;lens.Dispose();}
 void OnDeath(){recordingDeath=replay.State==RewindPlaytest.Mode.Recording;}
 void AfterDeathRewind(){if(recordingDeath)RespawnInPresent();}
 void RespawnInPresent(){recordingDeath=false;past=false;filterQueued=false;lens.Reset();ApplyEra();}
 void Update(){
  if(replay.Controls.IsOpen){replay.Controls.Tick();return;}
  if(KeyBindings.WasPressed(GameAction.Pause)){replay.SetPaused(!replay.Paused);input.Clear();recording=filterQueued=directionQueued=shiftTracking=false;}
  if(replay.Paused)return;
  input.Poll(shutter.Snapping);recording=tier>=2&&KeyBindings.IsHeld(GameAction.RecordReplay);
  flashQueued|=tier>=4&&KeyBindings.WasPressed(GameAction.Flashlight);
  filterQueued|=tier>=5&&KeyBindings.WasPressed(GameAction.Filter);
  if(tier>=3&&KeyBindings.WasPressed(GameAction.ReplayDirection)){shiftTracking=true;shiftTime=0;}
  if(shiftTracking){shiftTime+=Time.unscaledDeltaTime;if(KeyBindings.WasReleased(GameAction.ReplayDirection)){directionQueued|=shiftTime<.25f;shiftTracking=false;}}
 }
 void FixedUpdate(){
  if(replay.Paused){flashQueued=false;return;}
  if(shutter.Tick(RewindPlaytest.StepSeconds)){input.ClearActions();return;}
  if(photoflash!=null&&replay.State!=RewindPlaytest.Mode.Rewinding){photoflash.Tick(RewindPlaytest.StepSeconds);if(flashQueued)photoflash.Flash();}
  flashQueued=false;
  var frame=input.Consume();
  if(frame.freeze&&replay.TryUseShutter(shutter))return;
  if(filterQueued&&replay.State!=RewindPlaytest.Mode.Recording&&replay.State!=RewindPlaytest.Mode.Rewinding){
   past=!past;ApplyEra();EraDepenetration.Resolve(replay.player,replay.bounds);lens.Switch(past);
  }
  filterQueued=false;lens.Tick(RewindPlaytest.StepSeconds);
  replay.Step(frame,recording,directionQueued,tier>=3&&KeyBindings.IsHeld(GameAction.ReplayDirection),shutter.echo);directionQueued=false;
  // Both copies can operate the practice plate.
  if(replay.plate!=null)replay.plate.Evaluate(replay.player,replay.echo,shutter.echo);
 }
 void ApplyEra(){replay.SetEra(past);foreach(var group in eras)group.Apply(past);Physics2D.SyncTransforms();}
 void OnGUI(){
  if(tier>=5)lens.Draw();
  // The lab owns presentation because its MainRoom component is disabled.
  // Use the same full-screen snap as the main rooms, beneath the pause UI.
  shutter?.DrawOverlay();
  replay.DrawHUD();
  if(!replay.Paused){GameUI.Begin(replay.font);GameUI.Text(new Rect(20,12,920,32),GameStructure.Abilities[tier-1]+" - ability practice",22,GameUI.Gold);}
 }
}
}
