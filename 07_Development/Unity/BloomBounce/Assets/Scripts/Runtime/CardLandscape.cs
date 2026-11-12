using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // Original postcard landscapes sit behind the same portraits used on the board.
    public sealed class CardLandscape : VisualElement
    {
        readonly bool pond, night;
        public CardLandscape(string friend)
        {
            pond = friend == "nori"; night = friend == "mallow";
            pickingMode = PickingMode.Ignore; AddToClassList("card-landscape");
            generateVisualContent += Draw;
        }
        void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0 || h <= 0) return;
            Vector2 At(float x, float y) => new Vector2(w*x/160f, h*y/100f);
            void Oval(float x, float y, float rx, float ry, Color color)
            {
                p.fillColor = color; p.BeginPath(); p.MoveTo(At(x-rx,y));
                p.BezierCurveTo(At(x-rx,y-1.33f*ry),At(x+rx,y-1.33f*ry),At(x+rx,y));
                p.BezierCurveTo(At(x+rx,y+1.33f*ry),At(x-rx,y+1.33f*ry),At(x-rx,y));
                p.ClosePath(); p.Fill();
            }
            void Hill(float start, float high, float end, Color color)
            {
                p.fillColor=color; p.BeginPath(); p.MoveTo(At(0,start));
                p.BezierCurveTo(At(45,high),At(98,high+18),At(160,end));
                p.LineTo(At(160,100)); p.LineTo(At(0,100)); p.ClosePath(); p.Fill();
            }
            void Spark(float x,float y,float size)
            {
                p.fillColor=new Color32(255,247,203,230); p.BeginPath(); p.MoveTo(At(x,y-size));
                p.LineTo(At(x+size*.4f,y)); p.LineTo(At(x,y+size)); p.LineTo(At(x-size*.4f,y)); p.ClosePath(); p.Fill();
            }
            Color sky = night ? new Color32(110,102,162,255) : pond ? new Color32(175,221,219,255) : new Color32(252,217,160,255);
            Hill(-20,-20,-20,sky);
            Oval(125,21,13,13,new Color32(255,239,177,255));
            if (night) { Oval(130,16,12,12,sky); Spark(28,17,4); Spark(59,26,2); Spark(105,35,3); }
            else { Oval(28,27,18,4,new Color32(255,244,222,215)); Oval(32,24,9,5,new Color32(255,244,222,215)); }
            Hill(64,38,58,night ? new Color32(145,144,183,255) : new Color32(163,191,151,255));
            Hill(65,77,47,night ? new Color32(100,131,139,255) : new Color32(119,162,132,255));
            Hill(78,61,79,pond ? new Color32(120,198,195,255) : night ? new Color32(134,163,150,255) : new Color32(190,207,137,255));
            Oval(80,85,32,4,new Color32(64,89,80,52));
            for (int i=0; i<6; i++)
            {
                float x = i < 3 ? 11+i*12 : 118+(i-3)*13;
                float y = 83+(i*7)%14;
                if (pond) { Oval(x,y,8,2,new Color32(99,147,100,255)); Oval(x+2,y+2,7,.7f,new Color32(221,241,208,255)); }
                else if (night) Spark(x,y-9,2+i%3);
                else { Oval(x,y,3,2,new Color32(248,243,205,255)); Oval(x,y,1,1,new Color32(231,159,77,255)); }
            }
        }
    }
}
