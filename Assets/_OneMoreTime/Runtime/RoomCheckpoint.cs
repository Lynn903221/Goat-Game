using UnityEngine;
namespace OneMoreTime {
public sealed class RoomCheckpoint:MonoBehaviour {
 public StoneCheckpointVisual stoneVisual;
 public SpriteRenderer[] eyes=new SpriteRenderer[0];public bool Saved{get;private set;}
 // Both positions are measured at the feet. Allow only sub-pixel contact rounding.
 public static bool InReach(Vector2 feet,Vector2 basePoint,float radius){
  return feet.y+.001f>=basePoint.y && (feet-basePoint).sqrMagnitude<radius*radius;
 }
 public void Save(){Saved=true;stoneVisual?.Activate();foreach(var eye in eyes)if(eye!=null)eye.color=new Color(.25f,1,.35f);}
}
}
