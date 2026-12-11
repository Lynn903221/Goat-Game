using UnityEngine;
namespace OneMoreTime {
// Photographic feedback only; the room remains the sole owner of input and simulation time.
public sealed class CaveCapturePresentation {
 public const float SnapDuration=.32f;
 readonly AudioSource sound;readonly AudioClip click;
 Texture2D grain;float snapTime=SnapDuration,filmTime,filmEntry;
 public bool Snapping=>snapTime<SnapDuration;
 public float SnapProgress=>Mathf.Clamp01(snapTime/SnapDuration);
 public float FilmEntry=>filmEntry;
 public float FilmTime=>filmTime;
 public CaveCapturePresentation(GameObject owner){
  sound=owner.AddComponent<AudioSource>();sound.playOnAwake=false;
  const int rate=22050;var samples=new float[(int)(rate*.16f)];uint seed=1297;
  for(int i=0;i<samples.Length;i++){seed=1664525*seed+1013904223;float noise=((seed>>8)&65535)/32767.5f-1;float t=i/(float)rate;float env=Mathf.Exp(-t*100)+(t>.065f?Mathf.Exp(-(t-.065f)*125)*.65f:0);samples[i]=noise*env*.6f;}
  click=AudioClip.Create("Cave camera shutter",samples.Length,1,rate,false);click.SetData(samples,0);
 }
 public void Snap(){snapTime=0;sound.PlayOneShot(click,GameAudio.EffectsVolume);}
 public void Tick(float dt,bool recording){snapTime=Mathf.Min(SnapDuration,snapTime+dt);if(recording){filmTime+=dt;filmEntry=Mathf.Min(1,filmEntry+dt/.16f);}else{filmTime=0;filmEntry=0;}}
 public void Clear(){snapTime=SnapDuration;filmTime=filmEntry=0;}
 public void Dispose(){if(grain!=null)Object.Destroy(grain);if(click!=null)Object.Destroy(click);}
 void Grain(){
  if(grain!=null)return;grain=new Texture2D(64,64,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Point};uint seed=1709;
  for(int y=0;y<64;y++)for(int x=0;x<64;x++){seed=1664525*seed+1013904223;float v=(seed>>24)/255f;grain.SetPixel(x,y,new Color(v,v,v,.065f));}grain.Apply();
 }
 public void DrawFilm(bool recording){
  if(!recording)return;Grain();GameUI.Panel(new Rect(0,58,960,442),new Color(.58f,.36f,.13f,.07f*filmEntry));
  var old=GUI.color;GUI.color=new Color(1,1,1,.12f*filmEntry);GUI.DrawTextureWithTexCoords(new Rect(0,58,960,442),grain,new Rect(Mathf.Floor(filmTime*12)*.173f,filmTime*.07f,15,8),true);GUI.color=old;
  Strip(58);Strip(458);
 }
 void Strip(float y){
  float front=Mathf.SmoothStep(0,1,filmEntry)*1080;
  if(filmEntry>=1)GameUI.Panel(new Rect(0,y,960,42),new Color(.035f,.032f,.026f,.98f));
  else for(int x=0;x<960;x+=8){float a=Mathf.Clamp01((front-x)/120);GameUI.Panel(new Rect(x,y,8,42),new Color(.035f,.032f,.026f,.98f*a));}
  float offset=filmTime*180%40;
  for(float x=-40+offset;x<960;x+=40){float a=Mathf.Clamp01((front-x)/120);GameUI.Panel(new Rect(x,y+12,20,18),new Color(.72f,.68f,.54f,.82f*a));GameUI.Panel(new Rect(x+3,y+15,14,12),new Color(.9f,.86f,.71f,.7f*a));}
 }
 public void DrawStatus(float seconds){
  GameUI.Panel(new Rect(735,7,205,26),new Color(.08f,.045f,.035f,.96f));
  GameUI.Panel(new Rect(746,17,6,6),new Color(1,.32f,.24f,.65f+.35f*Mathf.Cos(filmTime*7)));
  GameUI.Text(new Rect(762,9,172,23),"REC  "+seconds.ToString("0.0")+" / 10 秒",16,GameUI.Cream,TextAnchor.MiddleLeft);
 }
 public void DrawShutter(){
  if(!Snapping)return;var matrix=GUI.matrix;GUI.matrix=Matrix4x4.identity;
  float h=Screen.height*.5f*Mathf.Sin(SnapProgress*Mathf.PI);
  GameUI.Panel(new Rect(0,0,Screen.width,h),new Color(.02f,.025f,.04f,.9f));
  GameUI.Panel(new Rect(0,Screen.height-h,Screen.width,h),new Color(.02f,.025f,.04f,.9f));GUI.matrix=matrix;
 }
}
}
