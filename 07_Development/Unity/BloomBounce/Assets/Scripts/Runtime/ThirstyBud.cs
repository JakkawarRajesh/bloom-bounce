using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // Water is a visible change of posture, not just a grey tint.
    public sealed class ThirstyBud : VisualElement
    {
        public bool Watered { get; }
        public float Freshness { get; private set; }
        readonly bool besideFriend;
        public ThirstyBud(bool watered, bool besideFriend = false)
        {
            Watered = watered; Freshness = watered ? 1 : 0; this.besideFriend = besideFriend;
            pickingMode = PickingMode.Ignore; AddToClassList("thirsty-bud-art");
            generateVisualContent += Draw;
        }
        public void PoseWater(float value) { Freshness = Mathf.Clamp01(value); MarkDirtyRepaint(); }
        public Vector2 BlossomWorld => this.LocalToWorld(Point(Mathf.Lerp(30,42,Freshness), Mathf.Lerp(49,34,Freshness)));
        Vector2 Point(float x,float y) => contentRect.center + new Vector2(x-50,y-50) * (Mathf.Min(contentRect.width,contentRect.height)/100f);
        static Color C(string hex) { ColorUtility.TryParseHtmlString(hex,out var color);return color; }
        void Draw(MeshGenerationContext context)
        {
            float s = Mathf.Min(contentRect.width,contentRect.height)/100f;
            if(s<=0)return;
            var p=context.painter2D;float f=Freshness;
            void Start(float x,float y){p.BeginPath();p.MoveTo(Point(x,y));}
            void Line(float x,float y)=>p.LineTo(Point(x,y));
            void Curve(float ax,float ay,float bx,float by,float x,float y)=>p.BezierCurveTo(Point(ax,ay),Point(bx,by),Point(x,y));
            void Fill(Color color,bool edge=false){p.ClosePath();p.fillColor=color;p.Fill();if(edge)p.Stroke();}
            void Oval(float x,float y,float rx,float ry,Color color){Start(x+rx,y);for(int i=1;i<=40;i++){float a=i*Mathf.PI/20;Line(x+Mathf.Cos(a)*rx,y+Mathf.Sin(a)*ry);}Fill(color);}
            p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;p.lineWidth=2*s;
            Oval(50,89,26,5,C("#526e3725"));
            // Warm earth and a tiny crack read as dry ground without making the bud look dead.
            Oval(50,85,19,5,Color.Lerp(C("#d5b891"),C("#96b773"),f));
            if(f<1){p.strokeColor=Color.Lerp(C("#a48761"),C("#a4876100"),f);Start(42,83);Line(47,85);Line(43,88);p.Stroke();}
            p.strokeColor=Color.Lerp(C("#7d9859"),C("#4e8c4c"),f);p.lineWidth=5*s;
            Start(51,84);Curve(50,64,Mathf.Lerp(58,48,f),Mathf.Lerp(27,48,f),Mathf.Lerp(38,43,f),Mathf.Lerp(30,43,f));
            Curve(Mathf.Lerp(28,41,f),Mathf.Lerp(29,40,f),Mathf.Lerp(26,42,f),Mathf.Lerp(37,39,f),Mathf.Lerp(30,42,f),Mathf.Lerp(42,36,f));p.Stroke();
            p.lineWidth=1.4f*s;p.strokeColor=Color.Lerp(C("#698752"),C("#40794a"),f);
            Start(50,73);Curve(37,Mathf.Lerp(61,69,f),27,Mathf.Lerp(70,54,f),24,Mathf.Lerp(63,57,f));Curve(25,81,42,81,50,73);Fill(Color.Lerp(C("#96ad6d"),C("#79b95d"),f),true);
            Start(51,66);Curve(62,Mathf.Lerp(58,57,f),72,Mathf.Lerp(68,49,f),72,Mathf.Lerp(64,48,f));Curve(75,77,58,78,51,66);Fill(Color.Lerp(C("#90a667"),C("#70aa56"),f),true);
            // The pink head hangs down when dry and stands upright after a splash.
            float hx=Mathf.Lerp(30,42,f),hy=Mathf.Lerp(49,34,f);
            p.strokeColor=Color.Lerp(C("#b57981"),C("#c57390"),f);p.lineWidth=1.8f*s;
            Start(hx,hy-13);Curve(hx-15,hy-10,hx-13,hy+12,hx,hy+14);Curve(hx+12,hy+9,hx+12,hy-11,hx,hy-13);
            Fill(Color.Lerp(C("#e8a3ad"),C("#f49ab9"),f),true);
            Start(hx+1,hy-10);Curve(hx+9,hy-1,hx+7,hy+8,hx,hy+11);p.strokeColor=C("#cb7c96");p.lineWidth=1.2f*s;p.Stroke();
            Oval(hx-4,hy-5,3,5,C("#ffd9d3"));
            // Outline droplet = needs water. It disappears as the plant recovers.
            if(f<1)
            {
                float a=1-f,dx=besideFriend ? 0 : 35;p.lineWidth=2*s;p.strokeColor=new Color(.28f,.59f,.63f,a);
                Start(29+dx,11);Curve(26+dx,17,21+dx,20,21+dx,25);Curve(21+dx,35,37+dx,35,37+dx,25);Curve(37+dx,20,32+dx,17,29+dx,11);
                Fill(new Color(1,.98f,.91f,a),true);
                p.strokeColor=new Color(.52f,.79f,.81f,a);Start(25+dx,25);Curve(25+dx,28,27+dx,29,29+dx,29);p.Stroke();
            }
        }
    }
}
