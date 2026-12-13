using UnityEngine;
namespace OneMoreTime {
public sealed class ManorLift : MonoBehaviour, IPlayerCarrier {
 public Vector2 home;
 public LineRenderer cable;
 public Vector2 CarryDelta {get; private set;}
 public void Place(float offset,bool carry) {
  Vector2 next=home+Vector2.up*offset;
  CarryDelta=carry?next-(Vector2)transform.position:Vector2.zero;
  transform.position=next;
  cable.SetPosition(1,next);
 }
}
}
