using System.Linq;
using BloomBounce.Core;
using UnityEngine;

namespace BloomBounce
{
    public enum PieceAccent { Garden, Pip, Nori, Mallow, Flower, Water, Honey, Stone, Echo }

    public static class GardenTypography
    {
        public static Font Regular => Resources.Load<Font>("Fonts/NotoSans-Regular");
        public static Font Bold => Resources.Load<Font>("Fonts/NotoSans-Bold");

        // Dark shades of the artwork colours stay readable on the pale garden.
        // Colour reinforces the written name; it never replaces the name or rule.
        public static Color AccentColor(PieceAccent accent)
        {
            string hex;
            switch(accent)
            {
                case PieceAccent.Pip: hex="#874600";break;
                case PieceAccent.Nori: hex="#00635D";break;
                case PieceAccent.Mallow: case PieceAccent.Echo: hex="#6B3D91";break;
                case PieceAccent.Flower: hex="#913951";break;
                case PieceAccent.Water: hex="#005F76";break;
                case PieceAccent.Honey: hex="#805000";break;
                case PieceAccent.Stone: hex="#505A4B";break;
                default: hex="#355F32";break;
            }
            ColorUtility.TryParseHtmlString(hex,out var color);return color;
        }
        public static PieceAccent Friend(string id,int level)
            => id=="Pip"?PieceAccent.Pip:level<=12?PieceAccent.Nori:PieceAccent.Mallow;
        public static PieceAccent Terrain(Level b,Point point)
        {
            var owner=b.pets.FirstOrDefault(p=>Point.Same(p.home,point));
            if(owner!=null)return Friend(owner.id,b.number);
            if(b.ponds.Any(p=>Point.Same(p,point)) || b.currents.Any(p=>Point.Same(p,point)))return PieceAccent.Water;
            return b.rocks.Any(p=>Point.Same(p,point))?PieceAccent.Stone:PieceAccent.Garden;
        }
    }
}
