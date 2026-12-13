using UnityEngine;
using UnityEngine.InputSystem;

namespace OneMoreTime {
public static class GameLanguage {
 public static bool English=>PlayerPrefs.GetInt("OMT.Language.English",0)==1;
 public static void SetEnglish(bool value){PlayerPrefs.SetInt("OMT.Language.English",value?1:0);PlayerPrefs.Save();}
 static readonly string[,] Words={
  {"繼續遊戲","Resume"},{"重新挑戰","Restart"},{"技能教學","Ability guide"},{"錄影","Record"},{"倒放","Reverse"},{"濾鏡","Filter"},
  {"本關可用","Available"},{"本關尚不可用 · 預覽","Preview only"},{"尚無裝備","No equipment"},{"目前裝備","Equipped"},
  {"主選單","Main Menu"},{"返回","Back"},{"遊戲設定","Settings"},{"目前","Current"},
  {"開始旅程","Start Journey"},{"五區選關 / 玩法測試","Campaign / Debug"},{"旅人手冊 / 操作說明","Guide / Controls"},
  {"繼續旅程","Resume"},{"暫停","Paused"},{"回到主選單","Back to main menu"},{"保留記憶重試","Retry with memories"},{"重設（立即死亡）","Reset (die)"},
  {"再玩一次","Play Again"},{"恭喜通關！","Journey Complete!"},{"看操作示範","Show demonstration"},{"下一句","Next"},
  {"森林","Forest"},{"瀑布","Waterfall"},{"洞窟","Cavern"},{"宅邸","Mansion"},{"雪地／櫻花林","Tundra / Sakura Forest"},
  {"定格","Shutter"},{"錄影與回放","Record and Replay"},{"進階回放","Advanced Replay"},{"閃光","Photoflash"},{"懷舊濾鏡","Past Filter"},
  {"繼續","Resume"},{"重設","Reset"},{"返回主選單","Back to main menu"},{"選項","Options"},{"小山羊","Goat"},
  {"五區旅程","Five-area Journey"},{"能力練習","Ability Practice"},{"五區選關","Campaign Select"},{"素材展示","Asset Gallery"},{"尚未開放","Coming Soon"},{"略過劇情","Skip Story"},{"進入素材展示","Enter asset space"}
 };
 static bool HasChinese(string text){foreach(char c in text)if(c>='\u3400'&&c<='\u9fff')return true;return false;}
 public static string Translate(string text){
  if(string.IsNullOrEmpty(text)||text=="繁體中文"||text=="English")return text;
  for(int i=0;i<Words.GetLength(0);i++)if(text==Words[i,0]||text==Words[i,1])return Words[i,English?1:0];
  int separator=text.IndexOf(" / ",System.StringComparison.Ordinal);
  if(separator>=0){string first=text.Substring(0,separator),second=text.Substring(separator+3);if(HasChinese(first)&&!HasChinese(second))return English?second:first;}
  return text;
 }
}

// Shared by the main menu and pause menus; no scene references are required.
public sealed class KeyBindingMenu {
 static readonly GameAction[] Actions = {
  GameAction.MoveLeft, GameAction.MoveRight, GameAction.MoveUp,
  GameAction.MoveDown, GameAction.Jump, GameAction.Retry,
  GameAction.Shutter, GameAction.RecordReplay, GameAction.Filter,
  GameAction.ReplayDirection, GameAction.Flashlight, GameAction.Pause
 };
 static readonly string[] ActionNames = {
  "向左 / Left", "向右 / Right", "向上・互動 / Up・Interact",
  "向下 / Down", "跳躍 / Jump", "重試 / Retry",
  "定格 / Shutter", "錄影・回放 / Record・Replay", "濾鏡 / Filter",
  "倒播・暫停 / Reverse・Hold", "閃光 / Photoflash", "暫停 / Pause"
 };
 public readonly PauseScreen Pause = new PauseScreen();
 public bool IsOpen { get; private set; }
 public GameAction? CapturingAction { get; private set; }
 public string Status { get; private set; }
 int captureStartedFrame;

 public void Open() {
  IsOpen = true;
  CapturingAction = null;
  Status = null;
  KeyBindings.SuppressUntilRelease();
 }

 public void Close() {
  GameAudio.SaveVolumes();
  CapturingAction = null;
  IsOpen = false;
  KeyBindings.SuppressUntilRelease();
 }

 public void BeginCapture(GameAction action) {
  if (!IsOpen || action == GameAction.Pause) return;
  CapturingAction = action;
  captureStartedFrame = Time.frameCount;
  Status = null;
 }

 // Shared by the keyboard listener and focused tests of cancellation/validation.
 public bool TryCapture(Key key) {
  if (!IsOpen || !CapturingAction.HasValue) return false;
  if (key == Key.Escape) {
   CapturingAction = null;
   Status = "已取消 / Cancelled";
   KeyBindings.SuppressUntilRelease();
   return false;
  }
  if (!KeyBindings.IsBindable(key)) {
   Status = "此按鍵保留給選單，請選另一個 / This key is reserved for menus.";
   return false;
  }
  var action = CapturingAction.Value;
  if (!KeyBindings.SetBinding(action, key)) return false;
  CapturingAction = null;
  Status = "已儲存；如有重複，按鍵已互換 / Saved; conflicting bindings swap.";
  KeyBindings.SuppressUntilRelease();
  return true;
 }

