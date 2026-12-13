using UnityEngine;
namespace Area03ArtPreview{public static class CaveArtPath{
// Authored scene names repeat. Sibling-index paths avoid binding all mushrooms to the first one.
public static string From(Transform root,Transform child){var parts=new System.Collections.Generic.List<int>();while(child!=root){parts.Insert(0,child.GetSiblingIndex());child=child.parent;if(child==null)throw new System.InvalidOperationException("Outside room");}return "#"+string.Join("/",parts);}
public static Transform Resolve(Transform root,string path){if(path==null)return null;if(!path.StartsWith("#"))return root.Find(path);foreach(var p in path.Substring(1).Split('/')){if(p=="")continue;int n=int.Parse(p);if(n>=root.childCount)return null;root=root.GetChild(n);}return root;}
}}
