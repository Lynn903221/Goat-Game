using UnityEngine;
namespace GoatFiveLevels{
public sealed class FiveSpriteLoop:MonoBehaviour{public SpriteRenderer target;public Sprite[] frames;public float fps=6;public bool loop=true;public int Phase{get;private set;}float started;void OnEnable(){Restart();}public void Restart(){started=Time.time;Phase=0;}public void Sample(float seconds){if(target==null||frames==null||frames.Length==0)return;Phase=loop?Mathf.FloorToInt(seconds*fps)%frames.Length:Mathf.Clamp(Mathf.FloorToInt(seconds*fps),0,frames.Length-1);target.sprite=frames[Phase];}void Update(){Sample(loop?Time.time:Time.time-started);}}
}
