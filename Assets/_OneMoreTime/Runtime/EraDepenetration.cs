using System.Collections.Generic;
using UnityEngine;
namespace OneMoreTime {
// Find the nearest clear feet position after the new era's actual colliders are enabled.
public static class EraDepenetration {
 public static void Resolve(PlayerMotor2D player,Rect limits){
  Physics2D.SyncTransforms();Vector2 origin=player.Position;var size=new Vector2(player.tuning.width-.02f,player.tuning.height-.02f);
  var pending=new List<Vector2>{origin};var visited=new HashSet<Vector2Int>();
  for(int iteration=0;pending.Count>0&&iteration<256;iteration++){
   int nearest=0;for(int i=1;i<pending.Count;i++)if((pending[i]-origin).sqrMagnitude<(pending[nearest]-origin).sqrMagnitude)nearest=i;
   Vector2 feet=pending[nearest];pending.RemoveAt(nearest);if(!visited.Add(new Vector2Int(Mathf.RoundToInt(feet.x*100),Mathf.RoundToInt(feet.y*100))))continue;
   var hits=Physics2D.OverlapBoxAll(feet+Vector2.up*(player.tuning.height/2),size,0,player.worldMask);bool blocked=false;
   foreach(var hit in hits){
    if(hit.isTrigger||hit.transform==player.transform||hit.transform.IsChildOf(player.transform))continue;blocked=true;var b=hit.bounds;
    Add(new Vector2(b.min.x-player.tuning.width/2-.025f,feet.y));Add(new Vector2(b.max.x+player.tuning.width/2+.025f,feet.y));Add(new Vector2(feet.x,b.max.y+.025f));Add(new Vector2(feet.x,b.min.y-player.tuning.height-.025f));
   }
   if(blocked)continue;
   if((feet-origin).sqrMagnitude<.000001f)return;
   var state=player.CaptureRewind();state.position=feet;state.grounded=state.onEcho=false;state.ground=null;
   if(Mathf.Abs(feet.x-origin.x)>.001f)state.velocity.x=0;if(Mathf.Abs(feet.y-origin.y)>.001f)state.velocity.y=0;player.RestoreRewind(state);Physics2D.SyncTransforms();return;
  }
  void Add(Vector2 p){if(p.x<limits.xMin+player.tuning.width/2||p.x>limits.xMax-player.tuning.width/2||p.y<limits.yMin||p.y>limits.yMax+30)return;pending.Add(p);}
 }
}
}
