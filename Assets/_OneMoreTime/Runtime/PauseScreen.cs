using UnityEngine;

namespace OneMoreTime {
public sealed class PauseScreen {
 public enum Command { None, Resume, Reset, Retry }
 static readonly string[] EnglishTabs = { "Snap", "Rec", "Rev", "Flash", "Lens" };
 static readonly string[] Tabs = { "定格", "錄影", "倒放", "閃光", "濾鏡" };
 static readonly CameraModules[] Modules = {
  CameraModules.Shutter, CameraModules.Replay, CameraModules.AdvancedReplay,
  CameraModules.Flashlight, CameraModules.PastLens
 };
 static readonly string[] Artwork = {
  AbilityArt.ShutterCamera, AbilityArt.ReplayTape, AbilityArt.ArcaneReplayTape,
  AbilityArt.FlashModule, AbilityArt.PastLens
 };
 int selected = -1;
 CameraModules previous;
 Texture2D illustration;
 int artIndex = -1;

 public int Selected => selected;
 public void Inspect(CameraModules available, int tab = -1) {
  if (tab >= 0 && tab < Tabs.Length) selected = tab;
  else if (selected < 0 || previous != available) {
   selected = 0;
   for (int i = 0; i < Modules.Length; i++)
    if ((available & Modules[i]) != 0) selected = i;
  }
  previous = available;
 }
 public bool Available => selected >= 0 && (previous & Modules[selected]) != 0;

 public Command Draw(Component owner, KeyBindingMenu controls, string title, bool deaths = false) {
  var equipped = CameraEquipment.For(owner);
  Inspect(equipped);
  GameUI.Shade();
  GameUI.Frame(new Rect(44, 44, 304, 452));
  GameUI.Frame(new Rect(364, 44, 552, 452));
  GameUI.Text(new Rect(68, 64, 256, 46), "暫停  /  Pause", 29, GameUI.Gold);
  GameUI.Text(new Rect(68, 111, 256, 29), title, 16, GameUI.Muted);
  GameUI.Divider(68, 147, 256);
  if (GameUI.Button(new Rect(68, 166, 256, 41), "繼續遊戲", true, "Esc")) return Command.Resume;
  if (GameUI.Button(new Rect(68, 219, 256, 41), "遊戲設定 / Settings")) controls.Open();
  if (GameUI.Button(new Rect(68, 272, 256, 41), "重新挑戰")) return Command.Reset;
  if (GameUI.Button(new Rect(68, 325, 256, 41), "回到主選單")) SceneFlow.Load(0);
  GameUI.Divider(68, 386, 256);
  if (owner is RunManager) {
   if (GameUI.Button(new Rect(68, 411, 256, 41), "保留記憶重試")) return Command.Retry;
  } else {
   CameraEquipment.Draw(new Rect(58, 393, 136, 88), equipped);
   if (deaths) GameUI.PauseDeathCounter(new Vector2(320, 457), MainGameProgress.DeathCount);
   else GameUI.Text(new Rect(190, 418, 134, 36), equipped == CameraModules.None ? "尚無裝備" : "目前裝備", 15, GameUI.Muted, TextAnchor.MiddleRight);
  }
  GameUI.Text(new Rect(390, 65, 300, 36), "技能教學", 24, GameUI.Cream);
  string[] tabs = GameLanguage.English ? EnglishTabs : Tabs;
  for (int i = 0; i < tabs.Length; i++) {
   if (GameUI.Button(new Rect(390 + 102*i, 114, 92, 37), tabs[i], selected == i))
    Inspect(equipped, i);
  }
  GameUI.Text(new Rect(670, 65, 220, 36), Available ? "本關可用" : "本關尚不可用 · 預覽", 15,
   Available ? GameUI.Mint : GameUI.Muted, TextAnchor.MiddleRight);
  if (artIndex != selected) {
   illustration = AbilityArt.Texture(Artwork[selected]);
   artIndex = selected;
  }
  if (illustration != null) GUI.DrawTexture(new Rect(783, 158, 108, 96), illustration, ScaleMode.ScaleToFit);
  DrawLesson(owner is RunManager || owner is NostalgiaChapter);
  return Command.None;
 }

