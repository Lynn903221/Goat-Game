using UnityEngine;
using UnityEngine.SceneManagement;
namespace OneMoreTime {
// This separate ending scene is permanently past; it has no gameplay ability controllers.
public sealed class SakuraSummitEnding:MonoBehaviour {
 public PlayerMotor2D player;public PlayerVisual visual;public Camera view;public Font font;public GameAudio audioCue;
 public Vector2 landing=new Vector2(5,0);public float treeTriggerX=16,cliffX=27;
 public enum Stage {Arriving,Explore,Walking,Photograph,Flash,Ended}
 public Stage Current{get;private set;}
 readonly KeyboardPlayerInput input=new KeyboardPlayerInput();float clock,promptTime;Vector3 panStart;float panTime;
 void Start(){Time.timeScale=1;player.Init();player.ResetAt(landing+Vector2.up*14);player.CurrentEraPast=true;player.GravityMultiplier=1;player.AirDriftX=player.GroundWindSpeed=0;Current=Stage.Arriving;view.transform.position=new Vector3(16,8.5f,-10);}
 void Update(){
  if(Current==Stage.Explore)input.Poll();
  if(Current==Stage.Photograph){promptTime+=Time.deltaTime;if(promptTime>1.5f&&KeyBindings.WasPressed(GameAction.Shutter)){Current=Stage.Flash;clock=0;audioCue?.Cue(3);}}
  if(Current==Stage.Flash){clock+=Time.deltaTime;if(clock>=1.2f){Current=Stage.Ended;clock=0;}}
  else if(Current==Stage.Ended)clock+=Time.deltaTime;
 }
 void FixedUpdate(){
  float dt=Time.fixedDeltaTime;
  if(Current==Stage.Arriving){clock+=dt;player.Step(default,dt);if(player.Grounded){Current=Stage.Explore;input.Clear();}}
  else if(Current==Stage.Explore){var command=input.Consume();command.freeze=command.trace=command.retry=false;player.Step(command,dt);if(player.Position.x>=treeTriggerX&&player.Grounded){Current=Stage.Walking;panStart=view.transform.position;panTime=0;input.Clear();}}
  else if(Current==Stage.Walking){
   panTime+=dt;player.Step(new InputFrame{move=player.Position.x<cliffX?.4f:0},dt);
   if(player.Position.x>=cliffX){var s=player.CaptureRewind();s.position.x=cliffX;s.velocity=Vector2.zero;player.RestoreRewind(s);player.Face(1);if(panTime>=6){Current=Stage.Photograph;promptTime=0;}}
  }
  if(player.Position.y<-5){player.ResetAt(landing+Vector2.up*5);Current=Stage.Arriving;clock=0;}
  visual.Pose(player.Position,player.Facing,player.VisualState,player.VisualFrame,Color.white);
 }
 void LateUpdate(){
  view.rect=GameUI.GameplayViewport(Screen.width,Screen.height);view.orthographicSize=(Current==Stage.Arriving||Current==Stage.Explore?16:Current==Stage.Walking?Mathf.Lerp(16,10,Mathf.SmoothStep(0,1,Mathf.Clamp01(panTime/6))):10)/Mathf.Max(.1f,view.aspect);
  if(Current==Stage.Arriving||Current==Stage.Explore)view.transform.position=new Vector3(Mathf.Clamp(player.Position.x+4,16,22),8.5f,-10);
  else if(Current==Stage.Walking)view.transform.position=Vector3.Lerp(panStart,new Vector3(32,6,-10),Mathf.SmoothStep(0,1,Mathf.Clamp01(panTime/6)));
  else view.transform.position=new Vector3(32,6,-10);
 }
 void OnGUI(){
  GameUI.Begin(font);
  if(Current==Stage.Arriving)GameUI.Panel(new Rect(0,0,960,540),new Color(1,.97f,.95f,1-Mathf.Clamp01(clock/1.5f)));
  if(Current==Stage.Photograph){float a=Mathf.SmoothStep(0,.7f,Mathf.Clamp01(promptTime/3));GameUI.Text(new Rect(180,450,600,40),GameLanguage.English?"Press ["+KeyBindings.Label(GameAction.Shutter)+"] to capture":"按 ["+KeyBindings.Label(GameAction.Shutter)+"] 留住這一刻",20,new Color(1,.95f,.86f,a),TextAnchor.MiddleCenter);}
  if(Current==Stage.Flash)GameUI.Panel(new Rect(0,0,960,540),Color.white);
  if(Current==Stage.Ended){GameUI.Panel(new Rect(0,0,960,540),Color.white);float a=Mathf.Clamp01(clock/2);GameUI.Text(new Rect(240,210,480,70),GameLanguage.English?"The End":"終",38,new Color(.28f,.2f,.24f,a),TextAnchor.MiddleCenter);if(clock>2&&GameUI.Button(new Rect(370,330,220,42),GameLanguage.English?"Main Menu":"回主選單"))SceneManager.LoadScene(0);}
 }
}
}
