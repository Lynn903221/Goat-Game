using UnityEngine;
namespace OneMoreTime {
// Permanent circular refuge inside otherwise photoflash-clearable mist.
public sealed class MistClearPocket:MonoBehaviour {
 public Vector2 center;public float radius=3.2f;Material material;
 void Awake(){material=new Material(Resources.Load<Shader>("MistClearPocket"));material.SetVector("_Center",center);material.SetFloat("_Radius",radius);foreach(var cloud in GetComponent<CaveFog>().clouds)cloud.sharedMaterial=material;}
 void OnDestroy(){if(material!=null)Destroy(material);}
}
}
