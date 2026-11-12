using UnityEngine;
using UnityEngine.UIElements;
namespace BloomBounce
{
    // Code-native feature art. Character and cottage textures remain untouched.
    public sealed class GardenGlyph : VisualElement
    {
        readonly string kind; readonly bool on;
        public string Kind => kind;
        public bool Active => on;
        public GardenGlyph(string kind, bool on) { this.kind = kind; this.on = on; pickingMode = PickingMode.Ignore; AddToClassList("feature-glyph"); generateVisualContent += Draw; }
        void Draw(MeshGenerationContext c)
        {
            var p = c.painter2D; float s = Mathf.Min(contentRect.width, contentRect.height) / 100f;
            if (s <= 0) return;
            p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round; p.lineWidth = 3 * s;
            p.strokeColor = new Color(.29f, .43f, .29f);
            if (kind == "leaf-base" || kind == "leaf") {
                DrawSwitch(p,s,kind == "leaf-base");
            } else if (kind == "gate") {
                DrawGate(p,s);
            } else {
                p.fillColor = new Color(.69f,.55f,.82f); Oval(p,s,50,39,23,24);
                p.fillColor = new Color(1,.88f,.48f); Oval(p,s,42,37,4,4); Oval(p,s,58,37,4,4); Line(p,s,50,64,50,82);
            }
        }
        static Color C(string hex) { ColorUtility.TryParseHtmlString(hex,out var color);return color; }
        void DrawSwitch(Painter2D p,float s,bool baseOnly)
        {
            float top=baseOnly ? 74 : 50, press=on ? 5 : 0;
            p.fillColor=C("#526d3c25");Oval(p,s,50,92,39,5);
            p.fillColor=C("#9a865a");Tile(p,s,12,top+8,88,96);
            p.fillColor=on ? C("#e7cc79") : C("#c8b786");Tile(p,s,12,top+press,88,89+press);
            p.strokeColor=on ? C("#f6e29c") : C("#e7dcaf");p.lineWidth=2.2f*s;
            Line(p,s,20,top+press+2,80,top+press+2,86,top+press+8);
            if(baseOnly)
            {
                // A front-rim leaf stays visible below a character or a shared flower.
                p.fillColor=on ? C("#6f9d45") : C("#879a59");Oval(p,s,51,85+press,10,4);
                p.strokeColor=C("#e6edb7");p.lineWidth=1.4f*s;Line(p,s,44,88+press,57,82+press);
            }
            else
            {
                p.strokeColor=C("#56834a");p.lineWidth=2*s;p.fillColor=on ? C("#99c76c") : C("#9fbc70");
                p.BeginPath();p.MoveTo(new Vector2(30,73+press)*s);
                p.BezierCurveTo(new Vector2(29,47+press)*s,new Vector2(55,37+press)*s,new Vector2(73,40+press)*s);
                p.BezierCurveTo(new Vector2(73,63+press)*s,new Vector2(53,79+press)*s,new Vector2(30,73+press)*s);p.ClosePath();p.Fill();p.Stroke();
                p.strokeColor=C("#e1edb1");Line(p,s,31,76+press,62,48+press);Line(p,s,42,66+press,42,55+press);Line(p,s,50,59+press,62,59+press);
            }
            if(on)
            {
                p.strokeColor=C("#e8c65f");p.lineWidth=2*s;
                Line(p,s,7,81,7,89);Line(p,s,3,85,11,85);Line(p,s,93,78,93,86);Line(p,s,89,82,97,82);
            }
        }
        void DrawGate(Painter2D p,float s)
        {
            p.fillColor=C("#516a3825");Oval(p,s,50,90,39,6);
            if(on){p.fillColor=C("#f3df9c66");Oval(p,s,50,75,23,13);}
            p.strokeColor=C("#587c46");p.lineWidth=7*s;
            p.BeginPath();p.MoveTo(new Vector2(20,85)*s);p.LineTo(new Vector2(20,44)*s);
            p.BezierCurveTo(new Vector2(20,11)*s,new Vector2(80,11)*s,new Vector2(80,44)*s);p.LineTo(new Vector2(80,85)*s);p.Stroke();
            p.strokeColor=C("#a3ba6c");p.lineWidth=2*s;Line(p,s,19,80,19,45);
            // Two wooden doors visibly swing apart; an open arch has a clear centre.
            p.strokeColor=C("#96754e");p.lineWidth=2*s;
            if(!on)
            {
                p.fillColor=C("#dfbf7e");Tile(p,s,26,46,48,84);p.Stroke();Tile(p,s,52,46,74,84);p.Stroke();
                p.strokeColor=C("#b1915a");Line(p,s,32,51,32,79);Line(p,s,61,51,61,79);
                p.fillColor=C("#9c794a");Oval(p,s,44,64,2,3);Oval(p,s,56,64,2,3);
            }
            else
            {
                p.fillColor=C("#d1b47b");Tile(p,s,8,46,19,83);p.Stroke();Tile(p,s,81,46,92,83);p.Stroke();
            }
            p.fillColor=C("#8eaf61");Oval(p,s,21,37,12,6);Oval(p,s,79,45,11,6);Oval(p,s,33,23,10,5);
            p.fillColor=on ? C("#ffde7e") : C("#d3c995");Oval(p,s,50,20,7,7);
            p.fillColor=C("#fff2bd");Oval(p,s,48,18,2,2);
        }
        static void Tile(Painter2D p,float s,float left,float top,float right,float bottom)
        {
            p.BeginPath(); p.MoveTo(new Vector2(left+7,top)*s); p.LineTo(new Vector2(right-7,top)*s);
            p.LineTo(new Vector2(right,top+7)*s); p.LineTo(new Vector2(right,bottom-7)*s);
            p.LineTo(new Vector2(right-7,bottom)*s); p.LineTo(new Vector2(left+7,bottom)*s);
            p.LineTo(new Vector2(left,bottom-7)*s); p.LineTo(new Vector2(left,top+7)*s); p.ClosePath(); p.Fill();
        }
        static void Line(Painter2D p,float s,params float[] a) { p.BeginPath(); p.MoveTo(new Vector2(a[0],a[1])*s); for(int i=2;i<a.Length;i+=2)p.LineTo(new Vector2(a[i],a[i+1])*s);p.Stroke(); }
        static void Oval(Painter2D p,float s,float x,float y,float rx,float ry) { p.BeginPath();for(int i=0;i<40;i++){float a=i*Mathf.PI/20;var v=new Vector2(x+Mathf.Cos(a)*rx,y+Mathf.Sin(a)*ry)*s;if(i==0)p.MoveTo(v);else p.LineTo(v);}p.ClosePath();p.Fill(); }
    }
}
