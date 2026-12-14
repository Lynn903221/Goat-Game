using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Security.Cryptography;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using OneMoreTime;using Object=UnityEngine.Object;
namespace Area03ArtPreview.EditorTools{public static class RockStrataRevision{
 const string Root="Assets/Area03ArtPreview/RockRevision",Group="Continuous fixed rock strata / openings preserved";
 [Serializable]class Trace{public Vector2[] points;}[Serializable]class GuardRow{public string path,hash;}[Serializable]class Guard{public GuardRow[] rows;}
 static string Hash(string f){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(File.ReadAllBytes(f))).Replace("-","");}
 static Rect Box(BoxCollider2D c){var size=Vector2.Scale(c.size,c.transform.lossyScale);return new Rect((Vector2)c.transform.TransformPoint(c.offset)-size/2,size);}
 public static void PatchOnly(CaveRoom room){
 string path=Root+"/PNG/Room0"+room.areaRoom+"_JoinedStrata.png";
 var tex=new Texture2D(2,2);tex.LoadImage(File.ReadAllBytes("LocalBackups/Grounding/"+path));
 var data=tex.GetPixels32();int left=Mathf.FloorToInt(room.bounds.xMin)*32,bottom=Mathf.FloorToInt(room.bounds.yMin-12)*32;
 var gaps=Openings(room);
 int count=0;
 foreach(var h in room.hazards.Where(h=>!h.falling&&h.name=="Static spikes"&&Mathf.Abs(Mathf.DeltaAngle(h.GetComponentInChildren<SpriteRenderer>(true).transform.eulerAngles.z,180))<1)){
 var b=Box(h.volume);count++;
 int top=Mathf.RoundToInt(b.yMin*32);
 for(int x=Mathf.FloorToInt(b.xMin*32);x<Mathf.CeilToInt(b.xMax*32);x+=8){
 var blocked=new bool[tex.height];
 foreach(var gap in gaps){
 if(gap.xMin>(x+4)/32f||gap.xMax<=(x+4)/32f)continue;
 for(int y=Mathf.Max(bottom,Mathf.FloorToInt(gap.yMin*32));y<Mathf.Min(top,Mathf.CeilToInt(gap.yMax*32));y++)blocked[y-bottom]=true;
 }
 for(int y=top-1;y>=bottom;y--){
 if(blocked[y-bottom]&&y<top-8)continue;
 for(int u=x;u<Mathf.Min(x+8,Mathf.CeilToInt(b.xMax*32));u++){
 int k=(y-bottom)*tex.width+u-left;
 if(data[k].a==0)data[k]=CoarseRockRevision.Sample(u,y);
 }
 }
 }
 }
 if(count!=3)throw new Exception("Check floor hazards: "+count);
 SpikeClearance.Cut(data,tex.width,room.areaRoom,left,bottom);tex.SetPixels32(data);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(path);
 }
 static List<Rect> Openings(CaveRoom r){var openings=new List<Rect>();int n=r.areaRoom;string name=n==1?"SevenFullRoute":n==2?"EightFullRoute":"NineFullRoute";foreach(var f in Directory.GetFiles(Root+"/RouteClearance","Room"+n+"_*.json").Where(f=>f.Contains(name)||n==1&&f.Contains("SunstoneReturns"))){foreach(var q in JsonUtility.FromJson<Trace>(File.ReadAllText(f)).points)openings.Add(new Rect(q.x-.8f,q.y-.35f,1.6f,2.5f));}
 // Reserve every actual lower shelf's walking/head space, even when the standard route skips it.
 foreach(var c in r.GetComponentsInChildren<BoxCollider2D>(true).Where(c=>c.name.StartsWith("Shelf"))){var b=Box(c);openings.Add(new Rect(b.xMin-.45f,b.yMax-.12f,b.width+.9f,3));}
 // Preserve the full mushroom launch envelopes, including alternate launch chains.
 foreach(var m in r.mushrooms){Vector2 start=m.transform.position;float duration=m.flightTime>0?m.flightTime+.04f:Mathf.Clamp(2*m.launchVelocity.y/r.player.tuning.gravity,.3f,3);for(float t=0;t<=duration;t+=.025f){Vector2 q=start+m.launchVelocity*t+Vector2.down*(r.player.tuning.gravity*t*t*.5f);openings.Add(new Rect(q.x-.8f,q.y-.35f,1.6f,2.5f));}}
 foreach(var h in r.hazards)if(h.name=="Deadly water"){var b=h.volume.bounds;openings.Add(new Rect(b.min.x-.1f,b.min.y-2,b.size.x+.2f,b.size.y+3));}
 return openings;}
 public static string[] ApplyForBuild(GameObject overlay,CaveRoom room,int n){if(overlay.transform.Cast<Transform>().FirstOrDefault(t=>t.name==Group)!=null)return Array.Empty<string>();Directory.CreateDirectory(Root+"/PNG");var fixedShelves=new List<Rect>();foreach(var skin in overlay.GetComponentsInChildren<CaveSkin>(true).Where(s=>s.kind==CaveSkin.Kind.Surface)){var source=CaveArtPath.Resolve(room.transform,skin.targetPath);var c=source!=null?source.GetComponent<BoxCollider2D>():null;var sr=source!=null?source.GetComponent<SpriteRenderer>():null;if(c==null||sr==null||c.GetComponent<CaveCrumble>()!=null||sr.sprite.name.StartsWith("CrystalPlatform"))continue;fixedShelves.Add(Box(c));}
 var spikes=room.hazards.Where(h=>!h.falling&&h.name=="Static spikes"&&Mathf.Abs(Mathf.DeltaAngle(h.GetComponentInChildren<SpriteRenderer>(true).transform.eulerAngles.z,180))<1).Select(h=>Box(h.volume)).ToArray();
 var openings=Openings(room);float left=Mathf.Floor(room.bounds.xMin),bottom=Mathf.Floor(room.bounds.yMin-12),right=Mathf.Ceil(room.bounds.xMax),top=Mathf.Ceil(Mathf.Max(fixedShelves.Max(b=>b.yMax),spikes.Max(b=>b.yMin)+1));int width=Mathf.RoundToInt((right-left)*32),height=Mathf.RoundToInt((top-bottom)*32);var mask=new bool[(width+7)/8,(height+7)/8];var reserved=new bool[mask.GetLength(0),mask.GetLength(1)];
 foreach(var gap in openings)
 for(int i=Mathf.Max(0,Mathf.FloorToInt((gap.xMin-left)*4));i<Mathf.Min(mask.GetLength(0),Mathf.CeilToInt((gap.xMax-left)*4));i++)
 for(int j=Mathf.Max(0,Mathf.FloorToInt((gap.yMin-bottom)*4));j<Mathf.Min(mask.GetLength(1),Mathf.CeilToInt((gap.yMax-bottom)*4));j++)
 if(gap.Contains(new Vector2(left+(i+.5f)/4,bottom+(j+.5f)/4)))reserved[i,j]=true;
 int filled=0;for(int x=0;x<mask.GetLength(0);x++)for(int y=0;y<mask.GetLength(1);y++){var q=new Vector2(left+(x+.5f)/4,bottom+(y+.5f)/4);bool rock=q.y<room.bounds.yMin-1||fixedShelves.Any(b=>q.x>=b.xMin&&q.x<b.xMax&&q.y<b.yMax-.25f);if(rock&&reserved[x,y])rock=false;foreach(var spike in spikes)
 if(q.x>=spike.xMin&&q.x<spike.xMax&&q.y<spike.yMin){
    if(q.y>spike.yMin-.26f||!reserved[x,y])rock=true;
 }
 mask[x,y]=rock;if(rock)filled++;}
 string sourcePath="Assets/GoatFiveLevels/03_Cave/循環背景素材/PNG/WallTile_eb9e741283a8.png";var sourceTex=new Texture2D(2,2,TextureFormat.RGBA32,false);ImageConversion.LoadImage(sourceTex,File.ReadAllBytes(sourcePath));var sourcePixels=sourceTex.GetPixels32();var tex=new Texture2D(width,height,TextureFormat.RGBA32,false);var pixels=new Color32[width*height];for(int y=0;y<height;y++)for(int x=0;x<width;x++){if(!mask[x/8,y/8])continue;var c=sourcePixels[(y%32)*32+x%32];pixels[y*width+x]=CoarseRockRevision.Available?CoarseRockRevision.Sample(x+Mathf.RoundToInt(left*32),y+Mathf.RoundToInt(bottom*32)):new Color32((byte)(c.r*.39f),(byte)(c.g*.47f),(byte)(c.b*.63f),c.a);}SpikeClearance.Cut(pixels,width,n,Mathf.RoundToInt(left*32),Mathf.RoundToInt(bottom*32));tex.SetPixels32(pixels);tex.Apply();string path=Root+"/PNG/Room0"+n+"_JoinedStrata.png";File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);Object.DestroyImmediate(sourceTex);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var ti=(TextureImporter)AssetImporter.GetAtPath(path);ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.spritePixelsPerUnit=32;ti.filterMode=FilterMode.Point;ti.mipmapEnabled=false;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.maxTextureSize=8192;var settings=new TextureImporterSettings();ti.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.BottomLeft;settings.spritePivot=Vector2.zero;settings.spriteMeshType=SpriteMeshType.FullRect;ti.SetTextureSettings(settings);ti.SaveAndReimport();
 var go=new GameObject(Group);go.transform.SetParent(overlay.transform,false);go.transform.localPosition=new Vector3(left,bottom,0);var draw=go.AddComponent<SpriteRenderer>();draw.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);draw.sortingOrder=0;draw.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/GoatFiveLevels/Common/Materials/PixelSprites.mat");
 var hidden=room.GetComponentsInChildren<SpriteRenderer>(true).Where(sr=>sr.sprite!=null&&(sr.sprite.name=="Basalt0"||sr.sprite.name=="Basalt1")).Select(sr=>CaveArtPath.From(room.transform,sr.transform)).ToArray();Directory.CreateDirectory("Artifacts/Area03RockRevision");File.WriteAllText("Artifacts/Area03RockRevision/Room"+n+"-geometry.txt","Fixed shelves="+fixedShelves.Count+"; old tapered base renderers hidden="+hidden.Length+"; clearance boxes="+openings.Count+"; rock quarter-cells="+filled+"; bounds="+new Rect(left,bottom,right-left,top-bottom)+"; PPU32, no collider, no gameplay changes");return hidden;}
 [MenuItem("Tools/One More Time/Area03 Art Preview/Update Fixed Rock Strata Only")]
 public static void Patch(){if(EditorApplication.isPlaying||PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new Exception("Play/Prefab mode protected");for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new Exception("Unsaved scene protected");var current=SceneManager.GetActiveScene().path;var lib=AssetDatabase.LoadAssetAtPath<PreviewLibrary>("Assets/Area03ArtPreview/Generated/PreviewLibrary.asset");string guardPath="Assets/Area03ArtPreview/Editor/generated-guard.json";var guard=JsonUtility.FromJson<Guard>(File.ReadAllText(guardPath));bool manual=guard.rows.Any(row=>Hash(row.path)!=row.hash);foreach(int n in new[]{1,2,3}){var scene=EditorSceneManager.OpenScene("Assets/_OneMoreTime/Scenes/Campaign/Area03_Room0"+n+".unity",OpenSceneMode.Additive);var room=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<CaveRoom>(true)).Single();string path="Assets/Area03ArtPreview/Generated/Room0"+n+"_Overlay.prefab";var go=PrefabUtility.LoadPrefabContents(path);try{if(go.transform.Cast<Transform>().FirstOrDefault(t=>t.name==Group)==null){var paths=ApplyForBuild(go,room,n);if(go.GetComponentsInChildren<Collider2D>(true).Length>0)throw new Exception("No new physics permitted");PrefabUtility.SaveAsPrefabAsset(go,path);lib.rooms[n-1].hiddenRoots=lib.rooms[n-1].hiddenRoots.Concat(paths).Distinct().ToArray();}}finally{PrefabUtility.UnloadPrefabContents(go);EditorSceneManager.CloseScene(scene,true);}}
 EditorUtility.SetDirty(lib);AssetDatabase.SaveAssetIfDirty(lib);if(!manual){foreach(var row in guard.rows)row.hash=Hash(row.path);File.WriteAllText(guardPath,JsonUtility.ToJson(guard,true));}File.WriteAllText("Artifacts/Area03RockRevision/manual-protection.txt",manual?"Prior manual deltas preserved; rebuild guard remains locked":"No initial manual deltas; only static strata and hidden decorative base paths updated");AssetDatabase.SaveAssets();}
}}
