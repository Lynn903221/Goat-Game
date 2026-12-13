using UnityEngine;
namespace OneMoreTime {
// Presentation only. Puzzle state and contact checks stay on CaveRoom's fixed tick.
public sealed class CaveEffects:MonoBehaviour {
 public enum Sound { Drop, Record, Reverse, Shutter, Gate, Spark, Failure, Spring, Beacon }
 public AudioClip score;
 public AudioClip[] sounds;
 public CaveJourney journey;
 public SpriteRenderer gallery,spires,ring,cursor;
 public SpriteRenderer[] trail,particles;
 CaveRoom Room=>journey.room;
 AudioSource music,fx;
 LineRenderer path;
 float clock,burst,entry=1.7f,death;
 Vector2 source,checkpoint;
 int stars,deaths,steps,bounces;
 bool second,back,recording,held,pressed,gate,returned,snap,flash,unlocked;
 Color burstColor;
 static Color Fade(Color color,float alpha){color.a=alpha;return color;}
 public Color Ink=>Room.replay.PlaybackHeld?Color.white:Room.replay.PlaybackBackwards?new Color(.83f,.58f,1):new Color(1,.65f,.29f);
 void Start(){
  music=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=GameAudio.MusicVolume;
  fx=gameObject.AddComponent<AudioSource>();
  checkpoint=Room.RespawnPoint;unlocked=Room.replay.ReplayUpgradeUnlocked;
 }
 void Cue(Sound sound,float volume=.65f){
  var clip=sounds[(int)sound];
  if(fx&&clip.loadState==AudioDataLoadState.Loaded)fx.PlayOneShot(clip,GameAudio.EffectsVolume*volume);
 }
 void Burst(Vector2 pos,Color color,Sound sound){burst=.72f;source=pos;burstColor=color;Cue(sound);}
 void LateUpdate(){
  music.volume=GameAudio.MusicVolume * (Room.Paused ? .35f : 1f);
  if(Room.Paused)return;
  float dt=Time.deltaTime;
  clock+=dt;burst-=dt;death-=dt;entry-=dt;
  if(!music.clip&&clock>.3f&&score.loadState==AudioDataLoadState.Loaded){music.clip=score;music.Play();}
  if(second!=journey.second){second=journey.second;entry=1.7f;}
  var r=Room.replay;var p=Room.player.Position;
  if(recording!=Room.Recording){recording=Room.Recording;Cue(recording?Sound.Record:Sound.Reverse);}
  if(back!=r.PlaybackBackwards){back=r.PlaybackBackwards;Cue(Sound.Reverse);}
  if(held!=r.PlaybackHeld){held=r.PlaybackHeld;if(held)Cue(Sound.Shutter);}
  if(unlocked!=r.ReplayUpgradeUnlocked){unlocked=true;Burst(p,GameUI.Gold,Sound.Beacon);}
  if(snap!=Room.shutter.Snapping){snap=Room.shutter.Snapping;if(snap)Cue(Sound.Shutter);}
  int count=0;foreach(var m in Room.mushrooms)count+=m.Bounces;
  if(count>bounces)Cue(Sound.Spring,.34f);bounces=count;
  if(stars!=journey.Collected){stars=journey.Collected;Burst(p+Vector2.up,GameUI.Gold,Sound.Spark);}
  if(checkpoint!=Room.RespawnPoint){checkpoint=Room.RespawnPoint;Burst(checkpoint+Vector2.up,GameUI.Mint,Sound.Beacon);}
  if(deaths!=Room.Deaths){deaths=Room.Deaths;death=.45f;Cue(Sound.Failure);}
  bool open=Room.memoryGates.Length>0&&Room.memoryGates[0].Active;
  if(pressed!=journey.Pressed||gate!=open||returned!=journey.Returned){
   pressed=journey.Pressed;gate=open;returned=journey.Returned;Cue(Sound.Gate);
  }
  if(steps!=journey.VisibleSteps){
   steps=journey.VisibleSteps;
   if(steps>0)Burst(journey.steps[steps-1].transform.position,Color.cyan,Sound.Spark);
  }
  bool lit=Room.exploration&&Room.exploration.FlashRemaining>0;
  if(lit&&!flash)Burst(Room.exploration.fog[0].area.center,Color.white,Sound.Shutter);
  flash=lit;
 }
 public void Present(){
  Vector2 cam=Room.view.transform.position;
  gallery.transform.position=new Vector2(cam.x*.78f+10,cam.y*.8f+3);
  spires.transform.position=new Vector2(cam.x*.67f+17,cam.y*.83f+3);
  for(int i=0;i<particles.Length;i++){
   var s=particles[i];
   if(i<16){
    s.enabled=burst>0;if(!s.enabled)continue;
    float a=i*2.4f,t=1-burst/.72f;
    s.transform.position=source+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*(t*(2+i%3))+Vector2.up*t*(1-t);
    s.color=Fade(burstColor,1-t);
   }else{
    bool drip=i%5==0&&(Room.areaRoom!=3||!journey.second);
    float x=i*13.53f+Mathf.Sin(clock+i)*.27f;
    float y=i*7.3f+clock*(drip?-6:.27f);
    s.transform.position=cam+new Vector2(Mathf.Repeat(x-cam.x,32)-16,Mathf.Repeat(y-cam.y,14)-7);
    s.color=Fade(drip?Color.cyan:GameUI.Gold,.33f+.23f*Mathf.Sin(i+clock*2));
    s.transform.localScale=new Vector3(.06f,drip?.22f:.07f,1)/s.sprite.bounds.size.x;
   }
  }
  var r=Room.replay;
  if(!path)path=r.path.GetComponent<LineRenderer>();
  path.startColor=path.endColor=Fade(Ink,.66f);path.startWidth=path.endWidth=.048f;path.sortingOrder=15;
  bool live=Room.echo.Active&&r.Memory!=null;
  var q=Room.echo.Pose.position;
  if(live)Room.echo.visual.renderer2D.color=Fade(Ink,.8f);
  cursor.enabled=live&&!Room.player.OnEcho;cursor.transform.position=q+Vector2.up*(1.85f+.08f*Mathf.Sin(clock*5));cursor.color=Ink;
  ring.enabled=live&&(journey.AtLift||r.PlaybackHeld);
  ring.color=r.PlaybackHeld?Color.white:journey.InBand(q)?GameUI.Mint:Fade(Ink,.65f);
  ring.transform.position=r.PlaybackHeld?q+Vector2.up*.9f:new Vector2(q.x,journey.LiftHeight+2.57f);
  for(int i=0;i<trail.Length;i++){
   var s=trail[i];s.enabled=r.Memory!=null;if(!s.enabled)continue;
   float t=(i+Mathf.Repeat(clock*(r.PlaybackHeld?0:r.PlaybackBackwards?-1:1),1))/trail.Length*r.Memory.Duration;
   var a=r.Memory.Sample(t).position;
   var v=(r.Memory.Sample(t+.06f).position-r.Memory.Sample(t-.06f).position)*(r.PlaybackBackwards?-1:1);
   s.enabled=v.sqrMagnitude>.001f;s.color=Ink;s.transform.position=a+Vector2.up*.4f;
   s.transform.rotation=Quaternion.Euler(0,0,90+Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg);
  }
 }
 public void Overlay(){
  if(death>0)GameUI.Panel(new Rect(0,58,960,442),new Color(.76f,.16f,.21f,death*.75f));
  if(entry<=0)return;
  GameUI.Panel(new Rect(0,58,960,442),new Color(.02f,.04f,.09f,Mathf.Clamp01((entry-1.36f)*2)));
  float alpha=Mathf.Clamp01(entry*3);
  GameUI.Panel(new Rect(344,94,272,44),new Color(.025f,.05f,.11f,.86f*alpha));
  GameUI.Text(new Rect(344,94,272,44),journey.Title,22,Fade(GameUI.Gold,alpha),TextAnchor.MiddleCenter);
 }
}
}
