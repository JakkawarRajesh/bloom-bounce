#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class RuntimeSmoke
    {
        string honeyForChecks;
        IEnumerator PrepareHoneyTurn()
        {
            game.Campaign.data.earned.RemoveAll(id => game.Campaign.levels.Skip(12).Any(level => level.id == id));
            PrepareLevelForChecks(12); game.Retry(); game.Campaign.data.reducedMotion=true;
            var solver=new Solver(game.Campaign.Board);
            for(int i=0;i<30;i++)
            {
                var id=solver.NextBloom(game.Campaign.State);
                Require(id!=null,"A winning route reaches a honey pot.");
                if(game.Campaign.Board.buds.First(b=>b.id==id).bell){honeyForChecks=id;yield return Settle();yield break;}
                game.PlayBud(id);yield return null;yield return null;
            }
            throw new InvalidOperationException("No honey-pot move reached.");
        }
        static List<string> StickyLandingPath(Level board)
        {
            var pending=new Queue<Tuple<GameState,List<string>>>();var visited=new HashSet<string>();
            pending.Enqueue(Tuple.Create(Rules.Initial(board),new List<string>()));
            while(pending.Count>0 && visited.Count<10000)
            {
                var item=pending.Dequeue();if(!visited.Add(Rules.Key(item.Item1)))continue;
                foreach(var bud in board.buds)
                {
                    var next=Rules.Step(board,item.Item1,bud.id);if(ReferenceEquals(next,item.Item1))continue;
                    var path=new List<string>(item.Item2){bud.id};
                    if(next.bad.Any(bad=>bad.reason.Contains("open flower") && board.buds.Any(p=>p.bell && p.x==bad.x && p.y==bad.y)))return path;
                    if(next.outcome=="playing")pending.Enqueue(Tuple.Create(next,path));
                }
            }
            return null;
        }
        IEnumerator RunHoney(bool includePrerequisites = true)
        {
            // Reuse the full real-UI route/lock suite and the hold gesture suite.
            if (includePrerequisites)
            {
                var polish=RunPolish();while(polish.MoveNext())yield return polish.Current;
                var inspection=RunInspection();while(inspection.MoveNext())yield return inspection.Current;
            }
            else
            {
                while (!game.Ready) { game.Intro?.FinishForBackground(); yield return null; }
            }
            PreviewSize(390,844);yield return Settle();
            yield return PrepareHoneyTurn();
            string id=honeyForChecks, before=Rules.Key(game.Campaign.State);
            game.Hint();yield return null;
            Require(game.Root.Q<Label>("status").text=="Open pot "+id+" next.","Honey hints say Open pot, not Bloom.");
            yield return HoldAndCheck(game.Root.Q("bud-"+id),"honey-pot-hold","Brings friends");
            yield return Capture("honey-garden-ready");
            game.Campaign.data.reducedMotion=false;game.Campaign.data.sound=true;game.Feedback.Apply(game.Campaign.data);
            var heard=new List<GardenCue>();Action<GardenCue> record=cue=>heard.Add(cue);game.Feedback.CuePlayed+=record;
            game.PlayBud(id);yield return new WaitForSecondsRealtime(.18f);
            Require(game.Busy && game.Root.Q("honey-scent")!=null,"Opening shows scent before the hop.");
            Require(game.Root.Q("bud-"+id).Q<HoneyPot>().Opening>0,"The lid lifts during the opening.");
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"honey-pot-opening.png"));yield return null;yield return null;
            float deadline=Time.realtimeSinceStartup+5;
            while(game.Busy && Time.realtimeSinceStartup<deadline)yield return null;
            Require(!game.Busy,"Honey animation finishes.");
            Require(heard.Contains(GardenCue.HoneyOpen) && !heard.Contains(GardenCue.Bloom),"A honey move uses the soft lid pop, not flower sparkle audio.");
            game.Feedback.CuePlayed-=record;
            Require(game.Root.Q("honey-scent")==null && game.Root.Q("bud-"+id).Q<HoneyPot>().Spent && game.Root.Q("bud-"+id).Q<HoneyPot>().Opening<0,"The finished pot has a spill and no lingering scent.");
            yield return HoldAndCheck(game.Root.Q("bud-"+id),"honey-spill-hold","Sticky honey");
            yield return Capture("honey-garden-used");
            string saved=Rules.Key(game.Campaign.State);var savedMoves=game.Campaign.Current.moves.ToArray();
            // Reopen follows the normal resume path; only this isolated save is used.
            game.Campaign.data.active=12;game.SendMessage("OnApplicationPause",true);
            yield return ReopenFromDisk();yield return Settle();
            Require(Rules.Key(game.Campaign.State)==saved && game.Campaign.Current.moves.SequenceEqual(savedMoves),"Used pots and moves survive reopening the isolated save.");
            game.Undo();yield return Settle();
            Require(Rules.Key(game.Campaign.State)==before && !game.Root.Q("bud-"+id).Q<HoneyPot>().Spent,"Undo restores the sealed pot and original positions.");
            game.Campaign.data.reducedMotion=false;game.PlayBud(id);yield return new WaitForSecondsRealtime(.1f);game.Undo();
            yield return new WaitForSecondsRealtime(.65f);
            Require(!game.Busy && game.Root.Q("honey-scent")==null && Rules.Key(game.Campaign.State)==before,"Undo during the scent cannot leave stale artwork or replay the move.");
            game.PlayBud(id);yield return new WaitForSecondsRealtime(.1f);game.Retry();yield return Settle();
            Require(!game.Busy && game.Root.Q("honey-scent")==null && game.Campaign.Current.moves.Count==0,"Retry cancels the opening and clears the scent.");
            checks.Add("Honey pot opening, scent, hop, sticky used state, correct audio/hint/hold copy, saved-state reopen, Undo and mid-animation cancellation passed.");

            PrepareLevelForChecks(16);game.Retry();game.Campaign.data.reducedMotion=true;yield return Settle();
            var dry=game.Campaign.Board.buds.First(b=>Rules.NeedsWater(b));
            var dryButton=game.Root.Q("bud-"+dry.id);
            yield return HoldAndCheck(dryButton,"honey-garden-thirsty-flower","Needs water");
            string unchanged=Rules.Key(game.Campaign.State);game.PlayBud(dry.id);yield return null;
            Require(Rules.Key(game.Campaign.State)==unchanged && game.Root.Q<Label>("status").text.Contains("thirsty"),"The thirsty flower waits for water.");
            var pond=game.Campaign.Board.ponds.First(p=>p.waters==dry.id);
            Require(!game.Campaign.Board.buds.Any(b=>b.bell && b.thirsty) && PieceHelp.Terrain(game.Campaign.Board,game.Campaign.State,pond).Contains("water bud "+dry.id),"Ponds water plants; honey pots are never water-gated.");
            var route=new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;
            foreach(var step in route){game.PlayBud(step);yield return null;yield return null;if(game.Campaign.State.watered.Contains(dry.id))break;}
            Require(game.Campaign.State.watered.Contains(dry.id) && game.Root.Q("bud-"+dry.id).Q<ThirstyBud>()!=null,"A real pond splash refreshes the linked flower.");
            yield return Capture("honey-garden-watered-flower");

            PrepareLevelForChecks(12);game.Retry();game.Campaign.data.reducedMotion=true;
            var wrong=StickyLandingPath(game.Campaign.Board);Require(wrong!=null,"A real garden has a reachable sticky landing.");
            foreach(var step in wrong){game.PlayBud(step);yield return null;yield return null;}
            Require(game.Campaign.State.outcome=="failed" && game.Root.Q<Label>("status").text.Contains("sticky honey"),"A spill landing explains honey, not an open flower.");
            yield return Capture("honey-sticky-landing");
            game.Undo();yield return null;Require(game.Campaign.State.outcome=="playing","A sticky landing can be undone.");
            checks.Add("Honey pots need no water; ponds water flowers. Sticky landings show the right failure message and are undoable.");
        }
    }
}
#endif
