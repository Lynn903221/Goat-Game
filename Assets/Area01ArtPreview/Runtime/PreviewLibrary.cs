using UnityEngine;
namespace Area01ArtPreview{
[System.Serializable]public class RoomStyle{public string sceneName;public GameObject overlay;public string[] hiddenRoots;}
public sealed class PreviewLibrary:ScriptableObject{public RoomStyle[] rooms;public Font font;}
}
