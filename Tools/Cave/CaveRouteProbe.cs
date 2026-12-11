using System;
using System.Linq;
using System.IO;
using UnityEngine;
using OneMoreTime;
public static class CaveProbe {
 public static string Inspect(){
  var room=UnityEngine.Object.FindAnyObjectByType<CaveRoom>();room.AutoTick=false;room.SetPaused(false);room.Respawn();
  var nodes=room.transform.Cast<Transform>().Where(t=>t.name.StartsWith("Route ")).OrderBy(t=>int.Parse(t.name.Split(' ')[1])).ToArray();
  string report="Room "+room.roomNumber+"\n";
  for(int i=0;i<nodes.Length-1;i++){
   var a=nodes[i];var b=nodes[i+1];float topA=a.position.y+.2f,topB=b.position.y+.2f;bool mushroom=a.name.EndsWith("M"),ok=false;Vector2 best=Vector2.zero;float distance=1000;
   // Vary launch steering/jump timing. Each attempt uses real collisions and mechanism ticks.
   foreach(int wait in mushroom?new[]{0}:new[]{0,5,10,15,20,200}){
    room.Respawn();
    if(room.roomNumber>=3){foreach(var h in room.hazards.Where(h=>h.falling)){h.Tick(new Vector2(-999,-999),(Vector2)h.transform.position+Vector2.down*3,true,.02f);for(int k=0;k<180;k++)h.Tick(new Vector2(-999,-999),Vector2.zero,false,.02f);}}
    room.player.ResetAt(new Vector2(a.position.x,topA));room.Step(default,.02f);int deaths=room.Deaths;
    for(int t=0;t<170;t++){
     float dx=b.position.x-room.player.Position.x;var f=new InputFrame{held=true};
     if(!mushroom){f.move=Mathf.Abs(dx)>.18f?Mathf.Sign(dx):0;f.jump=t==wait;}
     room.Step(f,.02f);float d=Vector2.Distance(room.player.Position,new Vector2(b.position.x,topB));if(d<distance){distance=d;best=room.player.Position;}
     if(room.mushrooms.Any(m=>m.Bounces>0&&Mathf.Abs(m.transform.position.x-b.position.x)<.1f&&Mathf.Abs(m.transform.position.y-topB)<.1f)){ok=true;break;}
     if(room.Complete&&b.name.EndsWith("G")){ok=true;break;}
     if(room.Deaths!=deaths||room.DeathReview)break;
     if(Mathf.Abs(dx)<b.GetComponent<BoxCollider2D>().size.x*.5f+.15f&&room.player.Position.y>=topB-.08f&&room.player.Position.y<=topB+.45f&&(room.player.Velocity.y<=0||room.mushrooms.Any(m=>m.Bounces>0&&Mathf.Abs(m.transform.position.x-b.position.x)<.1f&&Mathf.Abs(m.transform.position.y-topB)<.1f))){ok=true;break;}
    }
    if(ok)break;
   }
   report+=i+" -> "+(i+1)+" "+a.name+" : "+(ok?"PASS":"FAIL")+" closest="+best+" distance="+distance.ToString("0.00")+"\n";
  }
  room.Respawn();File.WriteAllText("Artifacts/QA/ChapterTwo-20261121/route-room"+room.roomNumber+".txt",report);return report;
 }
}
