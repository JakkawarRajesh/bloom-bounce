using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // A single rose opens gradually: bud -> cupped outer petals -> full rosette.
    // Stage comes from saved move history, so repainting never closes a half-open rose.
    public sealed class RoseBloom : VisualElement
    {
        public int Stage { get; }
        public bool Spent => Stage == 2;
        public float Opening { get; private set; } = -1;
        public float Unfurled => Opening < 0 ? Stage * .5f : Mathf.Lerp(Mathf.Max(0, Stage - 1) * .5f, Stage * .5f, Opening);
        public RoseBloom(int stage)
        {
            Stage = Mathf.Clamp(stage, 0, 2);
            pickingMode = PickingMode.Ignore;
            AddToClassList("rose-bloom-art");
            generateVisualContent += Draw;
        }
        // Progress through this opening step, not through the rose's entire life.
        public void Pose(float progress) { Opening = Mathf.Clamp01(progress); MarkDirtyRepaint(); }
        static Color C(string hex) { ColorUtility.TryParseHtmlString(hex, out var color); return color; }
        void Draw(MeshGenerationContext context)
        {
            float s = Mathf.Min(contentRect.width, contentRect.height) / 100f;
            if (s <= 0) return;
            var p = context.painter2D;
            float t = Unfurled, inner = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.5f, 1, t));
            float sway = Opening >= 0 ? Mathf.Sin(Opening * Mathf.PI) * 1.2f : 0;
            float hx = 50 + sway, hy = 36;
            Vector2 V(float x, float y) => contentRect.center + new Vector2(x - 50, y - 50) * s;
            void Start(float x, float y) { p.BeginPath(); p.MoveTo(V(x, y)); }
            void Line(float x, float y) => p.LineTo(V(x, y));
            void Curve(float ax, float ay, float bx, float by, float x, float y) => p.BezierCurveTo(V(ax, ay), V(bx, by), V(x, y));
            void Fill(string hex, bool edge = false) { p.ClosePath(); p.fillColor = C(hex); p.Fill(); if (edge) p.Stroke(); }
            void Oval(float x, float y, float rx, float ry, float angle, string hex, bool edge = false)
            {
                float ca = Mathf.Cos(angle), sa = Mathf.Sin(angle);
                p.BeginPath();
                for (int i = 0; i <= 40; i++)
                {
                    float a = i * Mathf.PI / 20, dx = Mathf.Cos(a) * rx, dy = Mathf.Sin(a) * ry;
                    var point = V(x + ca * dx - sa * dy, y + sa * dx + ca * dy);
                    if (i == 0) p.MoveTo(point); else p.LineTo(point);
                }
                Fill(hex, edge);
            }
            p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round;
            Oval(50, 90, 22, 4, 0, "#526e371c");
            p.strokeColor = C("#61954a"); p.lineWidth = 5.5f * s;
            Start(50, 87); Curve(49, 70, 52, 55, hx, 45); p.Stroke();
            p.strokeColor = C("#5b8c43"); p.lineWidth = 1.1f * s;
            Start(49, 76); Curve(33, 78, 24, 67, 24, 59); Curve(38, 58, 48, 66, 49, 76); Fill("#79a951", true);
            Start(52, 68); Curve(54, 56, 67, 55, 75, 52); Curve(75, 64, 64, 72, 52, 68); Fill("#82b35a", true);
            p.strokeColor = C("#b6d284"); p.lineWidth = 1.1f * s;
            Start(31, 65); Curve(36, 70, 42, 72, 47, 74); p.Stroke();
            Start(56, 66); Line(68, 59); p.Stroke();
            // Sepals cradle the closed bud and remain under the opening petals.
            Start(hx, 54); Curve(hx - 13, 53, hx - 15, 43, hx - 14, 41);
            Line(hx, 48); Line(hx + 14, 41); Curve(hx + 15, 49, hx + 8, 55, hx, 54); Fill("#72a456");
            // Outer petals loosen first. At stage one they cup the still-folded centre.
            for (int i = 0; i < 7; i++)
            {
                float a = -Mathf.PI / 2 + i * Mathf.PI * 2 / 7;
                float r = Mathf.Lerp(1.2f, 15, t), rotation = Mathf.Lerp(0, a + Mathf.PI / 2, t);
                float x = hx + Mathf.Cos(a) * r, y = hy + Mathf.Sin(a) * r;
                p.strokeColor = C("#b5779d"); p.lineWidth = .9f * s;
                Oval(x, y, Mathf.Lerp(5.5f, 13.5f, t), Mathf.Lerp(15, 13, t), rotation, i % 2 == 0 ? "#d698bc" : "#e8afd0", true);
                if (t > .2f) Oval(x - 2, y - 4, 3.2f * t, 5 * t, rotation, "#fbe0ed80");
            }
            // The inner ring unfurls only on the second move; it never re-closes.
            for (int i = 0; i < 5; i++)
            {
                float a = -.9f + i * Mathf.PI * .4f;
                float r = Mathf.Lerp(1, 8, inner), rotation = Mathf.Lerp((i - 2) * .06f, a + Mathf.PI / 2, inner);
                p.strokeColor = C("#b57199"); p.lineWidth = .85f * s;
                Oval(hx + Mathf.Cos(a) * r, hy + Mathf.Sin(a) * r, Mathf.Lerp(5, 8.5f, inner), Mathf.Lerp(12, 9, inner), rotation, i % 2 == 0 ? "#d98bb5" : "#edb1d2", true);
            }
            // Curled central petals make this a rose, rather than the ordinary daisy.
            p.strokeColor = C("#ae668e"); p.lineWidth = 1.2f * s;
            Oval(hx, hy, Mathf.Lerp(3, 5, inner), Mathf.Lerp(8, 5.5f, inner), -.16f, "#ce80ab", true);
            Start(hx - 2, hy - 4); Curve(hx + 5, hy - 5, hx + 5, hy + 3, hx, hy + 3);
            Curve(hx - 4, hy + 3, hx - 3, hy - 1, hx + 1, hy - 1); p.Stroke();
            if (Opening > .12f && Opening < .95f)
            {
                float glow = Mathf.Sin(Mathf.InverseLerp(.12f, .95f, Opening) * Mathf.PI);
                p.strokeColor = new Color(.98f, .8f, .4f, glow); p.lineWidth = 1.3f * s;
                for (int i = 0; i < 4; i++)
                {
                    float a = -.7f + i * Mathf.PI / 2, r = 27 + Opening * 9;
                    float x = hx + Mathf.Cos(a) * r, y = hy + Mathf.Sin(a) * r, d = 2 * glow;
                    Start(x - d, y); Line(x + d, y); p.Stroke(); Start(x, y - d); Line(x, y + d); p.Stroke();
                }
            }
        }
    }
}
