using System;
using System.Linq;
using System.IO;
using UnityEngine;
using OneMoreTime;
public static class CaveFullRoute {
 static CaveRoom room;static int steps;static string log;
 static void Step(InputFrame input=default){Vector2 previous=room.player.Position;int deaths=room.Deaths;room.Step(input,.02f);steps++;if(room.Deaths!=deaths||room.DeathReview)throw new Exception("Died from "+previous+"; respawn "+room.player.Position+" after "+steps+" steps");}
 static void Go(string name){
  var target=room.transform.Find(name);if(target==null)throw new Exception("Missing "+name);var solid=target.GetComponent<BoxCollider2D>();float y=target.position.y+.2f;
  var mushroom=room.mushrooms.FirstOrDefault(m=>Mathf.Abs(m.transform.position.x-target.position.x)<.1f&&Mathf.Abs(m.transform.position.y-y)<.1f);int before=mushroom!=null?mushroom.Bounces:0;
  for(int i=0;i<230;i++){
   if(room.Complete)return;
   if(mushroom!=null&&mushroom.Bounces>before){log+=name+" launched at "+(steps*.02f).ToString("0.00")+"s\n";return;}
   if(mushroom==null&&room.player.Grounded&&room.player.GroundCollider==solid){log+=name+" landed at "+(steps*.02f).ToString("0.00")+"s\n";return;}
   float dx=target.position.x-room.player.Position.x;var f=new InputFrame{held=true};
   if(!room.player.CaptureRewind().mushroomFlight){
    f.move=Mathf.Abs(dx)>.2f?Mathf.Sign(dx):0;
    if(room.player.Grounded&&room.player.GroundCollider!=null){var ground=room.player.GroundCollider.bounds;float edge=f.move<0?ground.min.x:ground.max.x;float targetEdge=f.move<0?solid.bounds.max.x:solid.bounds.min.x;
     bool gap=f.move<0?targetEdge<edge-.05f:targetEdge>edge+.05f;bool high=y>room.player.Position.y+.1f;
     if(!high&&Physics2D.Raycast(new Vector2(edge+f.move*.35f,room.player.Position.y+.2f),Vector2.down,.45f,room.player.worldMask).collider!=null)gap=false;
     if((gap||high)&&Mathf.Abs(edge-room.player.Position.x)<.55f)f.jump=true;
    }
   }
   Step(f);
  }
  throw new Exception("Could not reach "+name+" from "+room.player.Position+" ground="+room.player.GroundCollider);
 }
 static void Node(int index){Go(room.transform.Cast<Transform>().First(t=>t.name.StartsWith("Route "+index+" ")).name);}
 static void FreezeClimb(int source,int target){
  if(room.Memory!=null){Step(new InputFrame{freeze=true});for(int k=1;k<=source;k++){var n=room.transform.Cast<Transform>().First(t=>t.name.StartsWith("Route "+k+" "));if(n.position.x>=room.RespawnPoint.x-.1f&&n.position.y>=room.RespawnPoint.y-.1f)Go(n.name);}}
  var at=room.player.Position;Step(new InputFrame{jump=true,held=true});for(int k=0;k<6;k++)Step(new InputFrame{held=true});Step(new InputFrame{freeze=true,held=true});
  int origin=room.transform.Cast<Transform>().Where(t=>t.name.StartsWith("Route ")&&Vector2.Distance((Vector2)t.position+Vector2.up*.2f,room.RespawnPoint)<.1f).Select(t=>int.Parse(t.name.Split(' ')[1])).DefaultIfEmpty(0).First();
  for(int k=origin+1;k<=source;k++)Node(k);
  Step(new InputFrame{jump=true,held=true});for(int k=0;k<65;k++)Step(new InputFrame{held=true});if(!room.player.OnEcho)throw new Exception("Missed frozen back");
  Step(new InputFrame{jump=true,held=true});Node(target);
 }
 public static string Run(){
  room=UnityEngine.Object.FindAnyObjectByType<CaveRoom>();if(room==null)throw new Exception("Open Cave room in Play first");room.AutoTick=false;room.SetPaused(false);room.Respawn();steps=0;log="Continuous from spawn; no pose seed, hazard clearing or checkpoint edits.\n";
  try{if(Vector2.Distance(room.RespawnPoint,room.spawn)>.1f)throw new Exception("Reload the scene: this audit must begin at spawn");if(room.roomNumber==4){Fourth();File.WriteAllText("Artifacts/QA/ChapterTwoFlow-20261121/full-room4.txt",log);return log;}if(room.roomNumber==5){Fifth();File.WriteAllText("Artifacts/QA/ChapterTwoFlow-20261121/full-room5.txt",log);return log;}Step();var nodes=room.transform.Cast<Transform>().Where(t=>t.name.StartsWith("Route ")).ToArray();
   for(int i=1;i<nodes.Length;i++){if(room.roomNumber==1&&i==9)FreezeClimb(8,9);else if(room.roomNumber==1&&i==12)FreezeClimb(11,12);else Node(i);if(room.roomNumber==3&&(i==8||i==11||i==14)){var t=room.transform.Cast<Transform>().First(x=>x.name.StartsWith("Route "+i+" "));for(int k=0;k<80&&Mathf.Abs(room.player.Position.x-t.position.x)>.15f;k++)Step(new InputFrame{move=Mathf.Sign(t.position.x-room.player.Position.x),held=true});for(int k=0;k<110;k++)Step();log+="Waited on safe ledge for falling stone\n";}}
   for(int i=0;i<150&&!room.Complete;i++)Step(new InputFrame{move=Mathf.Abs(room.goal.center.x-room.player.Position.x)>.1f?Mathf.Sign(room.goal.center.x-room.player.Position.x):0,held=true});if(!room.Complete)throw new Exception("Goal did not complete");
   log+="PASS complete="+room.Complete+"; simulated="+(steps*.02f).ToString("0.00")+"s\n";
  }catch(Exception e){log+="FAIL: "+e.Message+"; simulated="+(steps*.02f).ToString("0.00")+"s\n";}
  File.WriteAllText("Artifacts/QA/ChapterTwoFlow-20261121/full-room"+room.roomNumber+".txt",log);return log;
 }
 static void RightPreparation(){foreach(int index in new[]{16,17,18,19,20,21}){var node=room.transform.Cast<Transform>().First(t=>t.name.StartsWith("Route "+index+" "));Go(node.name);}}
 static string Fourth(){
  room=UnityEngine.Object.FindAnyObjectByType<CaveRoom>();if(room==null||room.roomNumber!=4)throw new Exception("Load Room 4 in Play Mode first");room.AutoTick=false;room.SetPaused(false);steps=0;log="Room 4 continuous from spawn, no seed or cleared hazards.\n";
  Step();for(int index=1;index<=13;index++)Node(index);Go("Route 14 M");Go("Route 15 W");Step(new InputFrame{freeze=true,held=true});if(!room.resonance.Latched)throw new Exception("Resonance not latched");Step(new InputFrame{freeze=true});Step(new InputFrame{trace=true});
  Go("Route 14 M");Go("Resonant crystal support");Go("Route 16 R");for(int i=0;i<65;i++)Step();Step(new InputFrame{jump=true,held=true});for(int i=0;i<65;i++)Step(new InputFrame{held=true});float duration=room.Recorder.Duration;Step(new InputFrame{trace=true});if(room.Memory==null)throw new Exception("Recording not saved");
  Go("Route 14 M");Go("Resonant crystal support");Go("Route 16 R");Step(new InputFrame{trace=true});
  for(int i=0;i<400;i++){var pose=room.echo.Pose;if(room.echo.Active&&pose.grounded&&Mathf.Abs(pose.position.x-room.player.Position.x)<.8f&&Mathf.Abs(pose.position.y-47)<.1f)break;Step(new InputFrame{held=true});}
  Step(new InputFrame{jump=true,held=true});bool carried=false;for(int i=0;i<130;i++){Step(new InputFrame{held=true});if(room.player.OnEcho&&room.player.Position.y>=50.7f){carried=true;break;}}
  if(!carried)throw new Exception("Did not ride recorded jump");Step(new InputFrame{jump=true,held=true,move=1});Go("Route 17 K");
  foreach(int index in new[]{18,19,20,21,22,23,24,25,26,27,28}){var node=room.transform.Cast<Transform>().First(t=>t.name.StartsWith("Route "+index+" "));Go(node.name);}
  if(!room.Complete)throw new Exception("Room 4 not complete");log+="PASS: single memory resonance → recorded climb → rider jump → descent; recording="+duration.ToString("0.00")+"s; simulated="+(steps*.02f).ToString("0.00")+"s\n";File.WriteAllText("Artifacts/QA/ChapterTwoFlow-20261121/room4-route.txt",log);return log;
 }
 static string Fifth(){
  room=UnityEngine.Object.FindAnyObjectByType<CaveRoom>();if(room==null||room.roomNumber!=5)throw new Exception("Load Room 5 in Play Mode first");room.AutoTick=false;room.SetPaused(false);steps=0;log="Room 5 continuous from spawn, no seed or cleared hazards.\n";

  Step();for(int index=1;index<=15;index++)Node(index);RightPreparation();
  Step(new InputFrame{jump=true,held=true});for(int i=0;i<5;i++)Step(new InputFrame{held=true});Step(new InputFrame{freeze=true,held=true});if(!room.resonance.Latched)throw new Exception("Resonance did not latch");
  Step(new InputFrame{freeze=true});if(room.Memory!=null)throw new Exception("Freeze not cleared");Step(new InputFrame{trace=true});
  foreach(int index in new[]{0,1,2,3,4})Go("Replay branch "+index);
  for(int i=0;i<50&&Mathf.Abs(room.player.Position.x-64)>.15f;i++)Step(new InputFrame{move=Mathf.Sign(64-room.player.Position.x)});
  for(int i=0;i<90;i++)Step();float duration=room.Recorder.Duration;Step(new InputFrame{trace=true});if(room.Memory==null||room.Memory.Kind!=MemoryKind.Trace)throw new Exception("Failed to save branch recording");log+="Recorded left route and wait: "+duration.ToString("0.00")+"s\n";
  Step(new InputFrame{trace=true});RightPreparation();
  // Jump onto the activated world support, then take the final upper route.
  Step(new InputFrame{jump=true,held=true});for(int i=0;i<65;i++)Step(new InputFrame{held=true});
  Go("Route 22 R");Go("Route 23 G");for(int i=0;i<15&&!room.Complete;i++)Step();if(!room.Complete)throw new Exception("Final gate/goal not completed");
  log+="PASS: completed via replay-controlled gate; remaining="+room.timedGate.Remaining.ToString("0.00")+"s; simulated="+(steps*.02f).ToString("0.00")+"s\n";File.WriteAllText("Artifacts/QA/ChapterTwoFlow-20261121/finale-route.txt",log);return log;
 }
}
