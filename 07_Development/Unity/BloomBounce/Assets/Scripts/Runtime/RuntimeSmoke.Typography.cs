#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;
namespace BloomBounce
{
    public sealed partial class RuntimeSmoke
    {
        static float Luminance(Color c)
        {
            float Linear(float v)=>v<=.04045f?v/12.92f:Mathf.Pow((v+.055f)/1.055f,2.4f);
            return .2126f*Linear(c.r)+.7152f*Linear(c.g)+.0722f*Linear(c.b);
        }
        static float Contrast(Color a,Color b)=>(Mathf.Max(Luminance(a),Luminance(b))+.05f)/(Mathf.Min(Luminance(a),Luminance(b))+.05f);
        void CheckType()
        {
            foreach(var text in game.Root.Query<TextElement>().ToList())
            {
                if(string.IsNullOrEmpty(text.text) || !text.visible || text.resolvedStyle.display==DisplayStyle.None || text.worldBound.width<=0 || text.worldBound.height<=0)continue;
                var font=text.resolvedStyle.unityFontDefinition.font;
                Require(font!=null && font.name.StartsWith("NotoSans-"),"The same clear family reaches every text control: "+text.name+" / "+text.text+" / "+font?.name);
                // Auto-height labels use tight glyph bounds; a full-font line box is larger.
                // Enforce line-box fit where the UI actually constrains height, not on those labels.
                bool fixedBox=text is Button || text.name=="status" || text.name.StartsWith("piece-explanation-") || text.ClassListContains("bud-label") || text.ClassListContains("occupied-bud-letter");
                if(fixedBox)
                {
                    var size=text.MeasureTextSize(text.text,text.contentRect.width,VisualElement.MeasureMode.Exactly,0,VisualElement.MeasureMode.Undefined);
                    Require(size.y<=text.contentRect.height+1,"Text fits at the real phone size: "+text.name+" / "+text.text+" needs "+size.y+" but has "+text.contentRect.height);
                }
            }
        }
        void CheckCurrentSymbols()
        {
            var b=game.Campaign.Board;var s=game.Campaign.State;
            foreach(var current in b.currents)
            {
                var pet=s.pets.FirstOrDefault(p=>s.Active(p)&&Point.Same(p,current));
                var node=pet==null?game.Root.Q("tile-"+current.x+"-"+current.y):game.Root.Q("pet-"+pet.id);
                var symbol=node.Q<BoardSymbol>();
                Require(symbol!=null && symbol.Kind==current.dir,"Current direction remains readable independently of the text font.");
            }
            foreach(var id in s.saved)
            {
                var home=b.pets.First(p=>p.id==id).home;
                Require(game.Root.Q("tile-"+home.x+"-"+home.y).Q<BoardSymbol>()?.Kind=="check","A completed home retains its visible checkmark.");
            }
        }
        IEnumerator RunTypography(bool includeInspection = true)
        {
            yield return RunIntro();game.Campaign.data.reducedMotion=true;
            var background=new Color32(200,216,172,255);
            foreach(PieceAccent accent in Enum.GetValues(typeof(PieceAccent)))
                Require(Contrast(GardenTypography.AccentColor(accent),background)>=4.5f,"Heading colour remains readable on the darker board background: "+accent);
            foreach(var size in new[]{new Vector2Int(360,640),new Vector2Int(390,844),new Vector2Int(430,932)})
            {
                PreviewSize(size.x,size.y);yield return Settle();
                for(int index=0;index<24;index++)
                {
                    PrepareLevelForChecks(index);game.Retry();yield return Settle();
                    if(index==0 && size.x==360)yield return Capture("type-first-board");
                    Layout();CheckBoardLabels();CheckType();CheckCurrentSymbols();
                    if(size.x==390 && (index==0||index==12||index==23))yield return Capture("type-level-"+(index+1));
                }
                foreach(var fixture in new[]{Tuple.Create(0,"Pip","Pip"),Tuple.Create(2,"Nori","Nori"),Tuple.Create(12,"Nori","Mallow")})
                {
                    PrepareLevelForChecks(fixture.Item1);game.Retry();yield return Settle();
                    var target=game.Root.Q("pet-"+fixture.Item2);PointerDown(target);yield return new WaitForSecondsRealtime(.58f);yield return null;
                    CheckExplanation();CheckType();
                    var title=game.Root.Q<Label>("piece-explanation-name");var body=game.Root.Q<Label>("piece-explanation-text");
                    Require(title.text==fixture.Item3 && title.resolvedStyle.color!=body.resolvedStyle.color,"Character name is coloured bold, with a neutral readable explanation.");
                    Require(Contrast(title.resolvedStyle.color,background)>=4.5f,"Actual heading colour has sufficient contrast.");
                    if(size.x==390)yield return Capture("type-"+fixture.Item3.ToLowerInvariant());
                    PointerUp(target.worldBound.center);PointerDown(target);PointerUp(target.worldBound.center);yield return null;
                }
                game.ShowOptions();yield return Settle();CheckType();if(size.x==390)yield return Capture("type-settings");game.CloseOverlay();
                game.ShowLevelInfo();yield return Settle();CheckType();if(size.x==390)yield return Capture("type-info");game.CloseOverlay();
                game.ShowLevelPicker();yield return Settle();Submit(game.Root.Q<Button>("level-picker-toggle"));yield return Settle();CheckPicker();CheckType();if(size.x==390)yield return Capture("type-level-picker");game.CloseOverlay();
                game.ShowChallengeEntry();yield return Settle();CheckType();game.CloseOverlay();
            }
            checks.Add("Noto Sans family and unclipped text across all 24 initial gardens at three phone sizes, intro, settings, info, level picker and challenge entry; actual Pip/Nori/Mallow coloured-bold holds; all accent colours exceed 4.5:1 against the board.");
            PreviewSize(390,844);yield return Settle();
            foreach(int index in new[]{10,23})
            {
                PrepareLevelForChecks(index);game.Retry();game.Campaign.data.reducedMotion=false;yield return Settle();
                var path=new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;
                foreach(var move in path){game.PlayBud(move);yield return WaitForTurn();CheckCurrentSymbols();CheckType();}
                Require(game.Campaign.State.outcome=="won","Actual current routes still win with vector rule symbols.");
                if(index==10)yield return Capture("type-completed-homes");
            }
            checks.Add("Animated current routes at levels 11/24 complete; direction markers and home checks remain independent of font glyph coverage.");
            if (includeInspection) yield return RunInspection();
        }
    }
}
#endif
