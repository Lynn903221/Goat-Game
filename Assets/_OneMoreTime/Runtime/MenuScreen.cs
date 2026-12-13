using UnityEngine;using UnityEngine.InputSystem;
namespace OneMoreTime {
public sealed class MenuScreen:MonoBehaviour {
 public Font font;public Texture2D artwork;public bool ending;public Texture2D dialogueFrame,goatPortrait;bool instructions;OpeningCinematic opening;bool enteringLevel;bool tutorials;
 EndingCinematic endingCinematic;
 Texture2D titleLogo;Material titleLogoMaterial;
 readonly KeyBindingMenu keyBindingMenu=new KeyBindingMenu();
 void Awake(){CaveChapter.Leave();if(GameStructure.ConsumeSelectionRequest()){tutorials=true;debugTab=1;}if(ending){endingCinematic=new EndingCinematic();return;}titleLogo=Resources.Load<Texture2D>("Branding/GoatTowerAgain");var shader=Resources.Load<Shader>("Branding/LogoMask");if(titleLogo!=null&&shader!=null)titleLogoMaterial=new Material(shader);}
 void OnDestroy(){endingCinematic?.Dispose();opening?.Dispose();if(titleLogoMaterial!=null)Destroy(titleLogoMaterial);}
 void StartJourney(){if(ending)SceneFlow.Load(0);else{MainGameProgress.StartOver();opening?.Dispose();opening=new OpeningCinematic();}}
 void EnterLevel(){if(enteringLevel)return;enteringLevel=true;SceneFlow.LoadMainRoom();}
 void ReturnToMenu(){tutorials=false;instructions=false;keyBindingMenu.Close();}
 void Update(){var k=Keyboard.current;if(ending){endingCinematic.Sequence.Tick(Time.unscaledDeltaTime);if(k!=null){if(k.escapeKey.wasPressedThisFrame)endingCinematic.Sequence.Skip();else if(endingCinematic.Sequence.Complete&&k.enterKey.wasPressedThisFrame)StartJourney();}return;}if(enteringLevel)return;
  if(keyBindingMenu.IsOpen){keyBindingMenu.Tick();return;}
  if(tutorials){if(k!=null&&k.escapeKey.wasPressedThisFrame)ReturnToMenu();return;}
  if(opening!=null){opening.Sequence.Tick(Time.unscaledDeltaTime);if(k!=null){if(k.escapeKey.wasPressedThisFrame)opening.Sequence.Skip();else if(k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame)opening.Sequence.Next();}if(opening.Sequence.Complete)EnterLevel();return;}
  if(k==null)return;
  if(k.escapeKey.wasPressedThisFrame)instructions=false;
  else if(k.enterKey.wasPressedThisFrame&&!instructions)StartJourney();
 }
 void OnGUI(){
  GUI.matrix=Matrix4x4.identity;if(ending||opening!=null)GameUI.Panel(new Rect(0,0,Screen.width,Screen.height),new Color(.03f,.08f,.12f));if(!ending&&opening==null&&artwork!=null)GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),artwork,ScaleMode.ScaleAndCrop);GameUI.Begin(font);
  if(ending){endingCinematic.Draw();if(endingCinematic.Sequence.Complete&&GameUI.Button(new Rect(60,353,300,51),"再玩一次",true,"Enter"))StartJourney();return;}
  if(opening!=null){DrawStory();return;}
  if(tutorials){DrawTutorials();return;}
  if(keyBindingMenu.IsOpen){keyBindingMenu.Draw();return;}
  GameUI.Panel(new Rect(0,0,475,540),new Color(.025f,.10f,.12f,.16f));
  if(ending)GameUI.Text(new Rect(60,170,400,80),"恭喜通關！",48,GameUI.Cream,TextAnchor.MiddleLeft);
  if(!ending&&titleLogoMaterial!=null&&Event.current.type==EventType.Repaint){Graphics.DrawTexture(new Rect(38,10,340,340),titleLogo,titleLogoMaterial);}
  GUI.enabled=!instructions;
  if(GameUI.Button(new Rect(60,334,300,43),ending?"再玩一次":"開始旅程",true,"Enter"))StartJourney();
  if(GameUI.Button(new Rect(60,389,300,36),"五區選關 / 玩法測試"))tutorials=true;
  if(!ending&&GameUI.Button(new Rect(60,435,300,36),"旅人手冊 / 操作說明"))instructions=true;
  if(!ending&&GameUI.Button(new Rect(60,481,300,36),"遊戲設定 / Settings"))keyBindingMenu.Open();
  GUI.enabled=true;
  if(instructions){GameUI.Shade();GameUI.Frame(new Rect(160,32,640,476));GameUI.Text(new Rect(190,52,580,40),"旅人手冊 / Controls",28);GameUI.Divider(190,102,580);
   string[] keys={KeyBindings.Label(GameAction.MoveLeft)+" / "+KeyBindings.Label(GameAction.MoveRight),KeyBindings.Label(GameAction.Jump),KeyBindings.Label(GameAction.MoveDown)+" + "+KeyBindings.Label(GameAction.Jump),KeyBindings.Label(GameAction.Shutter),KeyBindings.Label(GameAction.RecordReplay),KeyBindings.Label(GameAction.Filter),KeyBindings.Label(GameAction.ReplayDirection),KeyBindings.Label(GameAction.Interact),KeyBindings.Label(GameAction.Flashlight),KeyBindings.Label(GameAction.Retry)+" / Esc"};
   string[] hints={"左右移動","跳躍；放開可短跳","向下穿過單向平台","定格；再次按下替換影像","長按 0.25 秒錄影；短按保存／回放／重播","懷舊濾鏡：切換現在與過去","進階回放：短按換方向，按住暫停","操作機關、拍下風景","第四區閃光：取得後暫時驅散迷霧","保留記憶重試／暫停"};
   for(int i=0;i<keys.Length;i++){GameUI.Key(new Rect(190,116+i*31,148,25),keys[i]);GameUI.Text(new Rect(354,114+i*31,416,29),hints[i],15,GameUI.Cream,TextAnchor.MiddleLeft);}
   GameUI.Text(new Rect(190,426,580,23),"能力依區域累積；定格與錄影可同時保留。",13,GameUI.Muted);
   if(GameUI.Button(new Rect(190,460,580,32),"繼續 / Back",true))instructions=false;
  }
 }
 int debugTab;
 void DrawTutorials(){
  GameUI.Shade();GameUI.Frame(new Rect(70,20,820,500));
  GameUI.Text(new Rect(100,35,760,40),"五區旅程",28,GameUI.Gold);
  string[] tabs={"能力練習","五區選關","素材展示"};
  for(int i=0;i<3;i++)if(GameUI.Button(new Rect(100+i*255,84,245,34),tabs[i],debugTab==i))debugTab=i;
  if(debugTab==0){for(int i=0;i<5;i++){
   GUI.enabled=true;
   if(GameUI.Button(new Rect(140,140+i*57,680,45),(i+1)+"  "+GameLanguage.Translate(GameStructure.Abilities[i])))GameStructure.OpenAbility(i+1);
  }GUI.enabled=true;}
  else if(debugTab==1){for(int part=0;part<5;part++){
   GUI.enabled=part<GameStructure.AvailableAreas;if(GameUI.Button(new Rect(100,131+part*63,255,40),(part+1)+" "+GameLanguage.Translate(GameStructure.Parts[part])+" →")){MainGameProgress.StartOver();GameStructure.StartArea(part+1);}GUI.enabled=true;
   for(int room=0;room<3;room++){int slot=part*3+room;GUI.enabled=slot<GameStructure.RoomScenes.Length;
    if(GameUI.Button(new Rect(370+room*160,131+part*63,150,40),(part+1)+"-"+(room+1)+(slot>=GameStructure.RoomScenes.Length?" 尚未開放":"")))GameStructure.OpenRoom(slot);
   }GUI.enabled=true;
  }}else{
   GameUI.Text(new Rect(140,175,680,110),"Browse the game's visual assets in an open exhibition.\nTab switches between walking and four-direction flight.",22,GameUI.Cream,TextAnchor.MiddleCenter);
   if(GameUI.Button(new Rect(220,320,520,50),"Enter asset space",true))GameStructure.OpenAssets();
  }
  if(GameUI.Button(new Rect(100,465,760,35),"Back to main menu",false,"Esc"))ReturnToMenu();
 }
 void DrawStory(){
  opening.Draw();
  if(GameUI.Button(new Rect(726,30,194,36),"略過劇情",false,"Esc"))EnterLevel();
 }

}
}
