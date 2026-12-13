using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace OneMoreTime {
// Designer chapter rooms: one fixed clock drives player, mushrooms, hazards and memory.
public sealed class CaveRoom : MonoBehaviour {
 public PlayerMotor2D player;public PlayerVisual visual;public EchoSurface echo;public Camera view;public Font font;
 public CaveMushroom[] mushrooms;public CaveHazard[] hazards;public CaveCrumble[] crumbles;public RoomCheckpoint[] checkpoints;
 public int areaNumber,areaRoom;public string roomTitle,lesson;
 public CaveMemoryGate[] memoryGates=new CaveMemoryGate[0];
 public int roomNumber=1;public Rect bounds;public Rect goal;public Vector2 spawn;
 public CaveJourney journey;
 public ManorJourney manor;
 public CaveExploration exploration;
 public CaveTimedGate timedGate;public CaveResonance resonance;
 public bool AutoTick=true;
 public CaveCapturePresentation Capture {get;private set;}
 public bool ChapterMode{get;private set;}
 public float TransitionProgress=>Mathf.Clamp01(transitionTime/.8f);
 float transitionTime;bool transitionDispatched;
 public bool Paused=>replay!=null&&replay.Paused;public bool Complete{get;private set;}public bool DeathReview=>false;
 public RewindPlaytest replay {get;private set;}
 public ShutterAbility shutter {get;private set;}
 MemorySnapshot frozenMemory;
 public bool Recording=>replay!=null&&replay.State==RewindPlaytest.Mode.Recording;public int Deaths{get;private set;}
 public MemorySnapshot Memory=>replay!=null&&replay.Memory!=null?replay.Memory:shutter!=null&&shutter.HasSnapshot?frozenMemory:null;
 public PlaybackState Playback=>replay!=null&&replay.State==RewindPlaytest.Mode.Playing?PlaybackState.Playing:PlaybackState.Ready;
 public float PlaybackTime=>replay!=null?replay.PlaybackSeconds:0;public Recorder Recorder{get;}=new Recorder();
 public Vector2 RespawnPoint{get;private set;}
 Vector2 previousPlayerPosition,previousEchoPosition;bool previousEchoActive;
 KeyboardPlayerInput input=new KeyboardPlayerInput();bool recordHeld,directionQueued,shiftTracking;float shiftTime;float noticeTime;string notice="";
 public string PuzzleHint {
  get {
   if(manor!=null)return "";
   if(journey!=null)return journey.Hint;
   if(areaNumber>0)return exploration!=null?exploration.Hint+" "+lesson:lesson;
   if(exploration!=null)return exploration.Hint;
   if(roomNumber==1&&player.Position.y>=14&&player.Position.y<28.5f&&player.Position.x>=31&&player.Position.x<54){
    if(Memory!=null&&Memory.Kind==MemoryKind.Trace)return "按 [E] 直接替換為定格，再啟動星光支架。";
    if(Memory!=null)return "跳上定格分身的背，再跳一次到高台；到石像後可清除。";
    return "星光處跳起按 [E] 定格；回來踩分身，再跳上高台。";
   }
   if(roomNumber==3&&player.Position.x>=88&&player.Position.y>=50)return "低矮尖刺通道：走上蘑菇讓它彈射，這裡不用按跳躍。";
   if(roomNumber==3&&hazards!=null&&System.Array.Exists(hazards,h=>h.falling&&!h.Spent&&h.Warning>=0))return "鐘乳石閃紅後會落下；先留在旁邊平台等候。";
   if(roomNumber==3&&player.Position.y>=17&&player.Position.y<36&&player.Grounded)return "先在平台中央停一下，引落前方鐘乳石，再出發。";
   if(player.Position.x<12&&player.Position.y<5)return "踩上螢光蘑菇會自動彈射，空中可輕推方向微調。";
   if(resonance==null)return "";
   if(roomNumber==4&&player.Position.x>=74&&player.Position.x<102){
    if(!resonance.Latched)return "先在星光下按 [E]，讓水晶支架固定。";
    if(Memory!=null&&Memory.Kind==MemoryKind.Freeze)return "爬上右上方平台，長按 [Q] 錄影會替換定格；支架保留。";
    if(Recording)return "先在高平台等一下，再原地跳高，按 [Q] 保存。";
    if(Memory==null)return "爬回支架右上方平台，按 [Q] 錄影；先等一下再原地跳。";
    return Playback==PlaybackState.Ready?"先爬回高平台再按 [Q]；分身回來時跳上它。":Playback==PlaybackState.Playing?"踩上分身，等它跳高，再向右起跳登上石像高台。":"[R] 保留錄影重試；長按 [Q] 可重新錄影。";
   }
   if(roomNumber==5&&(player.Position.x>=85||resonance.Latched)){
    if(!resonance.Latched)return "先走右線，在星光處跳起按 [E]，啟動最後的支架。";
    if(Memory!=null&&Memory.Kind==MemoryKind.Freeze)return "支架已固定，回分岔石像長按 [Q] 錄左線。";
    if(Recording)return "往左錄到金色踏板，等約兩秒，再按 [Q] 保存。";
    if(Memory==null)return "從分岔石像按 [Q] 錄影，往左踩金色踏板並等候。";
    return Playback==PlaybackState.Ready?"在分岔石像按 [Q] 播放，本體走右線。":Playback==PlaybackState.Playing?"分身走左線踩踏板；本體走右線，踩支架穿過石門。":"石門會繼續倒數。[R] 可保留錄影重試。";
   }
   return "";
  }
 }
 public string Action=>Recording?"[Q] 保存並回溯到錄影起點":replay!=null&&replay.State==RewindPlaytest.Mode.Rewinding?"回溯中":Memory==null?"[E] 定格  /  長按錄影鍵開始":Memory.Kind==MemoryKind.Freeze?"[E] 替換定格  /  錄影可同時保留":"[Q] 播放／重播  /  長按 [Q] 重新錄影";
 void Awake(){
  Capture=new CaveCapturePresentation(gameObject);ChapterMode=areaNumber>0?MainGameProgress.IsMainJourney:CaveChapter.ConsumeEntry(roomNumber);
  if(areaNumber>=3&&(areaNumber!=3||areaRoom>1)){MainGameProgress.GrantReplayUpgrade();if(ChapterMode)GameStructure.PrepareArea(areaNumber);}
  player.Init();resonance?.Init();RespawnPoint=spawn;exploration?.Init();ResetWorld();player.ResetAt(spawn);
  // Configure while inactive so the shared components' Awake sees all references.
  var owner=new GameObject("Cave shared camera abilities");owner.SetActive(false);owner.transform.SetParent(transform,false);
  var frozen=Instantiate(echo,owner.transform);frozen.name="Frozen photograph";
  shutter=owner.AddComponent<ShutterAbility>();shutter.standalonePlayer=player;shutter.unlockedOnEntry=true;shutter.echo=frozen;
  var world=owner.AddComponent<CaveWorldMemory>();world.room=this;
  var line=new GameObject("Recorded path");line.transform.SetParent(owner.transform,false);line.AddComponent<LineRenderer>().sharedMaterial=echo.visual.renderer2D.sharedMaterial;
  replay=owner.AddComponent<RewindPlaytest>();replay.player=player;replay.visual=visual;replay.echo=echo;replay.view=view;replay.font=font;
  replay.path=line.AddComponent<EchoPath>();replay.platforms=new RoomPlatform[0];replay.crates=new RewindCrate[0];replay.participants=new RewindParticipant[]{world};
  replay.spawn=spawn;replay.bounds=bounds;replay.deathY=bounds.yMin-2;replay.AutoTick=false;replay.externalCamera=replay.externalHud=true;replay.pauseTitle=areaNumber>0?GameStructure.Parts[areaNumber-1]+" "+areaNumber+"-"+areaRoom:"螢晶洞窟";
  owner.SetActive(true);replay.SetReplayUpgradeAvailable(areaNumber>=3&&(journey==null||areaRoom>1));
  replay.MotorStepped+=AfterMotorStep;replay.Died+=RecordDeath;replay.PauseResetRequested+=Respawn;
  input.Clear();previousPlayerPosition=player.Position;FrameCamera();
 }
 void OnDestroy(){Capture?.Dispose();}
 void Update(){
  if(!AutoTick)return;
  if(replay.Controls.IsOpen){replay.Controls.Tick();return;}
  if(KeyBindings.WasPressed(GameAction.Pause)&&!Complete){SetPaused(!Paused);}
  if(Paused||Complete||journey!=null&&journey.Preview)return;
  input.Poll(shutter.Snapping);
  recordHeld=KeyBindings.IsHeld(GameAction.RecordReplay);
  if(replay.ReplayUpgradeUnlocked&&KeyBindings.WasPressed(GameAction.ReplayDirection)){shiftTracking=true;shiftTime=0;}
  if(shiftTracking&&KeyBindings.WasReleased(GameAction.ReplayDirection)){directionQueued|=shiftTime<.25f;shiftTracking=false;}
  if(journey!=null&&KeyBindings.WasPressed(GameAction.Interact)&&!Recording&&replay.State!=RewindPlaytest.Mode.Rewinding)journey.TakeUpgrade();
  if(exploration!=null&&replay.State!=RewindPlaytest.Mode.Rewinding&&!shutter.Snapping){
   if(KeyBindings.WasPressed(GameAction.Interact)){exploration.Interact();manor?.Interact();}
   if(KeyBindings.WasPressed(GameAction.Flashlight))exploration.Flash();
  }
 }
 void FixedUpdate(){if(AutoTick)Step(input.Consume(),Time.fixedDeltaTime,recordHeld,directionQueued,KeyBindings.IsHeld(GameAction.ReplayDirection));directionQueued=false;}
 void OnApplicationFocus(bool focus){if(!focus&&AutoTick&&!Complete)SetPaused(true);}
 public void SetPaused(bool paused){replay.SetPaused(paused);recordHeld=directionQueued=shiftTracking=false;input.Clear();}
 public void Say(string text){notice=text;noticeTime=3;}
 public void Step(InputFrame f,float dt,bool rewindHeld=false,bool toggleDirection=false,bool holdPlayback=false){
  if(Paused)return;
  if(journey!=null&&journey.Preview){journey.PreviewStep(dt);return;}
  if(shiftTracking)shiftTime+=dt;
  Capture.Tick(dt,Recording);
  if(Complete){if(areaNumber>0){if(ChapterMode&&GameStructure.Slot(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)<GameStructure.RoomScenes.Length-1){transitionTime+=dt;if(transitionTime>=.8f&&!transitionDispatched){transitionDispatched=true;GameStructure.Advance(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);}}return;}if(ChapterMode&&roomNumber<CaveChapter.RoomCount){transitionTime+=dt;if(transitionTime>=.8f&&!transitionDispatched){transitionDispatched=true;CaveChapter.Advance(roomNumber);}}return;}
  if(ChapterMode)CaveChapter.Tick(dt);
  noticeTime=Mathf.Max(0,noticeTime-dt);
  previousPlayerPosition=player.Position;previousEchoPosition=echo.Pose.position;previousEchoActive=echo.Active;
  if(shutter.Tick(dt)){input.ClearActions();Pose();return;}
  if(f.freeze&&replay.TryUseShutter(shutter)){
   frozenMemory=new MemorySnapshot(shutter.echo.Pose,roomNumber);
   resonance?.TryLatch(frozenMemory);Recorder.Clear();input.ClearActions();Pose();return;
  }
  if(f.retry){Respawn();return;}
  bool wasRecording=Recording;
  replay.Step(f,rewindHeld,toggleDirection,holdPlayback,shutter.echo,journey!=null?journey.ReverseRate:1);
  if(Recording&&!wasRecording){Recorder.Clear();journey?.RecordingStarted();}
  if(Recording)Recorder.Add(new RecordedFrame(replay.RecordSeconds,player));
  if(goal.Contains(player.Position)&&(manor==null||manor.CanExit)&&(journey==null||journey.CanExit)&&!Recording&&replay.State!=RewindPlaytest.Mode.Rewinding&&(exploration==null||exploration.Unlocked)&&(timedGate==null||timedGate.Open||timedGate.Passed)){Complete=true;input.Clear();recordHeld=false;}
  Pose();
 }
 void AfterMotorStep(InputFrame f,float dt){
  Vector2 before=previousPlayerPosition;
  bool scripted=journey!=null||manor!=null;
  {
   journey?.Tick(dt);
   foreach(var m in mushrooms)if((scripted||!replay.ShouldHold(m))&&m.Tick(player,before,dt))break;
   foreach(var c in crumbles)if(scripted||!replay.ShouldHold(c))c.Tick(player,dt);
   exploration?.Tick(dt);
   manor?.Tick(dt);
   if(timedGate!=null&&(scripted||!replay.ShouldHold(timedGate)))timedGate.Tick(player,echo,replay.Memory,Playback,dt);
   foreach(var gate in memoryGates)if(scripted||!replay.ShouldHold(gate))gate.Tick(this,dt);
  }
  bool dead=player.Position.y<bounds.yMin-2||manor!=null&&manor.Hit;
  foreach(var h in hazards)if(h.gameObject.activeSelf&&h.Hits(before,player.Position,player.tuning))dead=true;
  replay.ExternalDeath=dead;
  if(dead)return;
  foreach(var mark in checkpoints)if((manor==null||!Recording)&&(journey==null||!Recording&&journey.AllowCheckpoint(mark.transform.position))&&!mark.Saved&&RoomCheckpoint.InReach(player.Position,mark.transform.position,1.1f)){
   mark.Save();RespawnPoint=mark.transform.position;Say("重生石像已啟動");
   var live=player.CaptureRewind();player.ResetAt(RespawnPoint);replay.SetRetryAnchor();player.RestoreRewind(live);
  }
 }
 void RecordDeath(){Deaths++;MainGameProgress.RecordDeath();if(ChapterMode)CaveChapter.AddDeath();}
 void ResetWorld(){manor?.ResetState();journey?.ResetSwitch();foreach(var gate in memoryGates)gate.ResetState();timedGate?.ResetState();exploration?.ResetState();foreach(var h in hazards)h.ResetState();foreach(var c in crumbles)c.ResetState();foreach(var m in mushrooms)m.ResetState();}
 public void Respawn(){
  if(Recording){replay.Retry();input.Clear();recordHeld=false;return;}
  Capture?.Clear();shutter?.CancelSnap();
  if(replay!=null)replay.Retry();
  ResetWorld();player.ResetAt(RespawnPoint);replay?.SetRetryAnchor();
  Recorder.Clear();input.Clear();recordHeld=false;Physics2D.SyncTransforms();previousPlayerPosition=player.Position;previousEchoPosition=echo.Pose.position;previousEchoActive=echo.Active;Pose();FrameCamera();
 }
 void Pose(){visual.Pose(player.Position,player.Facing,player.VisualState,player.VisualFrame,replay!=null&&replay.State==RewindPlaytest.Mode.Rewinding?RewindPlaytest.ReplayColor:Color.white);}
 void LateUpdate(){PresentFrame(AutoTick&&!Paused&&!Complete&&!DeathReview?(Time.time-Time.fixedTime)/Time.fixedDeltaTime:1);}
 // Presentation follows the fixed clock without moving collision bodies or recorded poses.
 public void PresentFrame(float alpha){
  if(journey!=null&&journey.Preview)alpha=1;
  var shown=Vector2.Lerp(previousPlayerPosition,player.Position,Mathf.Clamp01(alpha));visual.transform.position=shown;
  if(echo.gameObject.activeSelf)echo.visual.transform.position=previousEchoActive&&echo.Active?Vector2.Lerp(previousEchoPosition,echo.Pose.position,Mathf.Clamp01(alpha)):echo.Pose.position;
  FrameCamera(shown);
  if(journey!=null&&journey.effects!=null)journey.effects.Present();
 }
 public void FrameCamera()=>FrameCamera(player.Position);
 void FrameCamera(Vector2 shown){
  var viewport=GameUI.GameplayViewport(Screen.width,Screen.height);viewport.height-=58*Mathf.Min(Screen.width/960f,Screen.height/540f)/Screen.height;view.rect=viewport;
  Vector2 center;
  if(journey!=null||manor!=null){
   // Anchor the camera to the rendered goat, including between simulation ticks.
   view.orthographicSize=6.7f;
   center=shown+Vector2.up*1.5f;
   if(journey!=null&&journey.Preview)center=journey.Focus(center);
  }else{
   float focus=roomNumber==4?Mathf.SmoothStep(0,1,Mathf.InverseLerp(78,84,shown.x))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(98,104,shown.x))):0;
   float ceilingFocus=roomNumber==3?Mathf.SmoothStep(0,1,Mathf.InverseLerp(14,17,shown.y))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(35,39,shown.y))):0;
   view.orthographicSize=6+1.2f*focus;
   center=shown+new Vector2(2,2.2f+.8f*focus+1.4f*ceilingFocus);
  }
  float size=view.orthographicSize,hw=size*view.aspect;
  float x=Mathf.Clamp(center.x,bounds.xMin+hw,bounds.xMax-hw);
  float y=Mathf.Clamp(center.y,bounds.yMin+size,bounds.yMax-size);
  view.transform.position=new Vector3(x,y,-10);
 }
 void OnGUI(){
  GameUI.Begin(font);
  if(journey!=null){CaveHUD.Draw(this,noticeTime>0?notice:null);return;}
  if(manor!=null)manor.DrawInscriptions();
  GameUI.Panel(new Rect(0,0,960,58),new Color(.025f,.045f,.08f,1f));
  GameUI.Text(new Rect(22,6,750,25),manor!=null?"宅邸  "+manor.Label:areaNumber>0?GameStructure.Parts[areaNumber-1]+" "+areaNumber+"-"+areaRoom+" · "+roomTitle:(ChapterMode?"第二大關 · ":"單關試玩 · ")+"螢晶洞窟 "+roomNumber+" / "+CaveChapter.RoomCount,20,GameUI.Mint);
  if(manor!=null)GameUI.Text(new Rect(595,5,340,24),manor.Status+"     失敗 "+Deaths+" 次",16,GameUI.Gold,TextAnchor.MiddleRight);
  string keys="[A] [D] 移動 · [Space] 跳 · [E] 定格 · 長按 [Q] 錄影 · [X] 取物";
  if(exploration!=null&&exploration.Unlocked)keys+=" · [I] 閃光";
  if(replay.ReplayUpgradeUnlocked)keys+=" · [Shift] 倒放／按住暫停";
  if(manor!=null)keys=KeyBindings.Label(GameAction.MoveLeft)+" / "+KeyBindings.Label(GameAction.MoveRight)+" 移動 · [Space] 跳 · [E] 定格 · 長按 [Q] 錄影 · [X] 互動 · [I] 閃光 · [Shift] 倒放／按住暫停";
  GameUI.ControlText(new Rect(22,31,920,22),keys+" · [R] 重試",14);
  GameUI.Panel(new Rect(0,500,960,40),new Color(.025f,.045f,.08f,1f));
  GameUI.ControlText(new Rect(20,502,920,32),noticeTime>0?notice:manor!=null&&!Recording?manor.Hint:Action+(Recording?"  "+Recorder.Duration.ToString("0.0")+" / 10 秒":"")+"     失敗 "+Deaths+" 次",17,GameUI.Cream,TextAnchor.MiddleCenter);
  if(PuzzleHint!=""){GameUI.Panel(new Rect(20,65,510,76),GameUI.Ink);GameUI.ControlText(new Rect(30,69,490,68),PuzzleHint,14,GameUI.Gold,TextAnchor.MiddleCenter);}
  if(timedGate!=null&&(resonance.Latched||(player.Position.x>=80&&player.Position.y>=32))){GameUI.Panel(new Rect(660,65,280,58),GameUI.Ink);GameUI.Text(new Rect(675,72,250,42),timedGate.Open?"終點石門 · "+timedGate.Remaining.ToString("0.0")+" 秒":"左側錄影踏板 → 終點石門",17,timedGate.Open?GameUI.Mint:GameUI.Gold,TextAnchor.MiddleCenter);}

  Capture.DrawShutter();shutter.DrawOverlay();
  replay.DrawHUD();
  if(Paused)return;
  if(Complete&&areaNumber>0){GameUI.Shade();GameUI.Text(new Rect(140,180,680,70),areaNumber==4&&areaRoom==3?"第四區完成 · 前往雪地":"完成 "+areaNumber+"-"+areaRoom,28,GameUI.Gold,TextAnchor.MiddleCenter);if(!ChapterMode){if(GameUI.Button(new Rect(270,280,420,40),"返回五區選關",true)){GameStructure.OpenSelection();}}return;}
  if(Complete&&ChapterMode&&roomNumber<CaveChapter.RoomCount){GameUI.Shade();GameUI.Text(new Rect(200,220,560,70),"第 "+roomNumber+" 房完成 · 前往第 "+(roomNumber+1)+" 房",28,GameUI.Gold,TextAnchor.MiddleCenter);return;}
  if(Paused||Complete||DeathReview){GameUI.Shade();GameUI.Frame(new Rect(235,155,490,240));
   GameUI.Text(new Rect(255,175,450,45),Complete?(ChapterMode?"第二大關完成！":"Room "+roomNumber+" 完成"):DeathReview?"保存死前錄影？":"暫停",28,GameUI.Gold,TextAnchor.MiddleCenter);
   if(DeathReview){GameUI.Text(new Rect(260,235,440,50),"[Q] 保存死前軌跡 · [R] 捨棄並重試",20,GameUI.Cream,TextAnchor.MiddleCenter);}
   else if(!Complete&&GameUI.Button(new Rect(270,240,420,40),"繼續",true,"Esc"))SetPaused(false);
   else if(Complete&&ChapterMode){GameUI.Text(new Rect(260,225,440,45),"探索 "+Mathf.FloorToInt(CaveChapter.Elapsed/60)+" 分 "+Mathf.FloorToInt(CaveChapter.Elapsed%60)+" 秒 · 死亡 "+CaveChapter.Deaths+" 次",20,GameUI.Cream,TextAnchor.MiddleCenter);if(GameUI.Button(new Rect(270,273,420,38),"重新挑戰第二大關",true))CaveChapter.Start();}
   else if(Complete&&GameUI.Button(new Rect(270,240,420,40),"再玩本關",true))CaveChapter.Standalone(roomNumber);
   if(GameUI.Button(new Rect(270,335,420,40),"回到選關"))SceneManager.LoadScene("Cave_Select");
  }
 }
}
}
