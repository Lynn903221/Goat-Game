using System;
using System.IO;
using System.Linq;
using UnityEditor;
namespace OneMoreTime.EditorTools {
public static class JourneyIntegration {
 [MenuItem("Tools/One More Time/Configure Connected Journey")]
 public static void Configure(){
  if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode first");
  var campaign=SceneFlow.CampaignScenePaths;
  foreach(var path in campaign)if(!File.Exists(path))throw new FileNotFoundException("Campaign scene missing",path);
  // Keep existing developer entries while placing the actual journey first.
  EditorBuildSettings.scenes=campaign.Select(p=>new EditorBuildSettingsScene(p,true))
   .Concat(EditorBuildSettings.scenes.Where(s=>!campaign.Contains(s.path))).ToArray();
  AssetDatabase.SaveAssets();
 }
}
}
