using UnityEngine;
namespace OneMoreTime {
// A room-local device unlocked by a freeze, not a second stored player memory.
public sealed class CaveResonance : MonoBehaviour {
 public Rect captureArea;
 public BoxCollider2D support;public SpriteRenderer graphic;
 public bool Latched{get;private set;}
 public void Init(){Latched=false;Present();}
 public bool TryLatch(MemorySnapshot memory){
  if(Latched||memory==null||memory.Kind!=MemoryKind.Freeze||!captureArea.Contains(memory.FreezePose.position))return false;
  Latched=true;Present();return true;
 }
 void Present(){support.enabled=Latched;graphic.color=Latched?new Color(.8f,1,1):new Color(.5f,.7f,.8f,.2f);}
}
}
