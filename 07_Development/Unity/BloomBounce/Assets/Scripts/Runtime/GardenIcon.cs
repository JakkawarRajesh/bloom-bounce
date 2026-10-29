using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // Small vector icons stay crisp on every phone and never depend on emoji fonts.
    public sealed class GardenIcon : VisualElement
    {
        readonly string kind;
        public GardenIcon(string kind)
        {
            this.kind = kind; pickingMode = PickingMode.Ignore;
            AddToClassList("garden-icon"); generateVisualContent += Draw;
        }
        void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float s = Mathf.Min(contentRect.width, contentRect.height) / 24f;
            if (s <= 0) return;
            p.strokeColor = p.fillColor = new Color(.22f, .37f, .29f);
            p.lineWidth = 1.8f * s; p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round;
            if (kind == "gear")
            {
                p.BeginPath();
                for (int i = 0; i < 48; i++)
                {
                    float r = i % 6 < 3 ? 10 : 7.7f, a = i * Mathf.PI / 24;
                    var v = new Vector2(12 + Mathf.Cos(a) * r, 12 + Mathf.Sin(a) * r) * s;
                    if (i == 0) p.MoveTo(v); else p.LineTo(v);
                }
                p.ClosePath(); p.Fill();
                p.fillColor = new Color(1, .98f, .94f); Circle(p, s, 12, 12, 3.7f, true);
            }
            else if (kind == "info")
            {
                Circle(p, s, 12, 12, 9, false); Circle(p, s, 12, 7.4f, 1.1f, true);
                Line(p, s, 12, 11, 12, 17);
            }
            else if (kind == "close") { Line(p, s, 6, 6, 18, 18); Line(p, s, 18, 6, 6, 18); }
            else if (kind == "music")
            {
                Line(p, s, 9, 18, 9, 5, 19, 3, 19, 16); Line(p, s, 9, 9, 19, 7);
                Circle(p, s, 6.5f, 18, 2.6f, true); Circle(p, s, 16.5f, 16, 2.6f, true);
            }
            else if (kind == "sound")
            {
                Line(p, s, 4, 9, 8, 9, 13, 5, 13, 19, 8, 15, 4, 15, 4, 9);
                Line(p, s, 17, 9, 19, 12, 17, 15); Line(p, s, 20, 6, 23, 12, 20, 18);
            }
            else if (kind == "voice")
            {
                Circle(p, s, 11, 10, 7, false); Line(p, s, 6, 15, 5, 21, 11, 17);
                Circle(p, s, 8.5f, 9, .7f, true); Circle(p, s, 13.5f, 9, .7f, true);
                Line(p, s, 9, 12, 11, 13, 13, 12); Line(p, s, 21, 7, 23, 10, 21, 13);
            }
            else if (kind == "vibration")
            {
                Line(p, s, 8, 3, 16, 3, 16, 21, 8, 21, 8, 3); Line(p, s, 11, 18, 13, 18);
                Line(p, s, 4, 7, 2, 10, 4, 13, 2, 16); Line(p, s, 20, 7, 22, 10, 20, 13, 22, 16);
            }
            else { Line(p, s, 4, 12, 8, 8, 12, 16, 16, 8, 20, 12); }
        }
        static void Line(Painter2D p, float s, params float[] points)
        {
            p.BeginPath(); p.MoveTo(new Vector2(points[0], points[1]) * s);
            for (int i = 2; i < points.Length; i += 2) p.LineTo(new Vector2(points[i], points[i + 1]) * s);
            p.Stroke();
        }
        static void Circle(Painter2D p, float s, float x, float y, float r, bool fill)
        {
            p.BeginPath();
            for (int i = 0; i < 32; i++)
            {
                float a = i * Mathf.PI / 16;
                var v = new Vector2(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r) * s;
                if (i == 0) p.MoveTo(v); else p.LineTo(v);
            }
            p.ClosePath(); if (fill) p.Fill(); else p.Stroke();
        }
    }
}
