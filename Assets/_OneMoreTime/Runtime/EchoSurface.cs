using UnityEngine;
namespace OneMoreTime {
public sealed class EchoSurface : MonoBehaviour {
 public bool EraBound{get;private set;}
 public bool RecordedEraPast{get;private set;}
 public void BindEra(bool past){EraBound=true;RecordedEraPast=past;}
 public bool EraVisible{get;private set;}=true;
 public bool ActiveInEra=>Active&&EraVisible;
 // EraVisible is physical eligibility; an aura may reveal the sprite across eras.
 public void SetEraVisible(bool visible,bool revealAcrossEra=false){EraVisible=visible;if(visual!=null)visual.renderer2D.enabled=visible||(revealAcrossEra&&Active);if(!visible&&support!=null)support.enabled=false;}
 public PlayerVisual visual;public SpriteRenderer support;
 float fade;public bool Active{get;private set;}public RecordedFrame Pose{get;private set;}
 public bool SupportPendingClearance{get;private set;}
 public bool SupportPendingLanding{get;private set;}
 PlayerMotor2D capturedPlayer;Rect capturedBody;
 PlayerMotor2D landingPlayer;ulong groundContactVersion;
 public void Show(RecordedFrame pose,bool active,bool preserveSupportGates=false){fade=0;Pose=pose;Active=active;if(!preserveSupportGates)ResetSupportGates();gameObject.SetActive(true);visual.Pose(pose.position,pose.facing,pose.state,pose.frame,new Color(.4f,.95f,1,active?.72f:.25f));support.enabled=active;}
 // Each new copy waits for a physical landing. Echoes cannot arm one another,
 // and rewinding the player's grounded flag does not count as a live landing.
 public void WaitForGroundContact(PlayerMotor2D player){landingPlayer=player;groundContactVersion=player!=null?player.GroundContactVersion:0;SupportPendingLanding=true;}
 // Shutter remains an active plate source while its collision waits for the
 // live goat to leave the captured body completely. Replay does not use this gate.
 public void WaitForPlayerToExit(PlayerMotor2D player){
  capturedPlayer=player;SupportPendingClearance=player!=null;
  if(player==null)return;
  float width=Mathf.Max(player.tuning.width,player.tuning.backWidth),height=Mathf.Max(player.tuning.height,player.tuning.backHeight);
  capturedBody=new Rect(Pose.position.x-width*.5f,Pose.position.y,width,height);
 }
 public bool CanSupport(PlayerMotor2D player){
  if(!ActiveInEra)return false;
  if(SupportPendingLanding&&landingPlayer!=null&&landingPlayer.GroundContactVersion!=groundContactVersion){SupportPendingLanding=false;landingPlayer=null;}
  if(SupportPendingClearance){
   var owner=capturedPlayer!=null?capturedPlayer:player;if(owner==null)return false;
   var body=new Rect(owner.Position.x-owner.tuning.width*.5f,owner.Position.y,owner.tuning.width,owner.tuning.height);
   float gap=Mathf.Max(.001f,owner.tuning.skin);
   bool clear=body.xMax<capturedBody.xMin-gap||body.xMin>capturedBody.xMax+gap||body.yMax<capturedBody.yMin-gap||body.yMin>capturedBody.yMax+gap;
   if(clear){SupportPendingClearance=false;capturedPlayer=null;}
  }
  return !SupportPendingLanding&&!SupportPendingClearance;
 }
 void ResetSupportGates(){SupportPendingClearance=SupportPendingLanding=false;capturedPlayer=landingPlayer=null;groundContactVersion=0;}
 public void Finish(){Active=false;ResetSupportGates();support.enabled=false;fade=.22f;}
 public void TickFade(float dt){if(fade<=0)return;fade=Mathf.Max(0,fade-dt);var c=visual.renderer2D.color;c.a=.72f*fade/.22f;visual.renderer2D.color=c;if(fade==0)gameObject.SetActive(false);}
 public void Clear(){fade=0;Active=false;ResetSupportGates();gameObject.SetActive(false);}
}
}
