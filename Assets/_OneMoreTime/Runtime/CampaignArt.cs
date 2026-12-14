using UnityEngine;

namespace OneMoreTime
{
    // One lightweight Resources reference per area. The authored libraries stay
    // in their original locations, including all hand-edited prefab references.
    public sealed class CampaignArt : ScriptableObject
    {
        public ScriptableObject library;

        public static T Load<T>(int area) where T : ScriptableObject
        {
            var link = Resources.Load<CampaignArt>("CampaignArt/Area0" + area);
            var data = link ? link.library as T : null;
            if (!data) Debug.LogError($"Missing campaign art library for area {area}");
            return data;
        }
    }
}
