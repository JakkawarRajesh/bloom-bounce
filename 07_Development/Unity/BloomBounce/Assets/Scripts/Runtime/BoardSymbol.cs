using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // Gameplay arrows/checkmarks are drawings, so changing a text font cannot lose a rule symbol.
    public sealed class BoardSymbol : VisualElement
    {
        public string Kind { get; }
        public BoardSymbol(string kind,string styleClass)
        {
            Kind=kind;pickingMode=PickingMode.Ignore;AddToClassList(styleClass);generateVisualContent+=Draw;
        }
        void Draw(MeshGenerationContext context)
        {
            var p=context.painter2D;float s=Mathf.Min(contentRect.width,contentRect.height)/24f;
            Vector2 V(float x,float y)
            {
                var v=new Vector2(x-12,y-12);
                if(Kind=="up")v=new Vector2(v.y,-v.x);
                else if(Kind=="down")v=new Vector2(-v.y,v.x);
                else if(Kind=="left")v=-v;
                return contentRect.center+v*s;
            }
            p.strokeColor=resolvedStyle.color;p.lineWidth=(Kind=="check"?2.6f:2.2f)*s;
            p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;p.BeginPath();
            if(Kind=="check") {p.MoveTo(V(5,12));p.LineTo(V(10,17));p.LineTo(V(19,7));}
            else {p.MoveTo(V(5,12));p.LineTo(V(19,12));p.MoveTo(V(13,6));p.LineTo(V(19,12));p.LineTo(V(13,18));}
            p.Stroke();
        }
    }
}
