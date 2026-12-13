using UnityEngine;
using UnityEngine.SceneManagement;
namespace OneMoreTime {
[DefaultExecutionOrder(2000)]
public sealed class SummitCloudTransition:MonoBehaviour {
 public ChapterOneRoom flow;public Rect cloudArea;public string nextScene="Area05_SummitEnding";
 public bool Departing{get;private set;}
 public Transform updraft;
 float gustTime;
 void AnimateUpdraft(){
  if(!updraft||!updraft.gameObject.activeInHierarchy||flow.replay.Paused)return;
  gustTime+=Time.deltaTime;
  for(int i=0;i<updraft.childCount;i++){
   var strand=updraft.GetChild(i);
   bool petal=i%3!=0;
   float phase=Mathf.Repeat(i*.618034f+gustTime*(petal?.74f:1.65f)*(1+.06f*(i%5)),1);
   float sway=Mathf.Sin(i+phase*5);
   strand.position=new Vector2(97.5f+Mathf.Repeat(i*.381966f,1)*13.6f+sway*(petal?.48f:.12f),110.5f+phase*7);
   strand.rotation=Quaternion.Euler(0,0,petal?i*37+phase*360:sway*6);
   var sr=strand.GetComponent<SpriteRenderer>();var tint=sr.color;
   tint.a=Mathf.Clamp01(Mathf.Min(phase,1-phase)*6)*(petal?.95f:.55f);sr.color=tint;
  }
 }
 float elapsed;Vector3 cameraPosition;float cameraSize;
 void Update(){
  AnimateUpdraft();
  if(Departing)return;
  if(flow.CurrentPhase!=ChapterOneRoom.Phase.Playing||flow.replay.Paused||!flow.Past||flow.replay.State==RewindPlaytest.Mode.Rewinding)return;
  if(!cloudArea.Contains(flow.room.player.Position))return;
  Departing=true;cameraPosition=flow.room.view.transform.position;cameraSize=flow.room.view.orthographicSize;
  flow.AutoTick=false;flow.enabled=false;flow.replay.echo.Clear();flow.room.shutter.echo.Clear();flow.replay.path.Show(null);flow.landscape.ClearInput();
 }
 void FixedUpdate(){if(!Departing)return;float dt=Time.fixedDeltaTime;elapsed+=dt;
  var player=flow.room.player;var state=player.CaptureRewind();state.position+=Vector2.up*(13*dt);state.velocity=Vector2.up*13;state.grounded=state.onEcho=false;state.ground=null;state.visualState=2;state.visualFrame=(int)(elapsed*8);player.RestoreRewind(state);
  flow.room.visual.Pose(player.Position,player.Facing,2,(int)(elapsed*8),Color.white);
  if(elapsed>=1.8f&&player.Position.y>cameraPosition.y+cameraSize+2)SceneManager.LoadScene(nextScene);
 }
 void LateUpdate(){if(Departing){flow.room.view.transform.position=cameraPosition;flow.room.view.orthographicSize=cameraSize;}}
 void OnGUI(){if(!Departing)return;GUI.matrix=Matrix4x4.identity;GameUI.Panel(new Rect(0,0,Screen.width,Screen.height),new Color(1,.97f,.95f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.5f,1.7f,elapsed))));}
}
}
