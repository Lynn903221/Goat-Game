using UnityEngine;

namespace OneMoreTime {
// The recording owns transient switches. Pickups and completed crossings survive retry.
public sealed class CaveJourney : MonoBehaviour {
 public CaveRoom room;
 public CaveEffects effects;
 public GameObject upgrade,gem,wall,carriedGem;
 public GameObject[] mistSteps;
 public GameObject[] steps;
 public SpriteRenderer plate;
 public SpriteRenderer[] stars,fireflies;
 public SpriteRenderer pond,lantern;
 public Sprite[] ripples;
 public float boundary;
 public bool second;
 public bool Charged {get;private set;}
 public bool Returned {get;private set;}
 public bool Raised {get;private set;}
 public bool Crossed {get;private set;}
 public bool Lifted {get;private set;}
 public bool Flashed {get;private set;}
 public int Collected {get;private set;}
 public struct State {public bool pressed,carrying,echoPressed;public float build;}
 State state;
 float pan,clock;
 bool seen;
 int Area=>room.areaRoom;
 Vector2 P=>room.player.Position;
 public bool SplitSolved {get;private set;}
 public bool OnStep {get;private set;}
 public bool Pressed=>state.pressed;
 public int VisibleSteps=>state.pressed?Mathf.Min(steps.Length,1+(int)(state.build/.11f)):0;
 public bool AtLift=>Area==1?!Lifted&&P.x>62&&P.x<76:Area==2?P.x>24&&P.x<33&&P.y>=14&&P.y<20:second&&P.x>68&&P.x<78&&P.y<20;
 public float LiftHeight=>Area==1?19:15;
 public bool InBand(Vector2 q){
  float dy=q.y-LiftHeight;
  return AtLift&&dy>=1.35f&&dy<=2.04f&&Mathf.Abs(q.x-P.x)<5.3f;
 }
 public float ReverseRate=>room.echo.Active&&InBand(room.echo.Pose.position)?.16f:1;
 public bool Preview=>pan>0;
 public bool CanExit=>Area==1?Returned&&Lifted&&room.replay.ReplayUpgradeUnlocked:Area==2?Raised:Flashed&&Crossed&&SplitSolved;
 public bool AllowCheckpoint(Vector2 point){
  if(Area==1&&point.x>75)return Lifted;
  if(Area==2&&point.x>70)return Raised;
  if(Area==3&&point.x>35&&!Crossed)return false;
  if(Area==3&&point.x>60&&!SplitSolved)return false;
  if(Area==3&&point.x>95)return room.exploration.Unlocked;
  return true;
 }
 public string Title=>Area==1?(second?"7.2 逆流之晶":"7.1 微光洞口"):Area==2?(second?"8.2 消失的階梯":"8.1 幽暗石窟"):(second?"9.2 地下宅邸":"9.1 螢火迷宮");
 string LiftHint {
  get {
   var r=room.replay;
   if(room.Recording)return "錄下跳出平台、落到下層的弧線，落地後按 [Q] 保存。";
   if(r.State==RewindPlaytest.Mode.Rewinding)return "回到起點後，輕點 [Shift] 切成倒放。";
   if(room.echo.Active&&r.PlaybackHeld){
    float h=room.echo.Pose.position.y-LiftHeight;
    if(h>2.1f)return "分身太高了，放開 [Shift] 讓它再降一點。";
    if(h<1.2f)return "高度不夠，放開 [Shift] 再試。短按可換方向。";
    return "保持按住 [Shift]，跳上分身，再跳往高台。";
   }
   if(room.echo.Active&&r.PlaybackBackwards&&InBand(room.echo.Pose.position))return "現在按住 [Shift]，把分身停在光圈上！";
   if(r.Memory!=null&&Mathf.Abs(r.Memory.Frame(0).position.y-LiftHeight)<1){
    if(!r.PlaybackBackwards)return "點按 [Shift] 切到倒放。";
    return r.State==RewindPlaytest.Mode.Playing?"分身升到光圈時按住 [Shift]。":"按 [Q] 倒放，分身升到光圈時按住 [Shift]。";
   }
   return Area==1?"站在右邊緣長按 [Q]，向右跳入深坑。":"在左邊緣長按 [Q]，向左跳到下層。";
  }
 }
 public string Hint {
  get {
   if(AtLift&&room.replay.ReplayUpgradeUnlocked){
    if(!room.Recording&&P.y<LiftHeight-1)return "按 [R] 回石像，再從崖邊錄下跳躍。";
    return LiftHint;
   }
   if(Area==1){
    if(!second)return "藍菇會沿箭頭彈射。跟著微光往上走，星星可沿途收集。";
    if(!room.replay.ReplayUpgradeUnlocked)return "越過刺牆，靠近金色錄影帶按 [X]，解鎖倒放與暫停。";
    if(!Lifted&&P.y<16&&!room.Recording)return "按 [R] 回石像，在崖邊開始錄影再跳下。";
    if(!Lifted&&P.x>75)return "先按 [R] 回石像，倒放並暫停，踩上錄影分身完成教學。";
    if(!Lifted)return "在崖邊錄下向右跳入坑底的過程。保存後點 [Shift] 再按 [Q]，在星星附近按住 [Shift]，踩分身登高。";
    if(Returned)return "水晶已送回，穿過右側石門。";
    if(room.Recording&&Charged)return "按 [Q] 保存，回到井口後讓分身倒放。";
    if(state.carrying)return "黃晶正在返回石門。";
    if(P.y<20&&!room.Recording)return "按 [R] 回井口，先錄影再下井。";
    if(Charged)return room.replay.PlaybackBackwards?"按 [Q] 倒放，讓分身把黃晶帶回井口。":"點 [Shift] 切到倒放，再按 [Q] 讓分身帶回黃晶。";
    return "在井口任一側錄影，落到右側黃晶旁按 [Q] 保存。井底尖刺旁有安全落點。";
   }
   if(Area==2){
    if(!second&&P.x<33&&P.y>=14&&P.y<20)return "在左緣往左跳，錄到下層。倒放時按住 [Shift]，把分身停在星光下借力上去。";
    if(!second)return "紫色踏板會碎裂，青苔會打滑。留意閃紅的鐘乳石，循著微光折返向上。";
    if(room.Recording&&Pressed)return "已踩到金板，按 [Q] 保存。回到中央再播放。";
    if(P.x>73&&P.y<25&&!room.Recording)return "若來時沒錄影，按 [R] 回中央石像再錄一次。";
    return Raised?"沿中央水晶階梯往右上方跳。":"從中央石像開始錄影，踩到右方金板後保存。回到中央播放，讓分身踩住金板。";
   }
   if(!Crossed&&P.x>=20)return room.echo.Active&&state.echoPressed?"站穩後輕點 [Shift]，讓分身倒退離開踏板。":"需要分身從金板倒退離開。按 [Q] 重播，或 [R] 回左岸重錄。";
   if(!Crossed&&Pressed&&room.Recording)return "站在金板上按 [Q] 保存。回到左岸後按 [Q] 播放。";
   if(!Crossed&&state.echoPressed)return "沿藍色晶階走到對岸，再點 [Shift]。";
   if(!Crossed)return "從踏板左邊錄到金板上，保存並播放。站穩對岸後輕點 [Shift]，讓分身退回去撤牆。";
   if(!second&&room.Recording&&room.memoryGates[0].sensor.Contains(P))return "已抵達左路踏板，按 [Q] 保存。回岔路改走右邊。";
   if(!second&&P.x>59.5f&&!SplitSolved)return "按 [R] 回岔路，踩定格分身登高，再趁石門開啟時通過。";
   if(!second&&P.x>=49&&!room.memoryGates[0].Active&&OnStep)return "按 [Q] 重播左路錄影，等石門開啟後通過。";
   if(!second&&P.x>=49&&!room.memoryGates[0].Active)return "在右側高台起跳，半空按 [E]。播放左路錄影，等石門打開。";
   if(!second&&room.memoryGates[0].Active)return OnStep?"往右穿過石門！":"起跳途中按 [E]，落地再踩定格分身上去。";
   if(!second&&P.x<33&&P.y<2)return "通過石牆，前往螢火蟲照亮的岔路石像。";
   if(!second)return "從岔路石像錄到左上金板，保存後播放。本體走右路，在高處按 [E] 定格，踩上分身越過石門。";
   if(P.x<78&&P.y<20)return "光井上方太高了。在最右側平台往左跳下，倒放並暫停分身，踩上去。";
   if(!room.exploration.Unlocked)return "沿光井往上，跳上舊櫃，在金色相機箱旁按 [X]。";
   return "靠近迷霧按 [I]，沿浮現的台階離開。霧散六秒，可再次閃光。";
  }
 }
 public void RecordingStarted(){if(!Returned)Charged=false;}
 public void TakeUpgrade(){
  if(upgrade==null||!upgrade.activeSelf||Vector2.Distance(P,upgrade.transform.position)>2)return;
  upgrade.SetActive(false);MainGameProgress.GrantReplayUpgrade();room.replay.UnlockReplayUpgrade();
  room.Say("進階錄影 · 點按 [Shift] 切換方向，按住暫停");
 }
 public State Capture()=>state;
 public void Restore(State value){state=value;Present();}
 public void ResetSwitch(){pan=0;Restore(default);}
 public void PreviewStep(float dt){pan=Mathf.Max(0,pan-dt);}
 public Vector2 Focus(Vector2 origin){
  float t=Mathf.SmoothStep(0,1,Mathf.Min(pan,1.6f-pan)/.55f);
  return Vector2.Lerp(origin,Area==2?new Vector2(68,28):new Vector2(17,2),t);
 }
 void Present(){
  if(Area==1){wall.SetActive(!Returned);gem.SetActive(!Returned);carriedGem.SetActive(false);return;}
  bool up=state.pressed&&!Crossed;
  int count=VisibleSteps;
  for(int i=0;i<steps.Length;i++)steps[i].SetActive(up&&i<count);
  plate.color=up?GameUI.Mint:GameUI.Gold;
  if(wall!=null)wall.SetActive(up);
 }
 public void Tick(float dt){
  var p=P;var r=room.replay;var q=room.echo.Pose.position;
  bool live=room.echo.Active&&!room.Recording;
  if(!room.Recording&&p.x>=boundary&&(Area!=3||SplitSolved))second=true;
  if(Area==3&&Crossed&&!SplitSolved&&!room.Recording){
   if(p.x>51&&p.x<56&&p.y>7&&room.player.OnEcho&&room.player.CaptureRewind().onStationaryEcho)OnStep=true;
   if(p.x>59.5f&&p.y>=10.8f&&OnStep&&room.memoryGates[0].Active)SplitSolved=true;
  }
  foreach(var star in stars)if(star.enabled&&Vector2.Distance(p+Vector2.up*.5f,star.transform.position)<1){
   star.enabled=false;Collected++;room.Say("星光 "+Collected+" / "+stars.Length);
  }
  if(Area==1){
   if(live&&r.PlaybackBackwards&&r.PlaybackHeld&&q.x>69&&q.x<75&&q.y>20&&room.player.OnEcho&&!room.player.CaptureRewind().onStationaryEcho)Lifted=true;
   if(room.Recording&&Vector2.Distance(p,gem.transform.position)<1.6f&&!Charged){Charged=true;room.Say("已錄下黃晶 · 保存後倒放");}
   if(!live||!r.PlaybackBackwards)state.carrying=false;
   else if(!Returned&&Charged&&Vector2.Distance(q,gem.transform.position)<1.7f)state.carrying=true;
   // The recording may start on either lip of the well, including beside the seal.
   if(state.carrying&&!Returned&&q.y>=23.9f&&q.x>78&&q.x<=wall.transform.position.x){
    Returned=true;state.carrying=false;room.Say("黃晶已送回 · 石門開啟");Present();
   }
   return;
  }
  if(Area==3&&room.exploration.Unlocked&&room.exploration.fog[0].Cleared&&!Flashed){
   Flashed=true;
   foreach(var g in mistSteps)g.SetActive(true);
  }
  if(Crossed)return;
  bool OnPlate(Vector2 a)=>Mathf.Abs(a.x-plate.transform.position.x)<1.1f&&Mathf.Abs(a.y-plate.transform.position.y)<.45f;
  bool pressed=OnPlate(p)||live&&OnPlate(q);
  if(Area==2){
   if(live&&OnPlate(q)&&p.y>=25.9f&&p.x>62)Raised=true;
  }else{
   if(state.echoPressed&&!pressed&&live&&r.PlaybackBackwards&&p.x>=19.5f&&p.x<25&&p.y<2&&room.player.Grounded){
    Crossed=true;room.Say("石牆已降下");
   }
   state.echoPressed=live&&OnPlate(q);
   pressed|=state.pressed&&!Crossed;
  }
  if(pressed&&state.pressed&&state.build<.45f){
   int old=VisibleSteps;state.build+=dt;if(old!=VisibleSteps)Present();
  }
  if(pressed!=state.pressed){
   state.build=0;
   state.pressed=pressed;Present();
   if(pressed&&!seen){seen=true;pan=1.6f;}
  }
 }
 Vector3 gemScale;
 void Start(){if(gem!=null)gemScale=gem.transform.localScale;}
 void LateUpdate(){
  clock+=room.Paused?0:Time.deltaTime;
  lantern.transform.position=P+Vector2.up*.55f;
  for(int i=0;i<fireflies.Length;i++){
   var f=fireflies[i];var c=f.color;c.a=.57f+.38f*Mathf.Sin(clock*2+i*7);f.color=c;
  }
  if(gem!=null&&gem.activeSelf){
   carriedGem.SetActive(state.carrying&&room.echo.Active);
   carriedGem.transform.position=room.echo.Pose.position+Vector2.up*1.5f;
   var glow=gem.GetComponent<SpriteRenderer>();
   glow.color=state.carrying?new Color(1,1,1,.2f):Color.white;
   glow.transform.localScale=gemScale*(1+.07f*Mathf.Sin(4*clock));
  }
  if(pond!=null)pond.sprite=ripples[(int)(clock*3)%ripples.Length];
 }
}
}
