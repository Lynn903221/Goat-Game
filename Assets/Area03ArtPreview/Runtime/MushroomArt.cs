using System.Linq;
using OneMoreTime;
using UnityEngine;

namespace Area03ArtPreview
{
    internal static class MushroomArt
    {
        public static void Dress(CaveRoom room, GameObject overlay)
        {
            // CaveScenery also creates cursor and trail chevrons on layers 19 and 16.
            var arrows = room.GetComponentsInChildren<SpriteRenderer>(true)
                .Where(r => r.name == "Chevron" && r.sortingOrder == 10).ToArray();
            foreach (var m in room.mushrooms)
            {
                var chip = m.transform.Find("Launch rune");
                if (chip && chip.TryGetComponent<SpriteRenderer>(out var rune))
                    rune.forceRenderingOff = true;
                var anchor = m.transform.position + Vector3.up * 1.48f;
                foreach (var arrow in arrows)
                    if (((Vector2)(arrow.transform.position - anchor)).sqrMagnitude < .001f)
                        arrow.forceRenderingOff = true;
            }

            var frames = Enumerable.Range(0, 3)
                .Select(i => Resources.Load<Sprite>("CaveCaps/Cap" + i)).ToArray();
            if (frames.Any(f => !f)) { Debug.LogError("Missing cave mushroom sprites"); return; }
            foreach (var skin in overlay.GetComponentsInChildren<CaveSkin>(true))
            {
                if (skin.kind != CaveSkin.Kind.Mushroom) continue;
                var root = CaveArtPath.Resolve(room.transform, skin.targetPath);
                var m = root.GetComponent<CaveMushroom>();
                // The root describes attachment, never the launch vector.
                var cap = skin.targets[0].transform;
                cap.SetPositionAndRotation(root.position, root.rotation *
                    Quaternion.Euler(0, 0, m.ceilingMounted ? 180 : 0));
                var scale = cap.parent.lossyScale;
                cap.localScale = new Vector3(1f / scale.x, 1f / scale.y, 1);
                skin.frames = frames;
            }
        }
    }
}
