using UnityEngine;using OneMoreTime;
namespace Area03ArtPreview{
// Read-only adapter: all collision, timers, signals and history remain owned by CaveRoom.
[DefaultExecutionOrder(950)]public sealed class CaveSkin:MonoBehaviour{
 public enum Kind{Surface,Mushroom,Crumble,Hazard,Plate,Gate,JourneyPlate,Gem,Socket,SocketGem,Decoration}
 public Kind kind;public string targetPath,graphicPath,sourceLabel;public Transform source;public SpriteRenderer original;public SpriteRenderer[] targets;public Sprite[] frames;public bool copyTint,copyScale,alwaysActive,followSolid;public float fps;public float visualClock;public bool visualPlaying=true;Vector3 restScale,followOffset,authoredScale;Color[] baseColors;Vector3[] basePositions;CaveRoom room;CaveMushroom mushroom;CaveCrumble crumble;CaveHazard hazard;PressurePlate plate;Collider2D solid;
 public void Bind(CaveRoom owner){room=owner;source=CaveArtPath.Resolve(room.transform,targetPath);if(source==null)throw new System.InvalidOperationException("Missing art source "+targetPath);original=string.IsNullOrEmpty(graphicPath)?source.GetComponent<SpriteRenderer>():CaveArtPath.Resolve(room.transform,graphicPath)?.GetComponent<SpriteRenderer>();mushroom=source.GetComponent<CaveMushroom>();crumble=source.GetComponent<CaveCrumble>();hazard=source.GetComponent<CaveHazard>();plate=source.GetComponent<PressurePlate>();solid=source.GetComponent<Collider2D>();restScale=source.lossyScale;followOffset=transform.position-source.position;authoredScale=transform.localScale;baseColors=System.Array.ConvertAll(targets,r=>r.color);basePositions=System.Array.ConvertAll(targets,r=>r.transform.localPosition);Present();}
 public void Sample(float clock){visualClock=clock;Present();}
 public void Present(){if(room==null||source==null)return;transform.position=source.position+followOffset;bool visible=alwaysActive||source.gameObject.activeInHierarchy;
 if(copyScale){var s=source.lossyScale;transform.localScale=Vector3.Scale(authoredScale,new Vector3(s.x/Mathf.Max(.0001f,restScale.x),s.y/Mathf.Max(.0001f,restScale.y),1));}
 int state=0;Color tint=Color.white;
 if(kind==Kind.Mushroom&&mushroom!=null){var v=mushroom.CaptureRewind();state=v.pulse>.19f?1:v.pulse>0?2:0;}
 if(kind==Kind.Crumble&&crumble!=null){state=crumble.Collapsed?2:crumble.Remaining>=0?1:0;tint=crumble.Collapsed?new Color(1,1,1,.32f):Color.white;}
 if(kind==Kind.Hazard&&hazard!=null){state=hazard.Spent?2:hazard.Warning>=0?1:0;visible&=!hazard.Spent;}
 if(kind==Kind.Plate&&plate!=null)state=plate.Pressed?2:0;
 if(kind==Kind.Gem&&room.areaRoom==1&&source==room.journey.gem.transform&&room.journey.carriedGem.activeInHierarchy)visible=false;
 if(kind==Kind.Gem&&frames!=null&&frames.Length==4)state=(room.journey.Charged?2:0)+Mathf.FloorToInt(visualClock*1.5f)%2;
 if(kind==Kind.JourneyPlate)state=room.journey.Pressed?2:0;if(kind==Kind.Socket)state=room.journey.Returned?1:0;if(kind==Kind.SocketGem)visible&=room.journey.Returned;
 if(kind==Kind.Gate&&solid!=null)visible&=solid.enabled;
 if(followSolid&&solid!=null)visible&=solid.enabled;
 if(copyTint&&original!=null)tint=original.color;
 if(kind==Kind.Surface&&original!=null&&original.color.a<.5f){visible&=solid==null||solid.enabled;}

 if(fps>0&&frames!=null&&frames.Length>0)state=Mathf.FloorToInt(visualClock*fps)%frames.Length;
 for(int index=0;index<targets.Length;index++){var r=targets[index];if(r==null)continue;if(basePositions!=null)r.transform.localPosition=basePositions[index]+(kind==Kind.Crumble&&crumble!=null&&crumble.Collapsed?Vector3.down*.25f:Vector3.zero);r.enabled=visible;if(frames!=null&&frames.Length>0)r.sprite=frames[Mathf.Clamp(state,0,frames.Length-1)];r.color=(baseColors!=null?baseColors[index]:Color.white)*tint;}
 }
 void LateUpdate(){if(visualPlaying)visualClock+=Time.unscaledDeltaTime;Present();}
}}
