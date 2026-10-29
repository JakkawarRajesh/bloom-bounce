using System;
using System.Collections.Generic;
using UnityEngine;

namespace BloomBounce
{
    public static class ArtBank
    {
        static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        public static Texture2D Get(string name)
        {
            // Unity can destroy runtime textures when Play mode ends while the cache survives.
            if (textures.TryGetValue(name, out var texture) && texture != null) return texture;
            var asset = Resources.Load<TextAsset>("Art/" + name);
            if (asset == null) throw new InvalidOperationException("Missing art: " + name);
            texture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = name, filterMode = FilterMode.Bilinear };
            if (!texture.LoadImage(Convert.FromBase64String(asset.text.Trim()), true)) throw new InvalidOperationException("Invalid art: " + name);
            textures[name] = texture; return texture;
        }
    }
}
