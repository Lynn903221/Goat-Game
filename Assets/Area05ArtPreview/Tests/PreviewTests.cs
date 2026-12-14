#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEditor.SceneManagement;
using OneMoreTime;
namespace Area05ArtPreview.Tests{
public class PreviewTests{
 PreviewTour Tour=>Object.FindFirstObjectByType<PreviewTour>();
 IEnumerator Boot(){
  PreviewSession.End();
  EditorSceneManager.LoadSceneInPlayMode("Assets/Area05ArtPreview/Area05_ArtPreview.unity",new LoadSceneParameters(LoadSceneMode.Single));
  yield return null;yield return null;
 }
 static string Geometry(MainRoom r)=>string.Join("|",r.GetComponentsInChildren<Collider2D>(true).Select(c=>c.enabled+":"+c.bounds.ToString("F4")));
 [Test]public void MixedRockEdgesAndRepeat(){
  for(int era=0;era<24;era++){
   var a=Strata.Layout(era);var b=Strata.Layout(era);
   Assert.AreEqual(8,a.Cast<int>().Distinct().Count());
   for(int x=0;x<32;x++)for(int y=0;y<32;y++){
    Assert.AreEqual(a[x,y],b[x,y]);
    Assert.AreNotEqual(a[x,y],a[(x+1)%32,y]);
    Assert.AreNotEqual(a[x,y],a[x,(y+1)%32]);
   }
  }
 }
 [UnityTest]public IEnumerator RepeatedSurfacesPreserveRendererBounds(){
  yield return Boot();
  for(int i=0;i<3;i++){
   if(i!=0){Tour.SelectRoom(i);yield return null;yield return null;}
   var art=Tour.GetComponent<PreviewRoomStyle>();
   var mixed=art.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.sprite&&r.sprite.name.StartsWith("Mix ")).ToArray();
   Assert.AreEqual(new[]{44,167,91}[i],mixed.Length);
   var sizes=mixed.Select(r=>r.bounds).ToArray();
   var sprites=mixed.Select(r=>r.sprite).ToArray();
   art.SetArt(false);
   for(int j=0;j<mixed.Length;j++){
    var r=mixed[j];Assert.AreNotSame(sprites[j],r.sprite);
    Assert.Less(Vector3.Distance(r.bounds.size,sizes[j].size),.002f,r.name);
    Assert.Less(Vector3.Distance(r.bounds.center,sizes[j].center),.002f,r.name);
   }
   art.SetArt(true);Tour.Swap();yield return null;
   for(int j=0;j<mixed.Length;j++)Assert.AreSame(sprites[j],mixed[j].sprite);
  }
 }
 [UnityTest]public IEnumerator ThreeRoomsRestoreEraAndCamera(){
  yield return Boot();
  for(int i=0;i<3;i++){
   if(i!=0){Tour.SelectRoom(i);yield return null;yield return null;}
   Assert.AreEqual(1,Object.FindObjectsByType<PreviewTour>(FindObjectsSortMode.None).Length);
   Assert.AreEqual("Area05_Room0"+(i+1),SceneManager.GetActiveScene().name);
   var t=Tour;var a=t.GetComponent<PreviewRoomStyle>();var f=t.GetComponent<ChapterOneRoom>();
   var fill=f.room.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.sprite&&(r.sprite.name.StartsWith("Frost rock /")||r.sprite.name.StartsWith("Sakura bedrock /"))).ToArray();
   Assert.AreEqual(new[]{10,12,142}[i],fill.Length);
   var extents=fill.Select(r=>r.bounds).ToArray();
   a.SetArt(false);
   for(int j=0;j<fill.Length;j++){
    Assert.IsTrue(fill[j].sprite.name=="SnowFill"||fill[j].sprite.name=="GrassFill");
    Assert.Less(Vector3.Distance(fill[j].bounds.size,extents[j].size),.001f);
    Assert.Less(Vector3.Distance(fill[j].bounds.center,extents[j].center),.001f);
   }
   a.SetArt(true);
   var original=Geometry(f.room);var pos=f.room.player.Position;var unlocked=f.FilterAvailable;
   Assert.IsTrue(t.Browsing);Assert.IsEmpty(a.Overlay.GetComponentsInChildren<Collider2D>(true));
   t.Overview();Assert.GreaterOrEqual(t.View.orthographicSize*2,t.RoomBounds.height);
   t.ResetZoom();t.SetGrid(true);t.ZoomBy(120);Assert.Greater(t.Zoom,1);
   t.MoveCameraTo(t.RoomBounds.center);var before=t.View.transform.position;t.DragPixels(Vector2.one*25);
   Assert.AreNotEqual(before,t.View.transform.position);t.SetGrid(false);
   t.Swap();yield return null;Assert.IsTrue(f.Past);Assert.AreEqual(unlocked,f.FilterAvailable);
   var past=Geometry(f.room);a.SetArt(false);yield return null;Assert.AreEqual(past,Geometry(f.room));
   a.SetArt(true);yield return null;Assert.AreEqual(past,Geometry(f.room));
   t.ReturnToPlayer();Assert.IsFalse(f.Past);Assert.AreEqual(pos,f.room.player.Position);
   Assert.AreEqual(original,Geometry(f.room));Assert.IsTrue(f.enabled);Assert.IsFalse(f.replay.Paused);
   t.EnterBrowse();
  }
 }
 [UnityTest]public IEnumerator IceAndDamOutletsShareExtents(){
  yield return Boot();Tour.SelectRoom(1);yield return null;yield return null;
  var t=Tour;var d=t.GetComponent<ChapterOneRoom>().landscape.dam;
  var outlets=t.GetComponent<PreviewRoomStyle>().Overlay.GetComponentsInChildren<OutletVisual>(true);
  Assert.AreEqual(4,outlets.Length);t.Swap();yield return null;
  foreach(var o in outlets){
   var b=o.GetComponent<SpriteRenderer>().bounds;
   var ice=d.presentIce[o.index].GetComponentInChildren<SpriteRenderer>(true).bounds;
   Assert.Less(Vector2.Distance(b.center,ice.center),.001f);
   Assert.Less(Vector2.Distance(b.size,ice.size),.001f);
   Assert.AreEqual(d.pastFlows[o.index].activeInHierarchy,o.gameObject.activeInHierarchy);
  }
  t.Swap();yield return null;Assert.IsFalse(outlets.Any(o=>o.gameObject.activeInHierarchy));
 }
 [UnityTearDown]public IEnumerator Cleanup(){PreviewSession.End();yield return null;}
}}
#endif
