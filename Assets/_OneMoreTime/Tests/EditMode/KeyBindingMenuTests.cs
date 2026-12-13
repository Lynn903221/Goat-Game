using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OneMoreTime.Tests {
public class KeyBindingMenuTests {
 bool hadPreferences; string preferences;
 [SetUp] public void SetUp() {
  hadPreferences=PlayerPrefs.HasKey(KeyBindings.PreferencesKey);
  preferences=PlayerPrefs.GetString(KeyBindings.PreferencesKey, "");
  KeyBindings.ApplyPreset(0);
 }
 [TearDown] public void TearDown() {
  if(hadPreferences)PlayerPrefs.SetString(KeyBindings.PreferencesKey,preferences);
  else PlayerPrefs.DeleteKey(KeyBindings.PreferencesKey);
  PlayerPrefs.Save();KeyBindings.Reload();
 }
 [Test] public void LanguageSwitchPreservesBindingsAndVolume() {
  const string key="OMT.Language.English";
  bool had=PlayerPrefs.HasKey(key), english=GameLanguage.English;
  var snap=KeyBindings.Get(GameAction.Shutter);
  float volume=GameAudio.MusicVolume;
  try {
   GameLanguage.SetEnglish(true);
   Assert.AreEqual("Settings",GameLanguage.Translate("遊戲設定 / Settings"));
   Assert.AreEqual("Ability guide",GameLanguage.Translate("技能教學"));
   GameLanguage.SetEnglish(false);
   Assert.AreEqual("遊戲設定",GameLanguage.Translate("遊戲設定 / Settings"));
   Assert.AreEqual(snap,KeyBindings.Get(GameAction.Shutter));
   Assert.AreEqual(volume,GameAudio.MusicVolume);
  } finally {
   if(had)GameLanguage.SetEnglish(english);else PlayerPrefs.DeleteKey(key);
   PlayerPrefs.Save();
  }
 }
 [Test] public void GuidePreviewsLockedSkillsAndFollowsNewEquipment() {
  var guide = new PauseScreen();
  guide.Inspect(CameraModules.None);
  Assert.IsFalse(guide.Available);
  var basic = CameraModules.Shutter | CameraModules.Replay;
  guide.Inspect(basic);
  Assert.AreEqual(1, guide.Selected);
  Assert.IsTrue(guide.Available);
  guide.Inspect(basic, 3);
  guide.Inspect(basic);
  Assert.AreEqual(3, guide.Selected);
  Assert.IsFalse(guide.Available);
  guide.Inspect(basic | CameraModules.AdvancedReplay);
  Assert.AreEqual(2, guide.Selected);
  Assert.IsTrue(guide.Available);
 }
 [Test] public void VolumesAreIndependentClampedAndSavedAcrossPresetChanges() {
  var music = PlayerPrefs.GetFloat(GameAudio.MusicKey, -1);
  var effects = PlayerPrefs.GetFloat(GameAudio.EffectsKey, -1);
  try {
   var menu = new KeyBindingMenu();
   menu.Open();
   GameAudio.MusicVolume = -1;
   GameAudio.EffectsVolume = 2;
   Assert.AreEqual(0f, GameAudio.MusicVolume);
   Assert.AreEqual(1f, GameAudio.EffectsVolume);
   GameAudio.EffectsVolume = .37f;
   menu.ApplyPreset(1);
   menu.Close();
   Assert.AreEqual(0f, PlayerPrefs.GetFloat(GameAudio.MusicKey, -1));
   Assert.AreEqual(.37f, PlayerPrefs.GetFloat(GameAudio.EffectsKey));
  } finally {
   if (music < 0) PlayerPrefs.DeleteKey(GameAudio.MusicKey);
   else PlayerPrefs.SetFloat(GameAudio.MusicKey, music);
   if (effects < 0) PlayerPrefs.DeleteKey(GameAudio.EffectsKey);
   else PlayerPrefs.SetFloat(GameAudio.EffectsKey, effects);
  }
 }
 [Test] public void EscapeCancelsCaptureWithoutClosingSettingsOrChangingKey() {
  var menu=new KeyBindingMenu();menu.Open();menu.BeginCapture(GameAction.Jump);
  Assert.IsFalse(menu.TryCapture(Key.Escape));Assert.IsTrue(menu.IsOpen);
  Assert.IsNull(menu.CapturingAction);Assert.AreEqual(Key.Space,KeyBindings.Get(GameAction.Jump));
  menu.Close();Assert.IsFalse(menu.IsOpen);
 }
 [Test] public void ReservedKeyCanBeCorrectedAndSuccessfulCapturePersists() {
  var menu=new KeyBindingMenu();menu.Open();menu.BeginCapture(GameAction.Shutter);
  Assert.IsFalse(menu.TryCapture(Key.Enter));Assert.AreEqual(GameAction.Shutter,menu.CapturingAction);
  Assert.IsNotEmpty(menu.Status);Assert.IsTrue(menu.TryCapture(Key.V));
  Assert.IsNull(menu.CapturingAction);KeyBindings.Reload();Assert.AreEqual(Key.V,KeyBindings.Get(GameAction.Shutter));
 }
 [Test] public void FlashlightCanBeCapturedAndSavedWithoutChangingOtherAbilities() {
  var menu=new KeyBindingMenu();menu.Open();menu.BeginCapture(GameAction.Flashlight);
  Assert.AreEqual(GameAction.Flashlight,menu.CapturingAction);Assert.IsTrue(menu.TryCapture(Key.B));
  KeyBindings.Reload();Assert.AreEqual(Key.B,KeyBindings.Get(GameAction.Flashlight));
  Assert.AreEqual(Key.J,KeyBindings.Get(GameAction.Shutter));Assert.AreEqual(Key.K,KeyBindings.Get(GameAction.RecordReplay));
  Assert.AreEqual(Key.L,KeyBindings.Get(GameAction.Filter));
 }
 [Test] public void DuplicateCaptureSwapsAndClosingCancelsPendingCapture() {
  var menu=new KeyBindingMenu();menu.Open();menu.BeginCapture(GameAction.RecordReplay);
  Assert.IsTrue(menu.TryCapture(Key.J));Assert.AreEqual(Key.K,KeyBindings.Get(GameAction.Shutter));
  Assert.AreEqual(Key.J,KeyBindings.Get(GameAction.RecordReplay));
  menu.BeginCapture(GameAction.Filter);menu.Close();Assert.IsFalse(menu.TryCapture(Key.B));
  Assert.AreEqual(Key.L,KeyBindings.Get(GameAction.Filter));
  menu.Open();menu.BeginCapture(GameAction.Pause);Assert.IsNull(menu.CapturingAction);
 }
}
}
