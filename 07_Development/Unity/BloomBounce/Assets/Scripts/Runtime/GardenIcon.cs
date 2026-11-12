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
            else if (kind == "hint-bulb")
            {
                // Rounded honey-yellow glass and a sage base match the garden palette.
                p.strokeColor = new Color(.65f, .47f, .20f); p.lineWidth = 1.35f * s;
                p.fillColor = new Color(1f, .83f, .36f);
                p.BeginPath(); p.MoveTo(new Vector2(9, 16.5f) * s);
                p.BezierCurveTo(new Vector2(9, 14.3f) * s, new Vector2(5.3f, 13) * s, new Vector2(5.3f, 8.9f) * s);
                p.BezierCurveTo(new Vector2(5.3f, 5.2f) * s, new Vector2(8.2f, 2.5f) * s, new Vector2(12, 2.5f) * s);
                p.BezierCurveTo(new Vector2(15.8f, 2.5f) * s, new Vector2(18.7f, 5.2f) * s, new Vector2(18.7f, 8.9f) * s);
                p.BezierCurveTo(new Vector2(18.7f, 13) * s, new Vector2(15, 14.3f) * s, new Vector2(15, 16.5f) * s);
                p.ClosePath(); p.Fill(); p.Stroke();
                p.strokeColor = new Color(1f, .97f, .77f); p.lineWidth = 1.8f * s;
                p.BeginPath(); p.MoveTo(new Vector2(8, 8.5f) * s);
                p.BezierCurveTo(new Vector2(8, 6.5f) * s, new Vector2(9.2f, 5.3f) * s, new Vector2(10.6f, 5.1f) * s); p.Stroke();
                p.strokeColor = new Color(.71f, .48f, .18f); p.lineWidth = 1.2f * s;
                Line(p, s, 10, 11, 12, 13, 14, 11); Line(p, s, 12, 13, 12, 16);
                p.fillColor = new Color(.66f, .77f, .58f); p.strokeColor = new Color(.34f, .49f, .34f);
                p.BeginPath(); p.MoveTo(new Vector2(9, 16.5f) * s); p.LineTo(new Vector2(15, 16.5f) * s);
                p.LineTo(new Vector2(15, 19) * s); p.BezierCurveTo(new Vector2(15, 21) * s, new Vector2(9, 21) * s, new Vector2(9, 19) * s);
                p.ClosePath(); p.Fill(); p.Stroke(); Line(p, s, 9.5f, 18.5f, 14.5f, 18.5f); Line(p, s, 10.8f, 22, 13.2f, 22);
                p.strokeColor = new Color(.81f, .61f, .26f); p.lineWidth = 1.4f * s;
                Line(p, s, 1, 9, 2.8f, 9); Line(p, s, 21.2f, 9, 23, 9);
                Line(p, s, 3, 2.7f, 4.4f, 4); Line(p, s, 19.6f, 4, 21, 2.7f);
            }
            else if (kind == "chevron") { Line(p, s, 6, 9, 12, 15, 18, 9); }
            else if (kind == "lock") { Line(p, s, 7, 10, 7, 6, 9, 3, 15, 3, 17, 6, 17, 10); Line(p, s, 5, 10, 19, 10, 19, 21, 5, 21, 5, 10); Circle(p, s, 12, 15, 1.4f, true); }
            else if (kind == "drop")
            {
                p.fillColor = new Color(.36f,.70f,.75f); p.strokeColor = new Color(.22f,.49f,.53f);
                p.BeginPath(); p.MoveTo(new Vector2(12,2)*s);
                p.BezierCurveTo(new Vector2(10,7)*s,new Vector2(5,11)*s,new Vector2(5,15)*s);
                p.BezierCurveTo(new Vector2(5,23)*s,new Vector2(19,23)*s,new Vector2(19,15)*s);
                p.BezierCurveTo(new Vector2(19,11)*s,new Vector2(14,7)*s,new Vector2(12,2)*s);
                p.ClosePath(); p.Fill(); p.Stroke();
            }
            else if (kind == "leaf") { Line(p, s, 5, 19, 7, 7, 19, 4, 17, 16, 5, 19); Line(p, s, 6, 18, 15, 9); }
            else if (kind == "cards")
            {
                Line(p,s,4,16,2,5,15,2,16,5);
                Line(p,s,7,6,21,6,21,22,7,22,7,6);
                Line(p,s,14,9,17,13,14,17,11,13,14,9);
            }
            else if (kind == "insight")
            {
                Line(p,s,3,14,7,10,12,14,20,5); Circle(p,s,20,5,2,true);
                Line(p,s,4,20,20,20);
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
