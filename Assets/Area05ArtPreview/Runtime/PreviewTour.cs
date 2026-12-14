using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.SceneManagement;using OneMoreTime;using GoatFiveLevels;
namespace Area05ArtPreview{
// Development presentation tool, injected only by the explicit preview session.
[DefaultExecutionOrder(-1000)]public sealed class PreviewTour:MonoBehaviour{
 public bool Browsing{get;private set;}public bool SimulationPaused{get;private set;}=true;public bool VisualsPlaying{get;private set;}=true;public bool GridVisible{get;private set;}public Rect RoomBounds=>room.roomBounds;public Camera View=>view;public float Zoom=>normalSize/view.orthographicSize;public bool ShowSections=true;
 public sealed class Point{public string label;public Vector2 position;public Point(string l,Vector2 p){label=l;position=p;}}
 public readonly List<Point> Points=new List<Point>();MainRoom room;Camera view;PreviewLibrary library;PreviewRoomStyle art;bool ready,lease,oldEnabled,oldAuto,oldPaused;Vector3 savedPosition;Quaternion savedRotation;Rect savedRect;float normalSize,savedSize;FiveSpriteLoop[] loops;bool[] loopEnabled;float visualClock;GameObject grid;Material gridMaterial;readonly List<LineRenderer> lines=new List<LineRenderer>();Vector2 scroll;bool restoring;bool oldBackground; ChapterOneRoom chapter;Room4AbilityTutorial tutorial;RewindPlaytest replay;bool chapterEnabled,tutorialEnabled,replayPaused;
 public void Configure(MainRoom target,PreviewLibrary data){oldBackground=Application.runInBackground;Application.runInBackground=true;room=target;chapter=room.GetComponent<ChapterOneRoom>();tutorial=room.GetComponent<Room4AbilityTutorial>();replay=room.GetComponent<RewindPlaytest>();view=room.view;library=data;art=room.GetComponent<PreviewRoomStyle>();normalSize=view.orthographicSize;savedPosition=view.transform.position;savedRotation=view.transform.rotation;savedRect=view.rect;loops=art.Overlay.GetComponentsInChildren<FiveSpriteLoop>(true);loopEnabled=loops.Select(l=>l.enabled).ToArray();foreach(var l in loops)l.enabled=false;visualClock=Time.time;Points.Add(new Point("起點",room.start));if(room.shutter!=null&&room.shutter.pickup!=null)Points.Add(new Point("定格拾取",room.shutter.pickup.position));if(room.checkpoints.Length==0)Points.Add(new Point("存檔點",room.checkpoint));else for(int i=0;i<room.checkpoints.Length;i++)Points.Add(new Point("存檔點 "+(i+1),room.checkpoints[i].transform.position));if(room.mechanisms!=null)for(int i=0;i<room.mechanisms.plates.Length;i++)Points.Add(new Point("機關 "+(i+1),room.mechanisms.plates[i].transform.position));if(chapter!=null)for(int i=0;i<chapter.plates.Length;i++)Points.Add(new Point("機關 "+(i+1),chapter.plates[i].transform.position));if(tutorial!=null&&tutorial.pickup!=null)Points.Add(new Point("錄影拾取／橋段",tutorial.pickup.position));Points.Add(new Point(room.lift!=null?"出口升降機":"出口",room.lift!=null?room.lift.dock:chapter!=null?chapter.exitArea.center:tutorial!=null?new Vector2(tutorial.exitX,5):new Vector2(room.exitX,room.exitFloor)));if(Slot==0){Mark("濾鏡",20,-6);Mark("木橋",33,0);Mark("櫻樹",61,3);Mark("風口",74,10);}
 else if(Slot==1){Mark("冰河",16,0);Mark("水壩",62,5);Mark("霧區",103,11);}
 else{Mark("冰壁",21,6);Mark("蘑菇",40,4);Mark("升降台",83,28);Mark("瀑布閥",62,42);Mark("尖刺",62,76);Mark("櫻樹谷",89,88);Mark("頂層風口",106,106);}
 ready=true;EnterBrowse();JumpTo(0);}
 float MaximumSize=>Mathf.Max(32,Mathf.Max(RoomBounds.height+4,(RoomBounds.width+4)/Mathf.Max(.1f,view.aspect)));
 void Acquire(){if(lease)return;chapterEnabled=chapter!=null&&chapter.enabled;tutorialEnabled=tutorial!=null&&tutorial.enabled;replayPaused=replay!=null&&replay.Paused;if(chapter!=null)chapter.enabled=false;if(tutorial!=null)tutorial.enabled=false;if(replay!=null)replay.SetPaused(true);oldEnabled=room.enabled;oldAuto=room.AutoTick;oldPaused=room.Paused;savedPosition=view.transform.position;savedRotation=view.transform.rotation;savedRect=view.rect;savedSize=view.orthographicSize;view.rect=new Rect(0,0,1,1);view.ResetAspect();normalSize=10f/Mathf.Max(.1f,view.aspect);view.orthographicSize=normalSize;room.SetPaused(true);room.AutoTick=false;room.enabled=false;lease=true;}
 int Slot=>System.Array.FindIndex(library.rooms,r=>r.sceneName==room.gameObject.scene.name);
 void Mark(string label,float x,float y)=>Points.Add(new Point(label,new Vector2(x,y)));
 bool? previousEra;
 // Preview only: show the actual era groups while paused, without granting the lens or moving the goat.
 public void Swap(){
  if(!Browsing||!SimulationPaused||!chapter)return;
  if(!previousEra.HasValue)previousEra=chapter.Past;
  ShowEra(!chapter.Past);
 }
 void ShowEra(bool past){
  typeof(ChapterOneRoom).GetProperty("Past").SetValue(chapter,past);
  chapter.ApplyEra();
 }
 void ResetEra(){if(previousEra.HasValue&&chapter)ShowEra(previousEra.Value);previousEra=null;}
 void Release(){ResetEra();if(!lease||room==null)return;room.SetPaused(oldPaused);if(replay!=null)replay.SetPaused(replayPaused);if(chapter!=null)chapter.enabled=chapterEnabled;if(tutorial!=null)tutorial.enabled=tutorialEnabled;room.AutoTick=oldAuto;room.enabled=oldEnabled;lease=false;KeyBindings.SuppressUntilRelease();}
 public void EnterBrowse(){if(!ready)return;Acquire();Browsing=true;SimulationPaused=true;room.SetPaused(true);}
 public void ReturnToPlayer(){if(!ready)return;Browsing=false;SimulationPaused=false;Release();view.transform.SetPositionAndRotation(savedPosition,savedRotation);view.orthographicSize=savedSize;view.rect=savedRect;if(chapter!=null)chapter.SendMessage("LateUpdate");else if(tutorial!=null)tutorial.SendMessage("LateUpdate");else if(room.enabled)room.SendMessage("LateUpdate");UpdateGrid();}
 public void SetSimulationPaused(bool value){ResetEra();if(!ready)return;SimulationPaused=value;if(Browsing||value){Acquire();room.SetPaused(value);if(replay!=null)replay.SetPaused(value);}else Release();}
 public void SetVisualPlaying(bool value){VisualsPlaying=value;}
 public void StepVisual(){VisualsPlaying=false;float fps=loops.Length>0?loops.Max(l=>l.fps):12;visualClock+=1/Mathf.Max(1,fps);SampleVisuals();}
 public void ResetZoom(){if(!Browsing)EnterBrowse();view.orthographicSize=normalSize;UpdateGrid();}
 public void Overview(){if(!Browsing)EnterBrowse();Rect r=RoomBounds;view.orthographicSize=Mathf.Clamp(Mathf.Max((r.height+2)/2,(r.width+2)/(2*Mathf.Max(.1f,view.aspect))),1,MaximumSize);view.transform.position=new Vector3(r.center.x,r.center.y,savedPosition.z);UpdateGrid();}
 public void JumpTo(int index){if(index<0||index>=Points.Count)return;if(!Browsing)EnterBrowse();view.orthographicSize=normalSize;MoveCameraTo(Points[index].position+Vector2.up*1.5f);}
 public void MoveCameraTo(Vector2 position){Rect r=RoomBounds;view.transform.position=new Vector3(Mathf.Clamp(position.x,r.xMin-5,r.xMax+5),Mathf.Clamp(position.y,r.yMin-5,r.yMax+5),savedPosition.z);UpdateGrid();}
 public void Pan(Vector2 delta){MoveCameraTo((Vector2)view.transform.position+delta);}
 public void ZoomBy(float wheel){if(!Browsing)return;view.orthographicSize=Mathf.Clamp(view.orthographicSize*Mathf.Exp(-wheel*.0015f),1,MaximumSize);UpdateGrid();}
 public void DragPixels(Vector2 delta){if(!Browsing)return;Pan(-delta*(2*view.orthographicSize/Mathf.Max(1,view.pixelHeight)));}
 public void SetGrid(bool visible){GridVisible=visible;UpdateGrid();}
 public void SelectRoom(int index){if(!ready||index<0||index>=library.rooms.Length)return;ResetEra();KeyBindings.SuppressUntilRelease();SceneManager.LoadScene(library.rooms[index].sceneName);}
 float Scale=>Mathf.Min(1.6f,Mathf.Max(.1f,Screen.width/900f));
 bool OverUI(Vector2 p){var gui=new Vector2(p.x,Screen.height-p.y)/Scale;return gui.y<84||(ShowSections&&Browsing&&gui.x<220);}
 void Update(){if(!ready)return;var k=Keyboard.current;if(k!=null&&k.f6Key.wasPressedThisFrame){if(Browsing)ReturnToPlayer();else EnterBrowse();}if(!Browsing)return;if(k!=null){if(k.pageDownKey.wasPressedThisFrame){SelectRoom((Slot+1)%3);return;}if(k.pageUpKey.wasPressedThisFrame){SelectRoom((Slot+2)%3);return;}if(k.tKey.wasPressedThisFrame)Swap();if(k.homeKey.wasPressedThisFrame)Overview();if(k.endKey.wasPressedThisFrame){ReturnToPlayer();return;}if(k.gKey.wasPressedThisFrame)SetGrid(!GridVisible);if(k.digit0Key.wasPressedThisFrame)ResetZoom();Vector2 axis=new Vector2((k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0),(k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0));float speed=8*Mathf.Max(1,view.orthographicSize/normalSize)*(k.leftShiftKey.isPressed||k.rightShiftKey.isPressed?4:1);if(axis.sqrMagnitude>0)Pan(Vector2.ClampMagnitude(axis,1)*speed*Mathf.Min(Time.unscaledDeltaTime,.1f));}var m=Mouse.current;if(m!=null&&!OverUI(m.position.ReadValue())){if(m.middleButton.isPressed)DragPixels(m.delta.ReadValue());float wheel=m.scroll.ReadValue().y;if(Mathf.Abs(wheel)>.01f)ZoomBy(wheel);}}
 void FixedUpdate(){if(ready&&lease&&!SimulationPaused){if(chapter!=null)chapter.Step(default,false);else if(tutorial!=null)tutorial.Step(default,false,Time.fixedDeltaTime);else room.Step(default,Time.fixedDeltaTime);}}
 void SampleVisuals(){art.Sample(visualClock);foreach(var l in loops)if(l!=null)l.Sample(visualClock);}
 void LateUpdate(){if(!ready)return;if(VisualsPlaying)visualClock+=Time.unscaledDeltaTime;SampleVisuals();if(Browsing)UpdateGrid();}
 void UpdateGrid(){if(!ready)return;if(!GridVisible){if(grid!=null)grid.SetActive(false);return;}if(grid==null){grid=new GameObject("Runtime1u tour grid (never saved)");grid.transform.SetParent(transform,false);gridMaterial=new Material(Shader.Find("Sprites/Default"));gridMaterial.hideFlags=HideFlags.DontSave;}grid.SetActive(true);float halfY=view.orthographicSize,halfX=halfY*view.aspect;var c=view.transform.position;int x0=Mathf.CeilToInt(Mathf.Max(RoomBounds.xMin,c.x-halfX)),x1=Mathf.FloorToInt(Mathf.Min(RoomBounds.xMax,c.x+halfX)),y0=Mathf.CeilToInt(Mathf.Max(RoomBounds.yMin,c.y-halfY)),y1=Mathf.FloorToInt(Mathf.Min(RoomBounds.yMax,c.y+halfY));int count=0;for(int x=x0;x<=x1;x++)GridLine(count++,new Vector3(x,Mathf.Max(RoomBounds.yMin,c.y-halfY),0),new Vector3(x,Mathf.Min(RoomBounds.yMax,c.y+halfY),0));for(int y=y0;y<=y1;y++)GridLine(count++,new Vector3(Mathf.Max(RoomBounds.xMin,c.x-halfX),y,0),new Vector3(Mathf.Min(RoomBounds.xMax,c.x+halfX),y,0));for(int i=count;i<lines.Count;i++)lines[i].enabled=false;}
 void GridLine(int index,Vector3 a,Vector3 b){if(index>=600)return;while(lines.Count<=index){var g=new GameObject("1u grid line");g.transform.SetParent(grid.transform,false);var l=g.AddComponent<LineRenderer>();l.sharedMaterial=gridMaterial;l.useWorldSpace=true;l.positionCount=2;l.sortingOrder=1500;l.startColor=l.endColor=new Color(1,1,1,.2f);lines.Add(l);}var line=lines[index];line.enabled=true;line.startWidth=line.endWidth=2*view.orthographicSize/Mathf.Max(1,view.pixelHeight)*.65f;line.SetPosition(0,a);line.SetPosition(1,b);}
 void OnGUI(){
 if(!ready)return;
 var matrix=GUI.matrix;var font=GUI.skin.font;var depth=GUI.depth;var enabled=GUI.enabled;var color=GUI.color;
 try{
 GUI.matrix=Matrix4x4.Scale(new Vector3(Scale,Scale,1));GUI.depth=-1500;GUI.color=Color.white;GUI.enabled=true;
 if(library.font)GUI.skin.font=library.font;
 GUI.Box(new Rect(6,5,884,72),"");
 GUI.Label(new Rect(13,9,112,28),"雪原 5-"+(Slot+1));
 for(int i=0;i<3;i++)if(GUI.Button(new Rect(113+i*80,10,77,26),new[]{"5-1 櫻樹","5-2 水壩","5-3 攀登"}[i])&&Slot!=i){SelectRoom(i);return;}
 if(GUI.Button(new Rect(355,10,110,26),Browsing?"回玩家 F6":"巡覽 F6")){if(Browsing)ReturnToPlayer();else EnterBrowse();}
 if(GUI.Button(new Rect(468,10,106,26),art.ShowingNew?"看原版 F8":"看新版 F8"))art.SetArt(!art.ShowingNew);
 GUI.Label(new Rect(583,10,302,28),$"PgUp / PgDn    X {view.transform.position.x:F1}   Y {view.transform.position.y:F1}   {Zoom:F2}x");
 if(!Browsing)return;
 float x=12;
 void Button(string text,Action act){if(GUI.Button(new Rect(x,42,106,26),text))act();x+=109;}
 Button("整房 Home",Overview);Button("格線 G",()=>SetGrid(!GridVisible));Button("區段",()=>ShowSections=!ShowSections);
 Button(SimulationPaused?"啟動模擬":"暫停模擬",()=>SetSimulationPaused(!SimulationPaused));
 Button(VisualsPlaying?"暫停飄落":"播放飄落",()=>SetVisualPlaying(!VisualsPlaying));Button("逐格",StepVisual);
 Button("原倍率 0",ResetZoom);GUI.enabled=SimulationPaused;Button(chapter.Past?"往雪原 T":"往櫻林 T",Swap);GUI.enabled=true;
 if(ShowSections){
 float h=Mathf.Max(65,Screen.height/Scale-98);
 GUI.Box(new Rect(8,82,202,h),"WASD / Shift / 滾輪");
 scroll=GUI.BeginScrollView(new Rect(12,108,194,h-28),scroll,new Rect(0,0,169,Points.Count*30));
 for(int j=0;j<Points.Count;j++)if(GUI.Button(new Rect(0,j*30,169,27),Points[j].label))JumpTo(j);
 GUI.EndScrollView();}
 }finally{GUI.matrix=matrix;GUI.skin.font=font;GUI.depth=depth;GUI.enabled=enabled;GUI.color=color;}
 }
 void Restore(){if(!ready||restoring)return;restoring=true;Application.runInBackground=oldBackground;Release();if(view!=null){view.transform.SetPositionAndRotation(savedPosition,savedRotation);view.orthographicSize=savedSize;view.rect=savedRect;}for(int i=0;i<loops.Length;i++)if(loops[i]!=null)loops[i].enabled=loopEnabled[i];if(grid!=null)Destroy(grid);if(gridMaterial!=null)Destroy(gridMaterial);ready=false;}
 void OnDisable(){Restore();}void OnDestroy(){Restore();}
}
}
