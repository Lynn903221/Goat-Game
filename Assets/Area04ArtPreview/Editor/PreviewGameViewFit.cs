using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
namespace Area04ArtPreview.EditorTools {
// The tour has its own camera zoom. Keep the editor's separate raster zoom fitted,
// otherwise high-resolution GameViews can crop the entire room toolbar offscreen.
[InitializeOnLoad] public static class PreviewGameViewFit {
 const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static double next;static Rect lastRect;static EditorWindow lastWindow;static bool wasActive;
 static PreviewGameViewFit(){EditorApplication.update+=Update;}
 static void Update(){if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.25;
 var tour=EditorApplication.isPlaying?UnityEngine.Object.FindFirstObjectByType<PreviewTour>():null;
 if(tour==null){wasActive=false;return;}
 var type=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");if(type==null)return;
 foreach(var obj in Resources.FindObjectsOfTypeAll(type)){var window=obj as EditorWindow;if(window==null)continue;
 var min=type.GetProperty("minScale",Flags);var scale=type.GetProperty("zoomAreaScale",Flags);var snap=type.GetMethod("SnapZoom",Flags,null,new[]{typeof(float)},null);
 if(min==null||scale==null||snap==null)continue;float fit=(float)min.GetValue(window);var actual=(Vector2)scale.GetValue(window);
 if(!wasActive||lastWindow!=window||lastRect!=window.position||actual.x>fit+.001f){snap.Invoke(window,new object[]{fit});window.Repaint();}
 lastRect=window.position;lastWindow=window;}wasActive=true;
 }
 public static void FitNow(){wasActive=false;next=0;Update();}
}}
