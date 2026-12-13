using System.Collections.Generic;
using UnityEngine;

namespace OopsieClocksie
{
    public sealed class WorldAtmosphere
    {
        struct Item { public Transform transform; public Vector3 origin; public bool cloud; }
        readonly List<Item> items = new List<Item>();
        public WorldAtmosphere()
        {
            foreach (var sprite in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                if (sprite.name == "Sleepy cloud" || sprite.name == "Wildflower")
                    items.Add(new Item { transform = sprite.transform, origin = sprite.transform.position, cloud = sprite.name == "Sleepy cloud" });
        }
        public void Tick(float elapsed)
        {
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i]; if (item.transform == null) continue;
                float offset = item.cloud ? Mathf.Sin(elapsed * .08f + i) * .6f : Mathf.Round(Mathf.Sin(elapsed * 1.7f + i * .7f)) / 16;
                item.transform.position = item.origin + Vector3.right * (Mathf.Round(offset * 16) / 16);
            }
        }
    }
}