 static void Lesson(string title, string first, string second, string third, string tip) {
  GameUI.Text(new Rect(390, 176, 390, 56), title, 23, GameUI.Gold, TextAnchor.MiddleLeft);
  GameUI.Divider(390, 249, 500);
  Step(1, first);
  Step(2, second);
  Step(3, third);
  GameUI.Panel(new Rect(390, 416, 500, 57), new Color(.12f,.25f,.22f));
  GameUI.Panel(new Rect(390, 416, 3, 57), GameUI.Mint);
  GameUI.Text(new Rect(405, 416, 470, 57), tip, 15, GameUI.Mint, TextAnchor.MiddleLeft);
 }
 static void Step(int n, string text) {
  float y = 256 + 50*(n-1);
  GameUI.Text(new Rect(390, y, 34, 50), "0"+n, 15, GameUI.Gold, TextAnchor.MiddleLeft);
  GameUI.Text(new Rect(428, y, 462, 50), text, 17, GameUI.Cream, TextAnchor.MiddleLeft);
 }
 static string Key(GameAction action) => "[" + KeyBindings.Label(action) + "]";
 void DrawLesson(bool classic) {
  string record = Key(GameAction.RecordReplay), direction = Key(GameAction.ReplayDirection);
  string snap = Key(GameAction.Shutter), jump = Key(GameAction.Jump);
  if (GameLanguage.English) {
   switch (selected) {
    case 0:
     Lesson("Make a step in midair", $"Jump with {jump} beside a high ledge.",
      $"Press {snap} as you rise to leave a copy.",
      "Land, jump onto the copy, then jump to the ledge.",
      classic ? $"Press {snap} again to clear your copy." : $"Press {snap} earlier for a lower step.");
     break;
    case 1:
     Lesson("Hold a plate with a replay", classic ? $"Tap {record} to record." : $"Hold {record} briefly to record, then release.",
      $"Wait on the plate. Tap {record} to save and rewind.",
      $"Tap {record} to replay. Cross while the copy waits.",
      classic ? "After playback, tap Record to clear the memory." : "You have up to 10 seconds. Waiting counts too.");
     break;
    case 2:
     Lesson("Turn a fall into a lift", $"Hold {record}, drop into a pit, then tap {record} to save.",
      $"Tap {direction} to reverse, then {record} to play.",
      $"Hold {direction} to pause the copy and jump onto it.",
      $"Release {direction} to resume. Tap to change direction.");
     break;
    case 3:
     Lesson("Clear the mist", "Move close to the mist.",
      $"Press {Key(GameAction.Flashlight)} to reveal nearby platforms.",
      "Cross before the mist returns.",
      "Wait for the flash to recharge before using it again.");
     break;
    case 4:
     Lesson("Find a route through time", "Look for a safe spot near the broken bridge.",
      $"Press {Key(GameAction.Filter)} to switch eras and check the path.",
      $"Jump with {jump}. You can switch eras in midair.",
      "Save your recording before switching eras.");
     break;
   }
   return;
  }
  switch (selected) {
   case 0:
    Lesson("留下分身，搭出空中踏板", $"靠近高台，按 {jump} 起跳。",
     $"上升到一半時按 {snap}，留下定格分身。",
     "回到地面，跳上分身，再從分身跳到高台。",
     classic ? $"再按 {snap} 清除定格。定格與錄影只能保留一種。" : $"跳不上去？早一點按 {snap}，用較低的分身取代原本的。");
    break;
   case 1:
    Lesson("讓分身替你踩住機關", classic ? $"按一下 {record} 開始錄影。" : $"長按 {record} 約 0.25 秒開始錄影，然後放開。",
     $"走到踏板上，等幾秒，再短按 {record} 保存並回到起點。",
     $"短按 {record} 播放，趁分身踩住踏板時通過。",
     classic ? "想重新錄影？播放後再按一次錄影鍵清除記憶。" : "最多錄製 10 秒。等待也會錄進去，記得留足過門時間。");
    break;
   case 2:
    Lesson("把下落變成上升", $"長按 {record} 開始，跳入坑中，落地後短按 {record} 保存。",
     $"短按 {direction} 切換倒放，再短按 {record} 播放。",
     $"分身升到合適高度時按住 {direction}，跳上分身。",
     $"放開 {direction} 就會繼續播放。短按切換方向，長按才會暫停。");
    break;
   case 3:
    Lesson("用閃光照出霧中的路", "先靠近迷霧邊緣，讓要照亮的區域進入閃光範圍。",
     $"按 {Key(GameAction.Flashlight)} 驅散附近的霧，找出落腳點。",
     "趁霧還沒回來，沿著平台前進。",
     "如果霧又聚起來，先站穩，等閃光冷卻後再照一次。");
    break;
   case 4:
    string lens = Key(GameAction.Filter);
    Lesson("在兩個年代之間找路", "遇到斷橋時，先在安全的地面觀察另一個年代的平台。",
     $"按 {lens} 切換年代，確認前方的落腳點。",
     $"按 {jump} 跳過去。需要時可在空中再按 {lens}。",
     "錄影時無法切換年代。先保存錄影，再切換年代。");
    break;
  }
 }
}
}
