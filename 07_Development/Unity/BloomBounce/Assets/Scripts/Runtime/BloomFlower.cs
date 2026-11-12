using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // The existing six pink petals/yellow centre, with a continuous unfurl instead of a sprite swap.
    public sealed class BloomFlower : VisualElement
    {
        public bool Spent { get; }
        public float Opening { get; private set; } = -1;
        readonly bool wateredOrigin;
        public BloomFlower(bool spent, bool wateredOrigin = false)
        {
            Spent=spent;this.wateredOrigin=wateredOrigin;
            pickingMode=PickingMode.Ignore;AddToClassList("bloom-flower-art");generateVisualContent+=Draw;
        }
        public void Pose(float value){Opening=Mathf.Clamp01(value);MarkDirtyRepaint();}
        static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out var color);return color;}
        void Draw(MeshGenerationContext context)
        {
            float s=Mathf.Min(contentRect.width,contentRect.height)/100f;if(s<=0)return;
            var p=context.painter2D;float t=Opening>=0?Opening:Spent?1:0;
            Vector2 V(float x,float y)=>contentRect.center+new Vector2(x-50,y-50)*s;
            void Start(float x,float y){p.BeginPath();p.MoveTo(V(x,y));}
            void Line(float x,float y)=>p.LineTo(V(x,y));
            void Curve(float ax,float ay,float bx,float by,float x,float y)=>p.BezierCurveTo(V(ax,ay),V(bx,by),V(x,y));
            void Fill(Color color,bool edge=false){p.ClosePath();p.fillColor=color;p.Fill();if(edge)p.Stroke();}
            void Oval(float x,float y,float rx,float ry,float angle,Color color,bool edge=false)
            {
                float ca=Mathf.Cos(angle),sa=Mathf.Sin(angle);p.BeginPath();
                for(int i=0;i<=40;i++){float a=i*Mathf.PI/20,dx=Mathf.Cos(a)*rx,dy=Mathf.Sin(a)*ry;var point=V(x+ca*dx-sa*dy,y+sa*dx+ca*dy);if(i==0)p.MoveTo(point);else p.LineTo(point);}Fill(color,edge);
            }
            p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;
            Oval(50,90,22,4,0,C("#526e371c"));
            float sway=Opening>=0?Mathf.Sin(t*Mathf.PI)*1.8f:0;
            float hx=(Opening>=0&&wateredOrigin?Mathf.Lerp(42,50,t):50)+sway,hy=36;
            p.strokeColor=C("#61954a");p.lineWidth=6*s;Start(50,87);Curve(50,69,52,53,hx,43);p.Stroke();
            p.strokeColor=C("#5b8c43");p.lineWidth=1.1f*s;
            Start(49,74);Curve(34,76,25,67,24,58);Curve(38,58,47,62,49,74);Fill(C("#79a951"),true);
            Start(52,65);Curve(54,54,67,53,74,49);Curve(75,61,64,70,52,65);Fill(C("#82b35a"),true);
            p.strokeColor=C("#b6d284");p.lineWidth=1.1f*s;Start(31,64);Curve(36,69,43,70,46,72);p.Stroke();Start(56,63);Line(67,57);p.Stroke();
            // Each lobe opens a fraction after its neighbour, preserving the familiar silhouette.
            for(int i=0;i<6;i++)
            {
                float k=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-i*.025f)/.82f));
                float a=-Mathf.PI/2+i*Mathf.PI/3;
                float r=13*k+(Opening>=0?Mathf.Sin(k*Mathf.PI)*1.2f:0);
                float x=hx+Mathf.Cos(a)*r,y=hy+Mathf.Sin(a)*r;
                float rotation=Mathf.Lerp((i-2.5f)*.025f,a+Mathf.PI/2,k);
                p.strokeColor=C("#d889aa");p.lineWidth=.9f*s;
                Oval(x,y,Mathf.Lerp(5.7f,12.8f,k),Mathf.Lerp(14.8f,16,k),rotation,C(i%2==0?"#ed9cba":"#f3adc7"),true);
                if(k>.25f)Oval(x-2,y-5,3.5f,5,rotation,new Color(1,.89f,.92f,.32f*k));
            }
            float centre=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.88f,t));
            if(centre>0)
            {
                Oval(hx,hy+1,10.8f*centre,10.8f*centre,0,C("#d9a844"));
                Oval(hx,hy,10.2f*centre,10.2f*centre,0,C("#f5cf68"));
                Oval(hx-3,hy-3,4.1f*centre,2.8f*centre,-.3f,C("#ffe69a"));
                for(int i=0;i<5;i++){float a=i*Mathf.PI*.4f;Oval(hx+Mathf.Cos(a)*6*centre,hy+Mathf.Sin(a)*6*centre,.7f*centre,.7f*centre,0,C("#ddb052"));}
            }
            if(Opening>=0 && t>.22f && t<.95f)
            {
                float fade=Mathf.Sin(Mathf.InverseLerp(.22f,.95f,t)*Mathf.PI);
                for(int i=0;i<5;i++)
                {
                    float a=i*Mathf.PI*.4f-.7f,r=Mathf.Lerp(24,35,t),x=hx+Mathf.Cos(a)*r,y=hy+Mathf.Sin(a)*r,d=(i%2==0?2.4f:1.6f)*fade;
                    p.strokeColor=new Color(.97f,.79f,.32f,fade);p.lineWidth=1.4f*s;Start(x-d,y);Line(x+d,y);p.Stroke();Start(x,y-d);Line(x,y+d);p.Stroke();
                }
            }
        }
    }
}
