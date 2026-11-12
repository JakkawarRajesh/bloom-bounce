#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class RuntimeSmoke
    {
        void CheckCompanionArt()
        {
            var b=game.Campaign.Board;
            foreach(var friend in b.pets)
            {
                string expected=friend.id=="Pip"?"pip":b.number<=12?"nori":"mallow";
                var face=game.Root.Q<PetFace>("face-"+friend.id.ToLowerInvariant());
                if(face!=null) Require(face.ArtKey==expected && face.DisplayName==(expected=="mallow"?"Mallow":friend.id),"Correct companion for chapter, including replay: level "+b.number);
                var home=game.Root.Q("tile-"+friend.home.x+"-"+friend.home.y).Q<Image>(className:"home-image");
                Require(home.image==ArtBank.Get(expected+"-home"),"Matching chapter companion home: level "+b.number);
            }
            if(!game.Busy)
                foreach(var bud in b.buds.Where(v=>!v.bell && (!v.thirsty || Rules.Spent(game.Campaign.State,v))))
                {
                    if (bud.echo)
                    {
                        var rose=game.Root.Q("bud-"+bud.id).Q<RoseBloom>();
                        int stage=game.Campaign.State.used.Count(id=>id==bud.id);
                        Require(rose!=null && rose.Stage==stage && rose.Opening==-1 && rose.Unfurled==stage*.5f,"Rose keeps its saved opening stage after repaint.");
                    }
                    else
                    {
                        var flower=game.Root.Q("bud-"+bud.id).Q<BloomFlower>();
                        Require(flower!=null && flower.Spent==Rules.Spent(game.Campaign.State,bud) && flower.Opening==-1,"Ordinary flower has the true available/spent appearance.");
                    }
                }
        }
        IEnumerator WaitForTurn()
        {
            float limit=Time.realtimeSinceStartup+5;
            while(game.Busy && Time.realtimeSinceStartup<limit)yield return null;
            Require(!game.Busy,"Animated turn finishes within five seconds.");
            yield return null;yield return null;
        }
        IEnumerator RunMallow()
        {
            while(!game.Ready){game.Intro?.FinishForBackground();yield return null;}
            game.Campaign.data.reducedMotion=true;
            foreach(var size in new[]{new Vector2Int(360,640),new Vector2Int(390,844),new Vector2Int(430,932)})
            {
                PreviewSize(size.x,size.y);yield return Settle();
                foreach(int index in new[]{11,12,23,11})
                {
                    PrepareLevelForChecks(index);game.Retry();yield return Settle();Layout();CheckBoardLabels();
                    var face=game.Root.Q<PetFace>("face-nori");face.Pose(0,true);
                    string expected=index<12?"nori":"mallow";
                    Require(face.image==ArtBank.Get(expected),"Actual companion sprite matches selected chapter.");
                    if(size.x==390)yield return Capture("companion-level-"+(index+1));
                    if(index==12)
                    {
                        yield return HoldAndCheck(game.Root.Q("pet-Nori"),size.x==390?"mallow-hold":null,null,"Mallow");
                        var home=game.Campaign.Board.pets.First(p=>p.id=="Nori").home;
                        yield return HoldAndCheck(game.Root.Q("tile-"+home.x+"-"+home.y),size.x==390?"mallow-home-hold":null,"Only Mallow","Mallow's home");
                        Require(!game.Root.Q<Label>("status").text.Contains("Nori"),"Level 13 uses Mallow in player-facing status.");
                    }
                }
            }
            checks.Add("Nori and teal home through level 12; Mallow and lavender home in levels 13/24; replay 12 restores Nori; actual holds, no overlaps or scrolling at 360x640, 390x844, 430x932.");

            PrepareLevelForChecks(12);game.Retry();yield return Settle();
            var mallow=game.Root.Q<PetFace>("face-nori");
            mallow.Pose(3.53f,false);Require(mallow.image==ArtBank.Get("mallow-half"),"Mallow half blink.");
            mallow.Pose(3.60f,false);Require(mallow.image==ArtBank.Get("mallow-blink"),"Mallow closed blink.");
            mallow.Pose(3.60f,true);Require(mallow.image==ArtBank.Get("mallow"),"Reduced motion keeps Mallow's eyes open.");
            foreach(var move in InvalidLandingPath(game.Campaign.Board,"Nori")){game.PlayBud(move);yield return null;yield return null;}
            mallow=game.Root.Q<PetFace>("face-nori");
            Require(mallow!=null && mallow.Sad,"An actual bad landing changes Mallow's expression.");
            mallow.Pose(0,true);Require(mallow.image==ArtBank.Get("mallow-sad"),"Wrong landing renders Mallow's sad art.");
            Require(!game.Root.Q<Label>("status").text.Contains("Nori"),"Failure text uses the current companion name.");
            mallow.Pose(3.53f,false);Require(mallow.image==ArtBank.Get("mallow-sad-half"),"Sad half blink.");
            mallow.Pose(3.60f,false);Require(mallow.image==ArtBank.Get("mallow-sad-blink"),"Sad closed blink.");
            yield return Capture("mallow-sad-landing");
            game.Undo();yield return Settle();Require(!game.Root.Q<PetFace>("face-nori").Sad,"Undo restores happy Mallow.");
            checks.Add("Mallow open/half/closed and sad poses; real wrong landing and Undo recovery; reduced-motion eyes.");

            game.Campaign.data.earned.RemoveAll(id=>game.Campaign.levels.Skip(12).Any(l=>l.id==id));
            PrepareLevelForChecks(12);game.Retry();game.PlayBud(new Solver(game.Campaign.Board).NextBloom(game.Campaign.State));yield return Settle();
            string key=Rules.Key(game.Campaign.State);int moves=game.Campaign.Current.moves.Count;
            game.SendMessage("OnApplicationPause",true);yield return ReopenFromDisk();yield return Settle();
            Require(game.Campaign.Board.number==13 && Rules.Key(game.Campaign.State)==key && game.Campaign.Current.moves.Count==moves,"Existing internal IDs retain exact chapter-two saved moves on cold reopen.");
            CheckCompanionArt();checks.Add("Cold reopen preserves chapter-two puzzle state and displays Mallow from legacy internal Nori IDs.");

            PreviewSize(390,844);PrepareLevelForChecks(0);game.Retry();yield return Settle();
            string id=new Solver(game.Campaign.Board).NextBloom(game.Campaign.State);
            game.Campaign.data.reducedMotion=false;game.PlayBud(id);yield return null;
            var flower=game.Root.Q("bud-"+id).Q<BloomFlower>();
            Require(flower!=null && flower.Opening>=0 && flower.Opening<1,"Bloom begins as a closed bud and unfolds continuously.");
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"flower-opening-early.png"));
            yield return new WaitForSecondsRealtime(.22f);
            Require(flower.Opening>0 && flower.Opening<1,"Petals pass through intermediate poses.");
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"flower-opening-middle.png"));
            yield return WaitForTurn();CheckBoardLabels();yield return Capture("flower-opening-finished");
            game.Undo();game.PlayBud(id);yield return null;game.Undo();yield return Settle();
            flower=game.Root.Q("bud-"+id).Q<BloomFlower>();
            Require(!game.Busy && flower!=null && !flower.Spent && flower.Opening==-1,"Undo mid-unfurl restores the actual closed bud, no lingering sparkle.");
            game.PlayBud(id);yield return null;game.Retry();yield return Settle();CheckCompanionArt();
            Require(!game.Busy && game.Campaign.Current.moves.Count==0,"Retry cancels flower animation.");
            game.Campaign.data.reducedMotion=true;game.PlayBud(id);yield return null;yield return null;
            Require(!game.Busy && game.Root.Q("bud-"+id).Q<BloomFlower>().Opening==-1,"Reduced motion immediately renders the correct settled flower.");
            checks.Add("Real bloom early/middle/open frames; Undo and Retry during unfurl; reduced-motion settled state.");

            // Exercise a real winning route containing both opening steps of a rose.
            PrepareLevelForChecks(20);game.Retry();yield return Settle();
            var solver=new Solver(game.Campaign.Board);int echoes=0,firstCharges=0;
            foreach(string move in solver.Solve(game.Campaign.State).path)
            {
                bool echo=game.Campaign.Board.buds.First(b=>b.id==move).echo;
                game.Campaign.data.reducedMotion=!echo;game.PlayBud(move);
                if(echo)
                {
                    yield return null;Require(game.Root.Q("bud-"+move).Q<RoseBloom>()?.Opening>=0,"Each rose stage visibly unfolds.");
                    yield return WaitForTurn();echoes++;
                    var bud=game.Campaign.Board.buds.First(b=>b.id==move);var view=game.Root.Q("bud-"+move).Q<RoseBloom>();
                    Require(view.Opening==-1 && view.Spent==Rules.Spent(game.Campaign.State,bud) && view.Unfurled==(view.Spent?1f:.5f),"Rose stays half-open after the first step, fully open after the second.");
                    if(!view.Spent)firstCharges++;
                }
                else {yield return null;yield return null;}
            }
            Require(echoes>=2 && firstCharges>0 && game.Campaign.State.outcome=="won","Rose route includes both opening stages.");
            checks.Add("Real level 21 rose route: bud to half-open to full rose, no re-closing, route wins.");
            yield return RunRosePersistence();
        }
    }
}
#endif
