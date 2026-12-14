using UnityEngine;
namespace Area05ArtPreview{
[System.Serializable]public class RoomStyle{public string sceneName;public GameObject overlay;public string[] hiddenRoots;}
public sealed class PreviewLibrary:ScriptableObject{public RoomStyle[] rooms;public Font font;public Sprite flake,petal;}
}
