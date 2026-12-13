using UnityEngine;
using System.Collections.Generic;
namespace OneMoreTime {
public sealed class ManorJourney : MonoBehaviour {
 public CaveRoom room;
 [System.Serializable] public struct Inscription {
  public Transform anchor;
  public string text;
  public int size;
 }
 public List<Inscription> inscriptions=new List<Inscription>();
 public void DrawInscriptions(){
  if(Event.current.type!=EventType.Repaint)return;
  var inverse=GUI.matrix.inverse;
  foreach(var label in inscriptions){
   if(!label.anchor.gameObject.activeInHierarchy)continue;
   var screen=room.view.WorldToScreenPoint(label.anchor.position);
   var pt=inverse.MultiplyPoint3x4(new Vector3(screen.x,Screen.height-screen.y,0));
   if(pt.y<30||pt.y>530||pt.x< -180||pt.x>1140)continue;
   var rect=new Rect(pt.x-180,pt.y-34,360,68);
   GameUI.Text(rect,label.text,label.size,GameUI.Cream,TextAnchor.MiddleCenter);
  }
 }
 [System.Serializable] public class Haunted {
  public Vector2 start,end;
  public Transform spirit;
  public SpriteRenderer deck;
 }
 public List<Haunted> haunted=new List<Haunted>();
 public List<CaveChandelier> red=new List<CaveChandelier>();
 public List<Transform> spirits=new List<Transform>();
 public List<ManorLift> lifts=new List<ManorLift>();
 public List<GameObject> stairs=new List<GameObject>(),green=new List<GameObject>();
 public List<SpriteRenderer> plates=new List<SpriteRenderer>();
 public List<GameObject> clues=new List<GameObject>();
 public GameObject gate,prize,guardian,exitBarrier;
 public Transform doorSpirit;
 public CaveChandelier nursery;
 public Transform[] weights;
 public struct State {
  public float time,repel,wave,shake,weight,lift,stairTime;
  public int entry,sequence,contact;
  public bool stairPressed,descending,counterweight,door,met,prize,delivered;
  public Vector2[] positions;
  public float[] reveals;
 }
 public State Current=>s;
 public string Status {
  get {
   if(N==3&&s.prize)return s.delivered?"已交付 GTA6":"已取得 GTA6";
   if(N==3&&s.stairTime>=0&&s.stairTime<4.41f)return "綠階消失  "+(4.41f-s.stairTime).ToString("0.0")+" s";
   if(N!=1&&s.repel>0)return "鬼魂退散  "+s.repel.ToString("0.0")+" s";
   return room.exploration.Cooldown>0?"閃光冷卻  "+room.exploration.Cooldown.ToString("0.0")+" s":"閃光就緒";
  }
 }
 State s;
 bool entrySolved,gallerySolved,foundGift,metGuardian;
 void KeepMilestones(){
  if(entrySolved)s.entry=3;
  if(gallerySolved)s.sequence=3;
  if(foundGift)s.prize=true;
  if(metGuardian)s.met=true;
 }
 Vector2 P=>room.player.Position;
 int N=>room.areaRoom;
 public bool CanExit=>N==1|| (N==2?s.door:s.delivered);
 public string Label=>N==1?(P.x<49?"10.1  斷梯書房":P.x<95?"10.2  水晶長廊":"10.3  垂霧廳"):N==2?(P.x<51?"11.1  附身之影":"11.2  提線劇場"):"12.1  守門人的畫廊";
 public string Hint {
  get {
   if(N==1){
    if(P.x<30&&P.y<5)return "樓梯斷了。從左邊的桌椅爬上書櫃，跳起按 [E] 留下踏板。";
    if(P.x<49)return "藍色吊燈可以踩，但會鬆脫。搖晃時立刻跳走。";
    return "按 [I] 驅散霧氣。避開碎水晶，在星光下用 [E] 補足高度。";
   }
   if(N==2){
    if(P.x<12)return "鬼魂會讓紅吊燈墜落。搖晃時離開正下方！";
    if(P.x<32)return "鬼魂附身時紅平台踩不到。靠近按 [I] 趕走它，再跳過去。";
    if(P.x<51&&s.counterweight)return "吊燈壓住了左邊！到右側搭上金色升降台。";
    if(P.x<51)return "第一座滑輪需要重物。引鬼魂搖落左側吊燈，再搭右側平台。";
    if(P.x<65)return "看準紅平台的位置按 [I]，鬼魂會放手幾秒。";
    if(P.x<82)return "錄下爬到左側吊燈的路，保存後到右側搭梯，再讓分身踩落吊燈。";
    if(P.x<101)return "驅散霧氣與鬼魂，快速跳過吊燈。下方的碎片不能踩。";
    return "別急著閃光。避開落燈，等鬼魂附上紅門，門就能穿過。";
   }
   if(s.entry<3)return "按 [I] 看畫中的數字，按順序踩三塊金板。已點亮 "+s.entry+" / 3";
   if(s.delivered)return "守門人收下了禮物。往右離開宅邸。";
   if(s.prize)return "帶著 GTA6 回到右上方，按 [X] 交給守門人。";
   if(s.sequence==3)return "紫門開了！回左下方的密室，按 [X] 取走 GTA6。";
   if(P.y>23&&P.x<19&&s.sequence==0)return "在這裡錄下踩金板的動作，再回左邊播放。綠階會依次消失。";
   if(P.y<23&&P.x<11)return "按 [I] 看大畫中的位置，找出三塊分散的踏板。";
   if(!s.met)return "穿過畫廊，去右上方找守門人。用 [I] 讀取隱藏的畫。";
   return "守門人想要 GTA6。用閃光尋找畫中順序，開啟左側紫門。已點亮 "+s.sequence+" / 3";
  }
 }
 public void ResetState(){
  Hit=false;s=new State{contact=-1,stairTime=-1,positions=new Vector2[haunted.Count],reveals=new float[clues.Count]};
  for(int i=0;i<haunted.Count;i++)s.positions[i]=haunted[i].start;
  KeepMilestones();Present(false);
 }
 public State Capture(){
  var result=s;
  result.positions=(Vector2[])s.positions.Clone();
  result.reveals=(float[])s.reveals.Clone();
  return result;
 }
 public void Restore(State value){
  Hit=false;s=value;
  s.positions=(Vector2[])value.positions.Clone();
  s.reveals=(float[])value.reveals.Clone();
  KeepMilestones();Present(false);
 }
 public void Flash(){
  s.repel=4.8f;
  foreach(var lamp in red)if(lamp.Triggered&&!lamp.Falling)lamp.Restore();
  for(int i=0;i<clues.Count;i++)
   if(Vector2.Distance(P,clues[i].transform.position)<10)s.reveals[i]=6;
  Present(false);
 }
 public void Interact(){
  if(N!=3||room.Recording)return;
  if(s.sequence==3&&!s.prize&&Vector2.Distance(P,prize.transform.position)<2.6f){
   foundGift=s.prize=true;room.Say("找到了 GTA6！帶回右上角的出口。");
  }else if(Vector2.Distance(P,guardian.transform.position)<3){
   metGuardian=s.met=true;
   if(s.prize){s.delivered=true;room.Say("守門人：終於等到了！祝你旅途順利。");}
   else room.Say("守門人：幫我找回 GTA6 吧。左邊的畫裡藏著密室的線索。");
  }
  Present(false);
 }
 public bool Hit {get;private set;}
 public void Tick(float dt){
  Hit=false;s.time+=dt;s.repel=Mathf.Max(0,s.repel-dt);
  for(int i=0;i<clues.Count;i++)s.reveals[i]=Mathf.Max(0,s.reveals[i]-dt);
  if(s.repel<=0)for(int i=0;i<haunted.Count;i++){
   var h=haunted[i];
   s.positions[i]=Vector2.Lerp(h.start,h.end,.5f-.5f*Mathf.Cos(s.time*1.6f));
  }
  if(N==2)Hall(dt);
  if(N==3)Gallery(dt);
  Present(true);
 }
 void Hall(float dt){
  int nearest=-1;float distance=7;
  for(int i=0;i<red.Count;i++){
   var lamp=red[i];Vector2 at=lamp.transform.position;
   if(lamp.Falling){
    if((i!=2||!s.counterweight)&&Mathf.Abs(P.x-at.x)<1.66f&&at.y>P.y-.1f&&at.y<P.y+1.95f)Hit=true;
    if(i==2&&at.y<=15)s.counterweight=true;
    continue;
   }
   float d=Vector2.Distance(P,at);
   if(!lamp.Triggered&&d<distance){nearest=i;distance=d;}
  }
  if(s.repel<=0&&nearest>=0&&s.wave<=0){red[nearest].Possess();s.wave=1.75f;}
  s.wave-=dt;
  if(s.repel>0){if(P.x<117.3f)s.door=false;}
  else if(P.x>100&&red.TrueForAll(l=>l.transform.position.x<100||l.Falling))s.door=true;
  bool onLeft=room.player.GroundCollider==lifts[0].GetComponent<BoxCollider2D>();
  s.shake=onLeft&&!s.counterweight?s.shake+dt:0;
  if(s.shake>0&&s.shake<=dt)room.Say("我的重量不夠。得讓上面的吊燈掉下來。");
  // Bring an empty lift back for a player who missed the first ascent.
  if(s.weight>=7&&P.x<49&&P.y<12)s.descending=true;
  if(s.weight<=0&&P.x>=44.5f)s.descending=false;
  s.weight=Mathf.MoveTowards(s.weight,s.counterweight&&!s.descending?7:0,dt*3);
  bool pressed=(P-new Vector2(68,23)).sqrMagnitude<2.8f;
  if(room.echo.Active&&(room.echo.Pose.position-new Vector2(68,23)).sqrMagnitude<2.8f)pressed=true;
  if(pressed)nursery.Possess();
  if(nursery.Falling&&nursery.transform.position.y<=21)s.lift=Mathf.MoveTowards(s.lift,7,dt*2.8f);
 }
 bool At(Vector2 pos,Vector2 plate)=>Mathf.Abs(pos.x-plate.x)<1.12f&&Mathf.Abs(pos.y-plate.y)<.38f;
 void Gallery(float dt){
  if(s.stairTime>=0)s.stairTime+=dt;
  int current=-1;
  for(int i=0;i<plates.Count;i++){
   var at=plates[i].transform.position;
   if(room.player.Grounded&&At(P,at))current=i;
  }
  if(current>=0&&current!=s.contact){
   if(current<3&&s.entry<3){
    s.entry=current==s.entry? s.entry+1:current==0?1:0;
    if(s.entry==3)room.Say("三幅畫亮了，紫色階梯已出現。");
   }
   if(current>=3&&current<6&&s.sequence<3){
    // The long return route must remain traversable even after a wrong guess.
    if(current==4)foreach(var lamp in room.exploration.chandeliers)lamp.Restore();
    s.sequence=current==s.sequence+3?s.sequence+1:current==3?1:0;
    room.Say(s.sequence==3?"遠處傳來紫門開啟的聲音。":"畫廊踏板 "+s.sequence+" / 3");
   }
  }
  s.contact=current;
  // A solved gallery is a permanent milestone for this visit, even on retry.
  if(!room.Recording){
   entrySolved|=s.entry==3;
   gallerySolved|=s.sequence==3;
  }
  bool pressed=current==6||room.echo.Active&&At(room.echo.Pose.position,plates[6].transform.position);
  if(pressed&&!s.stairPressed)s.stairTime=0;
  s.stairPressed=pressed;
  if(!s.met&&P.x>45&&P.y>36&&!room.Recording){
   metGuardian=s.met=true;room.Say("守門人：我等 GTA6 等了好久。幫我找來，我就替你開門！");
  }
 }
 void Present(bool carry){
  for(int i=0;i<haunted.Count;i++){
   var h=haunted[i];bool solid=s.repel>0;
   h.deck.transform.position=s.positions[i];
   h.deck.GetComponent<BoxCollider2D>().enabled=solid;
   h.deck.color=solid?GameUI.Mint:new Color(1,.21f,.24f,.55f);
   h.spirit.gameObject.SetActive(!solid);
   h.spirit.position=s.positions[i]+Vector2.up*(1+.17f*Mathf.Sin(4*s.time));
  }
  if(N==2){
   for(int i=0;i<red.Count;i++){
    spirits[i].gameObject.SetActive(red[i].Triggered&&!red[i].Falling&&s.repel<=0);
    spirits[i].position=red[i].transform.position+Vector3.up*(1+.22f*Mathf.Sin(4*s.time));
   }
   gate.GetComponent<BoxCollider2D>().enabled=!s.door;
   gate.GetComponent<SpriteRenderer>().color=new Color(1,.25f,.27f,s.door?.14f:1);
   doorSpirit.gameObject.SetActive(s.door);
   lifts[0].Place(-s.weight-.32f*Mathf.Sin(Mathf.Min(1,s.shake*1.6f)*Mathf.PI),carry);
   lifts[1].Place(s.weight,carry);
   lifts[2].Place(-s.lift,carry);
   lifts[3].Place(s.lift,carry);
   for(int i=0;i<2;i++){
    bool landed=i==0?s.counterweight:s.lift>0;
    weights[i].gameObject.SetActive(landed);
    if(landed){
     weights[i].position=lifts[2*i].transform.position+Vector3.up*.6f;
     (i==0?red[2]:nursery).lamp.gameObject.SetActive(false);
    }
   }
  }
  if(N!=3)return;
  for(int i=0;i<clues.Count;i++)clues[i].SetActive(s.reveals[i]>0);
  for(int i=0;i<plates.Count;i++)plates[i].color=(i<3?i<s.entry:i<6?i-3<s.sequence:s.stairTime>=0&&s.stairTime<4.41f)?GameUI.Mint:GameUI.Gold;
  foreach(var step in stairs)step.SetActive(s.entry==3);
  for(int i=0;i<green.Count;i++)green[i].SetActive(s.stairTime>=i*.42f&&s.stairTime<2.25f+i*.72f);
  gate.SetActive(s.sequence<3);
  prize.SetActive(!s.prize);
  exitBarrier.SetActive(!s.delivered);
  guardian.SetActive(!s.delivered);
 }
}
}
