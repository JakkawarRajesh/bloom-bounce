#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class RuntimeSmoke
    {
        // Use touch IDs for mobile gesture fixtures. Editor mouse hover/movement (ID 0)
        // must not masquerade as a player's finger during a synthetic long press.
        static void TouchPointer<T>(T e, int id = 1) where T : PointerEventBase<T>, new()
        {
            typeof(T).GetProperty("pointerId").SetValue(e, id);
            typeof(T).GetProperty("pointerType").SetValue(e, "touch");
        }
        void PointerDown(VisualElement target, int id = 1)
        {
            using (var e = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, button = 0, mousePosition = target.worldBound.center }))
            {
                TouchPointer(e, id);
                e.target = target.panel.Pick(target.worldBound.center) ?? target; target.SendEvent(e);
            }
        }
        void PointerUp(Vector2 at)
        {
            var board = game.Root.Q("garden");
            using (var e = PointerUpEvent.GetPooled(new Event { type = EventType.MouseUp, button = 0, mousePosition = at }))
            { TouchPointer(e); e.target = board; board.SendEvent(e); }
        }
        void DragPointer(Vector2 at)
        {
            var board = game.Root.Q("garden");
            using (var e = PointerMoveEvent.GetPooled(new Event { type = EventType.MouseDrag, button = 0, mousePosition = at }))
            { TouchPointer(e); e.target = board; board.SendEvent(e); }
        }
        void CancelPointer()
        {
            var board = game.Root.Q("garden");
            using (var e = PointerCancelEvent.GetPooled()) { TouchPointer(e); e.target = board; board.SendEvent(e); }
        }
        void CheckExplanation()
        {
            var label = game.Root.Q<Label>("piece-explanation-text");
            var inspector=(PieceInspector)typeof(BloomGame).GetField("pieceInspector",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(game);
            Require(label != null && label.text.Length > 10 && label.text.Length <= 115,"One concise piece explanation is visible. Level " + game.Campaign.Board.number + "; selected " + (game.Root.Q(className:"inspected-piece")?.name ?? "none") + "; body " + (label?.text ?? "missing") + "; focused " + FocusField.GetValue(game) + "; dismissal " + inspector.LastDismissal);
            var caption=game.Root.Q("piece-explanation-copy");
            var title=game.Root.Q<Label>("piece-explanation-name");
            var piece=game.Root.Q(className:"inspected-piece");
            Require(title != null && title.text.Length > 0,"The piece has a separate bold name.");
            Require(title.resolvedStyle.unityFontDefinition.font.name=="NotoSans-Bold" && label.resolvedStyle.unityFontDefinition.font.name=="NotoSans-Regular","Names use Noto Sans Bold; explanations use Noto Sans Regular.");
            var bound=caption.worldBound; var root=game.Root.worldBound;
            var pieceBound=piece.worldBound;
            Require(!bound.Overlaps(pieceBound),"The explanation never covers the selected piece.");
            float dx=Mathf.Max(0,Mathf.Max(bound.xMin-pieceBound.xMax,pieceBound.xMin-bound.xMax));
            float dy=Mathf.Max(0,Mathf.Max(bound.yMin-pieceBound.yMax,pieceBound.yMin-bound.yMax));
            Require(Mathf.Sqrt(dx*dx+dy*dy) <= 30,"The explanation stays close, with a short connector.");
            Require(bound.xMin >= root.xMin && bound.xMax <= root.xMax && bound.yMin >= root.yMin && bound.yMax <= root.yMax,"Explanation fits the phone.");
            var measured=label.MeasureTextSize(label.text,label.contentRect.width,VisualElement.MeasureMode.Exactly,0,VisualElement.MeasureMode.Undefined);
            Require(measured.y <= label.contentRect.height + 1,"The complete explanation fits without truncation.");
            Require(label.resolvedStyle.backgroundColor.a == 0 && game.Root.Q("level-info-dialog")==null,"Explanation is plain connected text, not a popup card.");
        }
        IEnumerator HoldAndCheck(VisualElement target, string capture = null, string contains = null, string expectedName = null)
        {
            string before=Rules.Key(game.Campaign.State);
            Vector2 at=target.worldBound.center;
            PointerDown(target); yield return new WaitForSecondsRealtime(.58f); yield return null;
            CheckExplanation(); Require(before==Rules.Key(game.Campaign.State),"Holding never spends a bloom.");
            if(expectedName!=null) Require(game.Root.Q<Label>("piece-explanation-name").text==expectedName,"Hold uses the current companion name: "+expectedName);
            if (contains != null) Require(game.Root.Q<Label>("piece-explanation-text").text.Contains(contains), "Explanation reflects the current piece state: "+contains);
            if(capture!=null) yield return Capture(capture);
            PointerUp(at); yield return null; yield return null;
            CheckExplanation(); Require(before==Rules.Key(game.Campaign.State),"Releasing a hold never blooms.");
            PointerDown(target); PointerUp(at); yield return null;
            Require(game.Root.Q("piece-explanation")==null && before==Rules.Key(game.Campaign.State),"The dismissing tap never blooms a flower under the explanation.");
            // Opening the standard level info also explains the gesture without a long rule list.
            game.ShowLevelInfo(); yield return null;
            Require(game.Root.Q("piece-explanation")==null,"Opening info dismisses the annotation.");
            Require(game.Root.Q<Label>("inspect-instruction").text==PieceHelp.HowTo,"Info teaches how to inspect a piece.");
            Require(game.Root.Query(className:"guide-card").ToList().Count==0,"No long list of piece rules to scroll through.");
            if(capture=="hold-level-1-0") yield return Capture("hold-instructions");
            game.CloseOverlay(); yield return null;
        }
        IEnumerator RunHoldReleaseChecks()
        {
            while(!game.Ready)yield return null;
            PreviewSize(360,640);yield return Settle();game.Campaign.data.reducedMotion=true;
            foreach(int index in new[]{6,20})
            {
                PrepareLevelForChecks(index);game.Retry();yield return Settle();
                for(int i=0;i<4;i++)
                {
                    var b=game.Campaign.Board;
                    var target=index==6 ? game.Root.Q("tile-"+b.lilies[0].x+"-"+b.lilies[0].y) : game.Root.Q("bud-"+b.buds.First(v=>v.echo).id);
                    yield return HoldAndCheck(target,"hold-release-"+index+"-"+i);
                    string before=Rules.Key(game.Campaign.State);
                    Vector2 away=target.worldBound.center+new Vector2(40,35);
                    PointerDown(target);yield return new WaitForSecondsRealtime(.58f);CheckExplanation();
                    game.LayoutWithinSafeArea(Screen.safeArea);yield return null;CheckExplanation();
                    DragPointer(away);yield return null;CheckExplanation();PointerUp(away);yield return null;yield return null;
                    CheckExplanation();Require(Rules.Key(game.Campaign.State)==before,"Drifting after a shown hold keeps the explanation and cannot spend a move.");
                    PointerDown(target);PointerUp(target.worldBound.center);yield return null;
                    Require(game.Root.Q("piece-explanation")==null && Rules.Key(game.Campaign.State)==before,"A subsequent tap dismisses without activating the flower.");
                }
            }
            checks.Add("Repeated hold/capture/release and post-hold finger drift keep explanations visible until a dismissing tap, without spending moves.");
        }
        IEnumerator RunInspection()
        {
            var release = RunHoldReleaseChecks(); while (release.MoveNext()) yield return release.Current;
            var features = RunGardenFeatures(); while (features.MoveNext()) yield return features.Current;
            var occupied = RunOccupiedBuds(); while (occupied.MoveNext()) yield return occupied.Current;
            while(!game.Ready) yield return null;
            game.Campaign.data.reducedMotion=true; game.Campaign.data.sound=false;
            foreach(var size in new[]{new Vector2Int(360,640),new Vector2Int(390,844),new Vector2Int(430,932)})
            {
                PreviewSize(size.x,size.y); yield return Settle();
                foreach(int index in new[]{0,1,3,6,9,12,16,20,23})
                {
                    PrepareLevelForChecks(index); game.Retry(); yield return Settle(); Layout(); CheckBoardLabels();
                    var b=game.Campaign.Board;
                    var nodes=new List<VisualElement>();
                    if(index==0) { nodes.Add(game.Root.Q("pet-Pip")); nodes.Add(game.Root.Q("tile-"+b.pets[0].home.x+"-"+b.pets[0].home.y)); }
                    if(index==1) { var v=b.ponds[0];nodes.Add(game.Root.Q("tile-"+v.x+"-"+v.y)); }
                    if(index==3) { var v=b.rocks[0];nodes.Add(game.Root.Q("tile-"+v.x+"-"+v.y)); }
                    if(index==6) { var v=b.lilies[0];nodes.Add(game.Root.Q("tile-"+v.x+"-"+v.y)); }
                    if(index==9) { var v=b.currents[0];nodes.Add(game.Root.Q("tile-"+v.x+"-"+v.y)); }
                    if(index==12) nodes.Add(game.Root.Q("bud-"+b.buds.First(v=>v.bell).id));
                    if(index==16)
                    {
                        var v=b.gates[0]; nodes.Add(game.Root.Q("tile-"+v.x+"-"+v.y));
                        var leaf=b.plates[0];var bud=b.buds.FirstOrDefault(x=>Point.Same(x,leaf));
                        nodes.Add(game.Root.Q(bud==null ? "tile-"+leaf.x+"-"+leaf.y : "bud-"+bud.id));
                    }
                    if(index==20) nodes.Add(game.Root.Q("bud-"+b.buds.First(v=>v.echo).id));
                    if(index==23) nodes.Add(game.Root.Q("pet-Nori"));
                    for(int i=0;i<nodes.Count;i++)
                        yield return HoldAndCheck(nodes[i],size.x==360 ? "hold-level-"+(index+1)+"-"+i : null);
                }
            }
            checks.Add("Short adjacent connectors and separate Noto Sans Bold names / regular descriptions; connected plain-text hold explanations for friends, homes, flowers, ponds/lilies, stones, currents, honey pots, switches/gates and echoes fit three phone sizes without spending moves; info teaches the gesture.");
            PreviewSize(360,640); PrepareLevelForChecks(0); game.Retry(); yield return Settle();
            string move=new Solver(game.Campaign.Board).NextBloom(game.Campaign.State);
            var flower=game.Root.Q<Button>("bud-"+move); Vector2 center=flower.worldBound.center;
            PointerDown(flower); yield return new WaitForSecondsRealtime(.08f); PointerUp(center); yield return Settle();
            Require(game.Campaign.Current.moves.Count==1 && game.Campaign.Current.moves[0]==move,"A short pointer tap blooms exactly once.");
            game.Undo(); yield return Settle();
            flower=game.Root.Q<Button>("bud-"+move);center=flower.worldBound.center;
            yield return HoldAndCheck(flower,"hold-flower");
            flower=game.Root.Q<Button>("bud-"+move);center=flower.worldBound.center;
            PointerDown(flower); DragPointer(center+new Vector2(60,30)); yield return new WaitForSecondsRealtime(.6f); PointerUp(center);
            Require(game.Campaign.Current.moves.Count==0 && game.Root.Q("piece-explanation")==null,"Dragging cancels without blooming or explaining.");
            PointerDown(flower); CancelPointer(); yield return new WaitForSecondsRealtime(.6f); PointerUp(center);
            Require(game.Campaign.Current.moves.Count==0 && game.Root.Q("piece-explanation")==null,"OS pointer cancellation never spends a move.");
            PointerDown(flower); PointerDown(flower,2); yield return new WaitForSecondsRealtime(.6f); PointerUp(center);
            Require(game.Campaign.Current.moves.Count==0 && game.Root.Q("piece-explanation")==null,"A second touch cancels the original gesture without blooming.");
            PointerDown(flower); yield return new WaitForSecondsRealtime(.6f); CheckExplanation();
            simulateForeground=false; game.SendMessage("OnApplicationFocus",false); yield return null;
            Require(game.Root.Q("piece-explanation")==null,"Focus loss closes the annotation.");
            game.SendMessage("OnApplicationFocus",true); simulateForeground=true; PointerUp(center);
            Require(game.Campaign.Current.moves.Count==0,"Returning from background cannot replay a held touch.");
            flower=game.Root.Q<Button>("bud-"+move);PointerDown(flower);yield return new WaitForSecondsRealtime(.6f);game.Retry();yield return Settle();
            Require(game.Root.Q("piece-explanation")==null && game.Campaign.Current.moves.Count==0,"Retry clears captured input and stale annotations.");
            Submit(game.Root.Q<Button>("bud-"+move));yield return Settle();
            Require(game.Campaign.Current.moves.Count==1,"Keyboard/controller submission still blooms.");
            game.Undo();yield return Settle();
            game.Hint();yield return Settle();
            Require(game.Root.Q<Label>("status").text=="Bloom "+move+" next.","Letter hints remain understandable without name captions.");
            yield return Capture("larger-pieces-hint");
            foreach (int index in new[] {12,10,20})
            {
                PrepareLevelForChecks(index); game.Retry(); yield return Settle();
                var route=new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;
                bool checkedState=false;
                foreach(string budId in route)
                {
                    game.PlayBud(budId); yield return null; yield return null;
                    var b=game.Campaign.Board; var current=game.Campaign.State;
                    if(current.outcome!="playing") continue;
                    VisualElement target=null; string expected=null;
                    if(index==12 && current.sunk.Count>0)
                    {
                        var tile=b.lilies.First(v=>current.sunk.Contains(v.Key));
                        target=game.Root.Q("tile-"+tile.x+"-"+tile.y);expected="Unsafe to land";
                    }
                    if(index==10)
                    {
                        var friend=current.pets.FirstOrDefault(v=>current.Active(v)&&b.currents.Any(c=>Point.Same(v,c)));
                        if(friend!=null){target=game.Root.Q("pet-"+friend.id);expected="I drift 1 square";}
                    }
                    if(index==20)
                    {
                        var bud=b.buds.FirstOrDefault(v=>v.echo && current.used.Count(id=>id==v.id)==1 && !current.pets.Any(v2=>current.Active(v2)&&Point.Same(v,v2)));
                        if(bud!=null){target=game.Root.Q("bud-"+bud.id);expected="Open fully";}
                    }
                    if(target==null)continue;
                    yield return HoldAndCheck(target,"hold-state-level-"+(index+1),expected);checkedState=true;break;
                }
                Require(checkedState,"Reached a live state for pond, occupied current or echo inspection.");
            }
            checks.Add("Descriptions update after a lily sinks, while a character rides a current, and while a rose is half-open.");
            checks.Add("Real UI pointer dispatch: one bloom per short tap; no bloom on hold/release, drag, cancellation, second touch or focus loss; Retry clears input; keyboard and direct hints still work.");
        }
    }
}
#endif
