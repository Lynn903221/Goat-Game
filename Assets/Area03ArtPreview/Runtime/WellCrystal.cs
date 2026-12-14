using System.Linq;
using OneMoreTime;
using UnityEngine;
namespace Area03ArtPreview {
 internal static class WellCrystal {
  public static void Dress(CaveRoom room,GameObject overlay){
   if(room.areaRoom!=1||!room.journey||!room.journey.gem)return;
   var facets=Enumerable.Range(0,4).Select(i=>Resources.Load<Sprite>("WellDiamond"+i)).ToArray();
   var seats=Enumerable.Range(0,2).Select(i=>Resources.Load<Sprite>("WellSeat"+i)).ToArray();
   var skins=overlay.GetComponentsInChildren<CaveSkin>(true);
   var socket=skins.Single(s=>s.kind==CaveSkin.Kind.Socket);
   var old=socket.targets[0].bounds;
   // Keep the edited location of the old foot. The new plate and insert share one axis.
   var foot=new Vector3(old.center.x-.1f,old.min.y,old.center.z);
   var centre=foot+Vector3.up*(18f/16);
   foreach(var s in skins){
    if(s.kind!=CaveSkin.Kind.Socket&&s.kind!=CaveSkin.Kind.SocketGem&&s.kind!=CaveSkin.Kind.Gem)continue;
    var r=s.targets[0];s.copyTint=false;r.color=Color.white;
    float scale;Vector3 anchor;
    if(s.kind==CaveSkin.Kind.Socket){
     s.frames=seats;scale=1;anchor=foot;r.sortingOrder=6;
    }else if(s.kind==CaveSkin.Kind.SocketGem){
     s.frames=new[]{facets[2]};scale=.75f;anchor=centre-Vector3.up*(13f/16*scale);r.sortingOrder=7;
    }else{
     bool carried=CaveArtPath.Resolve(room.transform,s.targetPath)==room.journey.carriedGem.transform;
     s.frames=facets;scale=carried?.68f:1;
     anchor=s.transform.position-Vector3.up*(13f/16*scale);
    }
    r.sprite=s.frames[0];r.transform.localScale=new Vector3(scale,scale,1);
    r.transform.position=anchor;
   }
  }
 }
}
