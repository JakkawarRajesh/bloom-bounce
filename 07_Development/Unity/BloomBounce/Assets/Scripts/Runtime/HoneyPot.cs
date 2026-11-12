using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // Presentation of the legacy `bell` rule. Keep that serialized flag for old saves/codes.
    public sealed class HoneyPot : VisualElement
    {
        public bool Spent { get; }
        public float Opening { get; private set; } = -1;
        public HoneyPot(bool spent)
        {
            Spent = spent;
            pickingMode = PickingMode.Ignore;
            AddToClassList("honey-pot-art");
            generateVisualContent += Draw;
        }
        public void Pose(float progress) { Opening = Mathf.Clamp01(progress); MarkDirtyRepaint(); }
        static Color ColorOf(string hex) { ColorUtility.TryParseHtmlString(hex, out var color); return color; }
        void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float s = Mathf.Min(contentRect.width, contentRect.height) / 100f;
            if (s <= 0) return;
            bool spill = Spent && Opening < 0, tilt = false;
            Vector2 V(float x, float y)
            {
                if (tilt) { float dx=x-49, dy=y-78; x=49+dx*.976f+dy*.218f; y=78-dx*.218f+dy*.976f; }
                return new Vector2(x,y)*s;
            }
            void Start(float x,float y) { p.BeginPath();p.MoveTo(V(x,y)); }
            void Line(float x,float y) => p.LineTo(V(x,y));
            void Curve(float ax,float ay,float bx,float by,float x,float y) => p.BezierCurveTo(V(ax,ay),V(bx,by),V(x,y));
            void Fill(string color, bool outline = false)
            { p.ClosePath();p.fillColor=ColorOf(color);p.Fill();if(outline){p.strokeColor=ColorOf("#a77e40");p.Stroke();} }
            void Oval(float x,float y,float rx,float ry,string color)
            {
                p.BeginPath();for(int i=0;i<40;i++){float a=i*Mathf.PI/20;var point=V(x+Mathf.Cos(a)*rx,y+Mathf.Sin(a)*ry);if(i==0)p.MoveTo(point);else p.LineTo(point);}Fill(color);
            }
            p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;p.lineWidth=2.3f*s;
            Oval(51,89,34,6,"#596c3c28");
            if(spill)
            {
                Start(28,81);Curve(18,76,12,82,19,87);Curve(10,94,39,96,51,90);
                Curve(67,97,92,93,88,85);Curve(96,79,70,76,57,81);Fill("#e7ae3f",true);
                Oval(72,86,9,2,"#ffe49c");Oval(17,96,3,2,"#e7ae3f");tilt=true;
            }
            Start(31,35);Curve(31,46,17,47,19,65);Curve(19,82,25,88,48,88);
            Curve(72,88,80,83,80,66);Curve(81,49,67,46,67,35);Fill("#ffcf72",true);
            Start(24,70);Curve(28,85,39,86,50,86);Curve(68,86,76,82,77,71);Curve(63,76,40,78,24,70);Fill("#efb65f");
            Start(30,36);Line(68,36);Line(68,44);Curve(63,50,60,43,56,48);Line(56,54);
            Curve(55,61,47,61,47,54);Line(47,47);Curve(40,50,33,47,30,43);Fill("#e8a63b");
            Oval(49,66,15,15,"#fff0bf");
            Start(49,54);Curve(47,60,41,64,42,69);Curve(43,77,57,77,57,69);Curve(57,64,52,59,49,54);Fill("#d49b36");
            Oval(46,68,2,3,"#ffe4a1");Oval(28,55,3,8,"#fff1bd");
            Oval(49,35,20,6,"#c38940");
            if(Opening>=0 || spill)Oval(49,35,15,3.5f,"#704e2c");
            if(!spill)
            {
                float lift=Opening<0?0:Mathf.SmoothStep(0,8,Opening);
                Start(31,27-lift);Line(67,27-lift);Curve(73,27-lift,73,37-lift,67,37-lift);
                Line(31,37-lift);Curve(25,37-lift,25,27-lift,31,27-lift);Fill("#c69c61",true);
                Oval(49,27-lift,21,4,"#e9c084");
                Start(48,25-lift);Curve(39,12-lift,56,8-lift,64,12-lift);Curve(65,22-lift,57,27-lift,48,25-lift);Fill("#91b871",true);
                p.strokeColor=ColorOf("#62885b");p.lineWidth=1.5f*s;
                Start(46,28-lift);Curve(49,22-lift,53,19-lift,59,16-lift);p.Stroke();
            }
        }
    }

    // Brief scent wisps travel only along the rule's affected rows/columns.
    public sealed class HoneyScent : VisualElement
    {
        readonly Vector2 source;
        readonly List<Vector2> targets;
        readonly float cell;
        float progress;
        public HoneyScent(Vector2 source, List<Vector2> targets, float cell)
        {
            this.source=source;this.targets=targets;this.cell=cell;
            name="honey-scent";pickingMode=PickingMode.Ignore;
            style.position=Position.Absolute;style.left=0;style.top=0;style.right=0;style.bottom=0;
            generateVisualContent+=Draw;
        }
        public void Pose(float value) { progress=Mathf.Clamp01(value);MarkDirtyRepaint(); }
        void Draw(MeshGenerationContext context)
        {
            var p=context.painter2D;p.lineCap=LineCap.Round;p.lineWidth=Mathf.Max(1.3f,cell*.025f);
            p.strokeColor=new Color(.75f,.54f,.22f,Mathf.Sin(progress*Mathf.PI)*.85f);
            foreach(var target in targets)
            {
                Vector2 direction=(target-source).normalized,normal=new Vector2(-direction.y,direction.x);
                for(int i=0;i<3;i++)
                {
                    float travel=Mathf.Repeat(progress*.9f+i*.21f,1);
                    Vector2 at=Vector2.Lerp(source,target,travel)+normal*(Mathf.Sin(travel*Mathf.PI*2+i)*cell*.1f);
                    p.BeginPath();p.MoveTo(at);
                    p.BezierCurveTo(at-direction*cell*.07f-normal*cell*.10f,at-direction*cell*.14f-normal*cell*.10f,at-direction*cell*.21f);
                    p.Stroke();
                }
            }
        }
    }
}
