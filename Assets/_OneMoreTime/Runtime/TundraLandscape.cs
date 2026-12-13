using UnityEngine;
namespace OneMoreTime {
// Area 5's scenery, discovery and wind run on the existing room clock.
public sealed class TundraLandscape : RewindParticipant {
 public override bool HasScopedChildren=>true;
 public ChapterOneRoom flow;
 public bool startsWithFilter;
 public EraDam dam;
 public TundraClimb climb;
 public BoxCollider2D pastCameraWall;
 public WaterHazard[] pastOnlyWater=new WaterHazard[0];
 public float windEndX=10000,pastWindStartX=10000,pastWindDrift;
 public CaveExploration photoflash;
 public Transform pickup,glimmer,lensItem;
 public Transform[] windStreaks=new Transform[0],pastWindStreaks=new Transform[0];
 public GameObject[] presentArt=new GameObject[0],pastArt=new GameObject[0];
 public float windStartX=67,windDrift=4.23f;
 public Color presentSky=new Color(.76f,.87f,.95f),pastSky=new Color(.96f,.64f,.43f);
 public bool FilterUnlocked{get;private set;}
 public bool CanCollect=>!FilterUnlocked&&pickup!=null&&Vector2.Distance(flow.room.player.Position,(Vector2)pickup.position)<1.8f;
 public override bool HasTransformHistory=>false;
 float clock,revealTime;bool interactQueued,flashQueued;
 public void Initialize(){FilterUnlocked=startsWithFilter;photoflash.Init();ApplyEra();}
 public void QueueInput(){
  if(UnityEngine.InputSystem.Keyboard.current!=null)interactQueued|=UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame;
  flashQueued|=KeyBindings.WasPressed(GameAction.Flashlight);
 }
 public void ClearInput(){interactQueued=flashQueued=false;}
 public bool ConsumeInteraction(){
  bool collected=interactQueued&&CanCollect;interactQueued=false;
  if(collected){FilterUnlocked=true;revealTime=4;lensItem.gameObject.SetActive(true);glimmer.gameObject.SetActive(false);flow.ApplyEra();}
  if(flashQueued){photoflash.Flash();flashQueued=false;}
  return collected;
 }
 public void PrepareMotor(){float x=flow.room.player.Position.x;bool windy=x>=(flow.Past?pastWindStartX:windStartX)&&x<windEndX;float drift=flow.Past?pastWindDrift:windDrift;flow.room.player.AirDriftX=windy?drift:0;flow.room.player.GroundWindSpeed=windy?Mathf.Sign(drift)*.1f:0;flow.room.player.GravityMultiplier=1;climb?.PrepareMotor();}
 public void ApplyEra(){
  foreach(var g in presentArt)if(g!=null)g.SetActive(!flow.Past);
  foreach(var g in pastArt)if(g!=null)g.SetActive(flow.Past);
  foreach(var water in pastOnlyWater)water.causesDrowning=flow.Past;
  dam?.ApplyEra();climb?.ApplyEra();flow.room.view.backgroundColor=flow.Past?pastSky:presentSky;PrepareMotor();
 }
 public override void Tick(float dt){
  clock+=dt;photoflash.Tick(dt);
  float start=flow.Past?pastWindStartX:windStartX,end=Mathf.Min(windEndX,flow.room.roomBounds.xMax),direction=Mathf.Sign(flow.Past?pastWindDrift:windDrift);
  foreach(var streak in flow.Past?pastWindStreaks:windStreaks){var p=streak.position;p.x+=direction*dt*9;p.y-=dt*.6f;if(p.x>end)p.x=start;else if(p.x<start)p.x=end;if(p.y<0)p.y=20;streak.position=p;}
  if(!FilterUnlocked&&glimmer!=null)glimmer.localScale=Vector3.one*(.75f+.25f*Mathf.Sin(clock*4));
  else if(revealTime>0){revealTime=Mathf.Max(0,revealTime-dt);lensItem.position=pickup.position+Vector3.up*(1.2f+Mathf.Sin(clock*3)*.1f);if(revealTime==0)lensItem.gameObject.SetActive(false);}
  flow.room.view.backgroundColor=Color.Lerp(flow.room.view.backgroundColor,flow.Past?pastSky:presentSky,Mathf.Clamp01(dt*8));
 }
 public bool WouldEmbed(Rect body,bool past)=>(dam!=null&&dam.WouldEmbed(body,past))||(climb!=null&&climb.WouldEmbed(body,past));
 public void ConstrainCamera(Camera camera){
  if(!flow.Past||pastCameraWall==null)return;
  float half=camera.orthographicSize*camera.aspect;var p=camera.transform.position;var b=pastCameraWall.bounds;
  p.x=flow.room.player.Position.x<b.center.x?Mathf.Min(p.x,b.min.x-half):Mathf.Max(p.x,b.max.x+half);
  camera.transform.position=p;
 }
 public override object Capture()=>photoflash.CaptureRewind();
 public override void Restore(object state){photoflash.RestoreRewind((CaveExploration.RewindState)state);ApplyEra();}
 void OnGUI(){
  if(flow.CurrentPhase!=ChapterOneRoom.Phase.Playing||flow.replay.Paused)return;
  GameUI.Begin(flow.room.font);
  if(CanCollect)GameUI.Text(new Rect(140,460,680,32),GameLanguage.English?"[E] Investigate the glimmer":"[E] 調查雪堆中的微光",20,GameUI.Cream,TextAnchor.MiddleCenter);
  else if(revealTime>0)GameUI.Text(new Rect(100,460,760,36),GameLanguage.English?"Past Lens acquired — ["+KeyBindings.Label(GameAction.Filter)+"] to switch eras":"獲得懷舊鏡片 — ["+KeyBindings.Label(GameAction.Filter)+"] 切換現在與過去",20,GameUI.Gold,TextAnchor.MiddleCenter);
 }
}
}
