using UnityEditor;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace OneMoreTime.EditorTools {
public static partial class CaveRoomBuilder {
 static SpriteRenderer Detail(string id,float x,float y,float width,float height,int order){
  return PresentationBuilder.Image(root,id,Tile(id),new Vector2(x,y),new Vector2(width,height),order,Color.white).GetComponent<SpriteRenderer>();
 }
 static void Ledge(int n,float x,float y,float w){
  bool manor=n==3&&y>=25&&x>=75;
  Tiles(manor?"ManorFloorTile":"CaveGroundTile",x,y-.5f,w,1,4);
  if(manor)return;
  float depth=y<=2||n==1&&x<32?15:w>=7?6:3;
  var rock=Detail(depth>7?"Basalt0":"Basalt1",x,y-.7f-depth*.5f,w,depth,0);
  rock.flipX=(int)x%2==1;
  if(w<4)return;
  float edge=x+w*((int)x%2==0?-.36f:.36f);
  Detail("Mycelium",edge,y+.23f,.88f,.55f,5);
  Glow(new Vector2(edge,y+.35f),3);
  for(int k=0;k<3;k++){
   var shard=Image("Quartz vein",new Vector2(x+w*.28f+k*.35f,y+.23f),new Vector2(.34f,.8f+k*.36f),"Crystal",2,new Color(.28f,.62f,.78f));
   shard.transform.rotation=Quaternion.Euler(0,0,18*(1-k));
  }
 }
 static void Dress(CaveJourney j,int n){
  var fx=j.effects=root.gameObject.AddComponent<CaveEffects>();fx.journey=j;
  fx.gallery=Detail("Gallery",0,0,96,32,-50);
  fx.spires=Detail("Spires",0,0,76,25,-45);
  if(n!=1)fx.gallery.color=n==2?new Color(.36f,.65f,.68f):new Color(.52f,.43f,.65f);
  // Wrap the navigable contours without encroaching on the jump arcs.
  for(int x=-6;x<(n==3?74:113);x+=5){
   float y=n==1?Mathf.Min(35,7+Mathf.Max(0,x)*.53f):n==2?Mathf.Min(41,10+Mathf.Max(0,x)*.96f):x<44?21:x<63?22:33;
   float h=6+2*Mathf.Cos(x*1.62f);
   var roof=Detail("Basalt2",x,y+h*.15f,7,h,-13);roof.flipY=true;roof.flipX=x%2==0;
   if(x%2==0)HangingMoss(new Vector2(x,y-h*.27f));
   if(n==1&&x<25){
    Image("Skylight",new Vector2(x,y-4),Vector2.one*21,"AmberGlow",-22,new Color(1,.94f,.68f,.66f));
    Detail("Rays",x,y-5,16,19,-20);
   }
  }
  if(n==3){
   Tiles("ManorCeilingTile",92,37,36,2,-7);
   var gate=root.GetComponentInChildren<CaveMemoryGate>();
   gate.sensorGraphic.transform.position=new Vector2(17.5f,12.1f);
   gate.graphic.sprite=Tile("CaveGroundTile");gate.graphic.size=gate.solid.size;gate.graphic.sortingOrder=9;
   Detail("Library",81,26,2,2,6);Detail("Library",85,27,2.5f,4,6);
   Detail("PackingCase",79,25.6f,1.2f,1.2f,5);Detail("PackingCase",83,25.6f,1.2f,1.2f,5);
   Detail("CameraTrunk",88,31.56f,1.72f,1.15f,9);
   room.exploration.chest.transform.position+=Vector3.up*.95f;
   for(int x=75;x<111;x+=6){
    Detail("WebCorner",x+1.54f,34.45f,3,3,-5);
    Detail("Fissure",x+4,32+(x%4),2,4,-11);
    Detail("Taper",x,28,.47f,1.16f,-4);
    Image("Candlelight",new Vector2(x,28.4f),Vector2.one*9,"AmberGlow",-6);
   }
   for(int i=0;i<3;i++)Detail("PackingCase",92+1.25f*i,26+.55f*i,1.7f,1.7f,6).transform.rotation=Quaternion.Euler(0,0,i*31);
   foreach(var p in new[]{new Vector2(35,3),new Vector2(27,9),new Vector2(17,13),new Vector2(45,3),new Vector2(51,7),new Vector2(58,12),new Vector2(69,13),new Vector2(74,16)})
    Image("Lantern pool",p,Vector2.one*10,"AmberGlow",-8,new Color(1,.7f,.38f,.44f));
  }
  foreach(var m in root.GetComponentsInChildren<CaveMushroom>()){
   Vector2 pos=m.transform.position;
   var arrow=Detail("Chevron",pos.x,pos.y+1.48f,.61f,.34f,10);
   arrow.transform.rotation=Quaternion.Euler(0,0,180-Mathf.Atan2(m.launchVelocity.x,m.launchVelocity.y)*Mathf.Rad2Deg);
   arrow.color=GameUI.Mint;
  }
  fx.ring=Detail("Halo",0,0,1.9f,.46f,18);
  fx.cursor=Detail("Chevron",0,0,.65f,.36f,19);
  fx.trail=Enumerable.Range(0,6).Select(k=>Detail("Chevron",0,0,.42f,.23f,16)).ToArray();
  fx.particles=Enumerable.Range(0,48).Select(k=>Image("Light mote",Vector2.zero,Vector2.one*(k<16?.21f:.11f),"Star",16).GetComponent<SpriteRenderer>()).ToArray();
  AudioClip Sound(string key,string extension=".wav"){
   var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/Cavern/"+key+extension);
   if(!clip)throw new System.IO.FileNotFoundException(key);
   return clip;
  }
  fx.score=Sound("Deep Stone Pulse",".mp3");
  fx.sounds=System.Enum.GetNames(typeof(CaveEffects.Sound)).Select(key=>Sound(key)).ToArray();
  var groups=new Dictionary<string,Transform>();
  foreach(var t in root.Cast<Transform>().ToArray()){
   if(t==room.player.transform||t==room.echo.transform||t==room.view.transform)continue;
   string category=t.GetComponent<RoomCheckpoint>()?"Checkpoints":t.GetComponent<CaveHazard>()?"Hazards":t.GetComponent<OneWayPlatform>()?"Platforms":
    t.GetComponent<CaveMushroom>()?"Launch mushrooms":t.name=="Light mote"||t.name=="Firefly"?"Particles":
    t.GetComponent<Collider2D>()||t.childCount>0||t.name=="Collectible star"?"Puzzle objects":"Scenery";
   if(!groups.TryGetValue(category,out var parent)){
    groups[category]=parent=new GameObject(category).transform;parent.SetParent(root);
   }
   t.SetParent(parent,true);
  }
 }
}
}
