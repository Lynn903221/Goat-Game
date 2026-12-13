using UnityEngine;
namespace OneMoreTime {
// Room-local extension: the photographic tool is equipment, never a second memory slot.
public sealed class CaveExploration : MonoBehaviour {
 public CaveRoom room;public RewindPlaytest labReplay;
 RewindPlaytest Scope=>room==null?labReplay:room.journey==null&&room.manor==null?room.replay:null;
 PlayerMotor2D Player=>room!=null?room.player:labReplay.player;
 bool Blocked=>room!=null?(room.Paused||room.Complete||room.DeathReview):labReplay.Paused;
 public CaveChandelier[] chandeliers;public CaveFog[] fog;
 public SpriteRenderer chest;public Vector2 pickup;public bool startsWithFlash;
 public SpriteRenderer flashLight;public float flashRadius=17,cooldownSeconds=1.2f;
 public bool Unlocked{get;private set;}public float Cooldown{get;private set;}public float FlashRemaining{get;private set;}
 public string Hint=>room==null?"[I] 閃光驅霧":!Unlocked?(Vector2.Distance(room.player.Position,pickup)<2?"[X] 打開金色相機箱 · 獲得閃光燈":"沿水晶踏階攀升，進入舊宅尋找金色相機箱。"):
  room.roomNumber==6?"[I] 閃光驅霧 · 迷霧六秒後回來；沿顯現的踏階前進。":"[I] 閃光驅霧（暫時清晰） · 淺藍吊燈踩後搖晃，再墜落；不要久留。";
 public void Init(){Unlocked=startsWithFlash||(room!=null&&room.journey==null&&CaveChapter.FlashUnlocked);ResetState();}
 public bool Interact(){if(room==null||room.Paused||room.Complete||room.DeathReview)return false;if(Unlocked||Vector2.Distance(room.player.Position,pickup)>2)return false;Unlocked=true;CaveChapter.UnlockFlash();if(chest!=null)chest.color=new Color(.4f,.55f,.55f);room.Say("獲得閃光燈 · 按 [I] 驅散附近迷霧，霧會在六秒後回來");return true;}
 public bool Flash(){
  if(Blocked)return false;
  if(!Unlocked){room?.Say("先找到金色相機箱，按 [X] 取得閃光燈");return false;}
  if(Cooldown>0)return false;
  Cooldown=cooldownSeconds;FlashRemaining=.22f;
  foreach(var f in fog)if(f.gameObject.activeInHierarchy)f.Reveal(Player.Position,flashRadius);
  if(room!=null){room.manor?.Flash();room.Capture.Snap();}
  return true;
 }
 public void Tick(float dt){Cooldown=Mathf.Max(0,Cooldown-dt);FlashRemaining=Mathf.Max(0,FlashRemaining-dt);foreach(var f in fog)if(Scope==null||!Scope.ShouldHold(f))f.Tick(dt);foreach(var c in chandeliers)if(Scope==null||!Scope.ShouldHold(c))c.Tick(Player,dt);Present();}
 public void ResetState(){Cooldown=FlashRemaining=0;foreach(var c in chandeliers)c.Restore();foreach(var f in fog)f.ResetState();if(chest!=null)chest.color=Unlocked?new Color(.4f,.55f,.55f):GameUI.Gold;Present();}
 void Present(){if(flashLight==null)return;flashLight.transform.position=Player.Position;flashLight.color=new Color(1,.93f,.73f,FlashRemaining/.22f);}
 public sealed class RewindState {public float cooldown,flash;public float[] fog;public CaveChandelier.RewindState[] lamps;}
 public RewindState CaptureRewind(){var s=new RewindState{cooldown=Cooldown,flash=FlashRemaining,fog=new float[fog.Length],lamps=new CaveChandelier.RewindState[chandeliers.Length]};for(int i=0;i<fog.Length;i++)s.fog[i]=fog[i].CaptureRewind();for(int i=0;i<chandeliers.Length;i++)s.lamps[i]=chandeliers[i].CaptureRewind();return s;}
 public void RestoreRewind(RewindState s){Cooldown=s.cooldown;FlashRemaining=s.flash;for(int i=0;i<fog.Length;i++)if(Scope==null||Scope.CanRestore(fog[i]))fog[i].RestoreRewind(s.fog[i]);for(int i=0;i<chandeliers.Length;i++)if(Scope==null||Scope.CanRestore(chandeliers[i]))chandeliers[i].RestoreRewind(s.lamps[i]);Present();}

}
}
