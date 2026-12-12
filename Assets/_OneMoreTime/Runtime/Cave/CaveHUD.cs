using UnityEngine;
namespace OneMoreTime {
internal static class CaveHUD {
 static readonly Color navy=new Color(.025f,.046f,.092f);
 const TextAnchor Center=TextAnchor.MiddleCenter;
 public static void Draw(CaveRoom room,string notice){
  var j=room.journey;var r=room.replay;var fx=j.effects;
  room.Capture.DrawShutter();room.shutter.DrawOverlay();
  r.DrawHUD();
  if(room.Paused)return;
  fx.Overlay();
  GameUI.Panel(new Rect(0,0,960,58),navy);
  GameUI.Panel(new Rect(0,499,960,41),navy);
  GameUI.Panel(new Rect(0,57,960,1),new Color(.2f,.43f,.51f));
  GameUI.Panel(new Rect(18,13,3,32),GameUI.Mint);
  GameUI.Text(new Rect(30,4,200,27),j.Title,18,GameUI.Cream,TextAnchor.MiddleLeft);
  GameUI.Text(new Rect(30,29,207,22),"星光  "+j.Collected+" / "+j.stars.Length+"     失敗  "+room.Deaths,13,GameUI.Gold);
  string keys="[A] [D] 移動   [Space] 跳   [E] 定格   [R] 重試";
  if(room.exploration&&room.exploration.Unlocked)keys+="   [I] 閃光";else keys+="   [X] 取物";
  string use=room.Recording?"[Q] 保存":r.Memory==null?"長按 [Q] 錄影":"[Q] 回放   長按重錄";
  if(r.ReplayUpgradeUnlocked)use+="   點 [Shift] 換向   按住暫停";
  GameUI.ControlText(new Rect(226,5,443,24),keys,13,GameUI.Muted,TextAnchor.MiddleLeft);
  GameUI.ControlText(new Rect(226,28,443,24),use,14,GameUI.Cream,TextAnchor.MiddleLeft);
  bool rewind=r.State==RewindPlaytest.Mode.Rewinding;
  bool waiting=r.Memory!=null&&!room.echo.Active&&!rewind;
  float time=room.Recording?r.RecordSeconds:rewind?r.RewindSeconds:waiting&&r.PlaybackBackwards?r.Memory.Duration:r.PlaybackSeconds;
  float duration=r.Memory?.Duration??10;
  var tint=room.Recording?new Color(1,.4f,.32f):rewind?GameUI.Mint:fx.Ink;
  string mode=room.Recording?"錄影":rewind?"回溯":r.Memory==null?"準備錄影":r.PlaybackHeld?"暫停":(waiting?"待播 · ":"")+(r.PlaybackBackwards?"倒放":"正放");
  GameUI.Text(new Rect(685,8,132,24),mode,15,tint);
  GameUI.Text(new Rect(804,6,134,24),time.ToString("0.0")+" / "+duration.ToString("0.0")+" s",14,GameUI.Cream,TextAnchor.MiddleRight);
  float length=252*Mathf.Clamp01(time/Mathf.Max(.02f,duration));
  GameUI.Panel(new Rect(686,36,252,5),new Color(.17f,.25f,.33f));
  GameUI.Panel(new Rect(686,36,length,5),tint);
  GameUI.Diamond(681+length,33,tint);
  GameUI.ControlText(new Rect(16,501,928,37),j.Hint,16,GameUI.Cream,Center);
  if(!string.IsNullOrEmpty(notice)){
   GameUI.Panel(new Rect(190,456,580,32),new Color(.02f,.05f,.1f,.88f));
   GameUI.ControlText(new Rect(190,456,580,32),notice,15,GameUI.Gold,Center);
  }
  if(room.memoryGates.Length>0&&room.memoryGates[0].Active){
   var gate=room.memoryGates[0];
   GameUI.Panel(new Rect(745,74,196,36),navy);
   GameUI.Text(new Rect(745,74,196,34),"石門開啟  "+gate.Remaining.ToString("0.0")+" s",17,GameUI.Gold,Center);
   GameUI.Panel(new Rect(745,107,196*gate.Remaining/gate.lingerSeconds,3),GameUI.Gold);
  }
  if(!room.Complete)return;
  GameUI.Shade();
  GameUI.Panel(new Rect(0,0,960,540),new Color(0,0,0,room.TransitionProgress*.8f));
  GameUI.Text(new Rect(200,174,560,52),j.Title+"  ·  完成",26,GameUI.Gold,Center);
  GameUI.Text(new Rect(200,227,560,34),"收集星光  "+j.Collected+" / "+j.stars.Length+"     失敗  "+room.Deaths+" 次",18,GameUI.Cream,Center);
  if(!room.ChapterMode&&GameUI.Button(new Rect(300,292,360,42),"返回五區選關",true))GameStructure.OpenSelection();
 }
}
}