 public void Tick() {
  if (!IsOpen) return;
  var keyboard = Keyboard.current;
  if (keyboard == null) return;
  if (CapturingAction.HasValue) {
   // Ignore any input from the click/frame that began capture.
   if (Time.frameCount <= captureStartedFrame) return;
   if (keyboard.escapeKey.wasPressedThisFrame) {
    TryCapture(Key.Escape);
    return;
   }
   foreach (var key in keyboard.allKeys) {
    if (!key.wasPressedThisFrame) continue;
    TryCapture(key.keyCode);
    break;
   }
   return;
  }
  if (keyboard.escapeKey.wasPressedThisFrame) Close();
 }

 public void Draw() {
  if (!IsOpen) return;
  GameUI.Shade();
  GameUI.Frame(new Rect(60, 20, 840, 500));
  GameUI.Text(new Rect(88, 36, 784, 40), "遊戲設定 / Settings", 28, GameUI.Gold);
  string mode = KeyBindings.CurrentPresetIndex < 0
   ? "自訂 / Custom" : KeyBindings.PresetName(KeyBindings.CurrentPresetIndex);
  GameUI.Text(new Rect(380, 36, 492, 40), "目前 / Current: " + mode, 15, GameUI.Muted, TextAnchor.MiddleRight);
  bool previousEnabled = GUI.enabled;
  GUI.enabled = previousEnabled && !CapturingAction.HasValue;
  GameAudio.MusicVolume = DrawVolume(88, "音樂 / Music", GameAudio.MusicVolume);
  GameAudio.EffectsVolume = DrawVolume(496, "音效 / SFX", GameAudio.EffectsVolume);
  if (GameUI.Button(new Rect(88, 112, 376, 42), "1  WASD · JKL/I · R Shift · Space", KeyBindings.CurrentPresetIndex == 0)) ApplyPreset(0);
  if (GameUI.Button(new Rect(496, 112, 376, 42), "2  Arrows · ZXC/V · L Shift · Space", KeyBindings.CurrentPresetIndex == 1)) ApplyPreset(1);
  GUI.enabled = previousEnabled;
  GameUI.Text(new Rect(88, 165, 784, 25), "點選按鍵更改；向下＋跳躍穿過平台 / Click a key to rebind. Down + Jump: drop through.", 14, GameUI.Muted);
  GameUI.Divider(88, 196, 784);
  for (int i = 0; i < Actions.Length; i++) {
   float x = i < 6 ? 88 : 496;
   float y = 210 + (i < 6 ? i : i - 6) * 34;
   var action = Actions[i];
   bool capturing = CapturingAction == action;
   GameUI.Text(new Rect(x, y, 258, 28), ActionNames[i], 16,
    capturing ? GameUI.Gold : GameUI.Cream, TextAnchor.MiddleLeft);
   var keyRect = new Rect(x + 268, y, 108, 27);
   bool fixedKey = action == GameAction.Pause;
   GameUI.Key(keyRect, capturing ? "輸入 / Press…" : KeyBindings.Label(action), capturing);
   GUI.enabled = previousEnabled && !fixedKey && !CapturingAction.HasValue;
   if (GUI.Button(keyRect, GUIContent.none, GUIStyle.none)) BeginCapture(action);
   GUI.enabled = previousEnabled;
  }
  string help = CapturingAction.HasValue
   ? "按新鍵；Esc 取消。Enter／H 保留給選單。 / Press a key; Esc cancels. Enter/H are reserved."
   : "自動儲存；重複按鍵會互換。Esc 固定為暫停。 / Auto-saved; duplicate keys swap. Esc stays Pause.";
  GameUI.Text(new Rect(88, 421, 784, 41), Status ?? help, 14,
   CapturingAction.HasValue ? GameUI.Gold : GameUI.Muted);
  GUI.enabled = previousEnabled && !CapturingAction.HasValue;
  if (GameUI.Button(new Rect(88, 472, 160, 32), "繁體中文", !GameLanguage.English)) GameLanguage.SetEnglish(false);
  if (GameUI.Button(new Rect(260, 472, 160, 32), "English", GameLanguage.English)) GameLanguage.SetEnglish(true);
  GUI.enabled = previousEnabled;
  if (GameUI.Button(new Rect(496, 472, 376, 32), "返回 / Back", false, "Esc")) Close();
 }

 static float DrawVolume(float x, string label, float value) {
  GameUI.Text(new Rect(x, 73, 105, 30), label, 16, GameUI.Cream, TextAnchor.MiddleLeft);
  value = GameUI.VolumeSlider(new Rect(x + 108, 73, 212, 30), value);
  GameUI.Text(new Rect(x + 320, 73, 56, 30), Mathf.RoundToInt(value * 100) + "%", 16, GameUI.Gold, TextAnchor.MiddleRight);
  return value;
 }

 public void ApplyPreset(int index) {
  if (!IsOpen || CapturingAction.HasValue) return;
  KeyBindings.ApplyPreset(index);
  KeyBindings.SuppressUntilRelease();
  Status = "已套用並儲存 / Preset applied and saved";
 }
}
}
