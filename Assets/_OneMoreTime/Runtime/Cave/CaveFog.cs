using UnityEngine;
namespace OneMoreTime {
public sealed class CaveFog : MonoBehaviour {
 public SpriteRenderer[] clouds;public Rect area;public float clearSeconds=6;
 public float Remaining{get;private set;}
 public bool Cleared=>Remaining>0;
 public bool Reveal(Vector2 at,float radius){var nearest=new Vector2(Mathf.Clamp(at.x,area.xMin,area.xMax),Mathf.Clamp(at.y,area.yMin,area.yMax));if(Vector2.Distance(nearest,at)>radius)return false;Remaining=clearSeconds;Present();return true;}
 public void Tick(float dt){Remaining=Mathf.Max(0,Remaining-dt);Present();}
 public void ResetState(){Remaining=0;Present();}
 void Present(){float a=Cleared?Mathf.Lerp(.82f,.018f,Mathf.Clamp01(Remaining/.8f)):.82f;foreach(var c in clouds)c.color=new Color(.70f,.76f,.79f,a);}
 public float CaptureRewind()=>Remaining;
 public void RestoreRewind(float value){Remaining=value;Present();}

}
}
