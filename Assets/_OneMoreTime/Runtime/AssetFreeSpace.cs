using UnityEngine;
using UnityEngine.InputSystem;
namespace OneMoreTime {
public sealed class AssetFreeSpace:MonoBehaviour {
 public PlayerMotor2D player;public PlayerVisual visual;public Camera view;public Font font;
 public float flySpeed=24;public string[] sectionNames=new string[0];public Vector2[] sectionPositions=new Vector2[0];
 public Sprite[] sprites;public Texture2D[] textures;public string[] labels;public string[] inventory;
 readonly KeyboardPlayerInput input=new KeyboardPlayerInput();bool inventoryOpen;Vector2 inventoryScroll;string query="";bool flying=true;Vector2 home=new Vector2(0,0);
 void Start(){player.Init();player.ResetAt(home);}
 void Update(){if(Keyboard.current==null)return;if(KeyBindings.WasPressed(GameAction.Pause)){SceneFlow.Load(0);return;}if(Keyboard.current.f1Key.wasPressedThisFrame)inventoryOpen=!inventoryOpen;if(inventoryOpen){input.ClearActions();return;}if(Keyboard.current.tabKey.wasPressedThisFrame){flying=!flying;player.ResetAt(player.Position);input.Clear();}
  if(KeyBindings.WasPressed(GameAction.Pause)){SceneFlow.Load(0);return;}input.Poll();}
 void FixedUpdate(){if(inventoryOpen)return;var command=input.Consume();if(flying){var direction=new Vector2((KeyBindings.IsHeld(GameAction.MoveRight)?1:0)-(KeyBindings.IsHeld(GameAction.MoveLeft)?1:0),(KeyBindings.IsHeld(GameAction.MoveUp)?1:0)-(KeyBindings.IsHeld(GameAction.MoveDown)?1:0));player.ResetAt(player.Position+Vector2.ClampMagnitude(direction,1)*flySpeed*Time.fixedDeltaTime);}else player.Step(command,Time.fixedDeltaTime);
  if(player.Position.y<-2000)player.ResetAt(home);visual.Pose(player.Position,player.Facing,player.VisualState,player.VisualFrame,Color.white);}
 void LateUpdate(){view.transform.position=new Vector3(player.Position.x+7,player.Position.y+3,-10);view.orthographicSize=7;}
 void OnGUI(){GameUI.Begin(font);GameUI.Panel(new Rect(0,0,960,100),GameUI.Ink);GameUI.Text(new Rect(15,8,930,25),"ASSET SPACE  |  "+(flying?"FLYING":"WALKING")+"  |  Tab: switch  |  F1: inventory  |  Esc: menu",18,GameUI.Gold);GameUI.Text(new Rect(15,35,930,22),"Move with your configured directions. Space jumps in walking mode.",14,GameUI.Cream);for(int i=0;i<sectionNames.Length;i++){if(GameUI.Button(new Rect(8+i*(944f/sectionNames.Length),65,944f/sectionNames.Length-6,28),sectionNames[i])){home=sectionPositions[i];player.ResetAt(home);input.Clear();}}if(inventoryOpen){GameUI.Shade();GUILayout.BeginArea(new Rect(70,80,820,420));GUILayout.Label("PROJECT ASSET INVENTORY - F1 to close");query=GUILayout.TextField(query);inventoryScroll=GUILayout.BeginScrollView(inventoryScroll);foreach(var item in inventory)if(string.IsNullOrEmpty(query)||item.IndexOf(query,System.StringComparison.OrdinalIgnoreCase)>=0)GUILayout.Label(item);GUILayout.EndScrollView();GUILayout.EndArea();}}
}
}
