#if UNITY_EDITOR || DEVELOPMENT_BUILD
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
        void CheckGardenFeatures()
        {
            if(game.Busy || game.Campaign.State.outcome != "playing")return;
            var b=game.Campaign.Board;var s=game.Campaign.State;var board=game.Root.Q("garden");
            foreach(var bud in b.buds.Where(v=>v.thirsty && !v.bell && !Rules.Spent(s,v)))
            {
                var art=board.Q("bud-"+bud.id).Q<ThirstyBud>();
                Require(art!=null && art.Watered==s.watered.Contains(bud.id),"Thirsty buds use the new artwork with the actual water state.");
                Require(art.Freshness==(art.Watered?1:0),"A settled thirsty bud has the correct dry or upright pose.");
            }
            foreach(var leaf in b.plates)
            {
                var flower=b.buds.FirstOrDefault(v=>Point.Same(v,leaf));
                var baseNode=board.Q(flower==null ? "tile-"+leaf.x+"-"+leaf.y : "bud-"+flower.id);
                var glyph=baseNode.Q<GardenGlyph>();
                var friend=s.pets.FirstOrDefault(v=>s.Active(v)&&Point.Same(v,leaf));
                Require(glyph!=null && glyph.Active==(friend!=null) && glyph.resolvedStyle.opacity==1,"The switch base remains visible and shows actual pressure, including under shared flowers.");
                var marker=friend==null ? baseNode.Q(className:"leaf-badge") : board.Q("pet-"+friend.id).Q(className:"leaf-badge");
                Require(marker!=null && marker.Q<Label>().text==leaf.link,"The switch number stays visible when a friend stands on it.");
                if(friend!=null)
                {
                    var face=board.Q("pet-"+friend.id).Q<PetFace>().worldBound;
                    var features=new Rect(face.x+face.width*.27f,face.y+face.height*.38f,face.width*.48f,face.height*.3f);
                    Require(!features.Overlaps(marker.worldBound),"A held switch's marker stays clear of the face.");
                }
            }
            foreach(var gate in b.gates)
            {
                var tile=board.Q("tile-"+gate.x+"-"+gate.y);var glyph=tile.Q<GardenGlyph>();
                Require(glyph!=null && glyph.Kind=="gate" && glyph.Active==Rules.GateOpen(b,s,gate),"Gate doors follow the actual matching switch, never the flower's bloom state.");
            }
        }
        IEnumerator RunGardenFeatures()
        {
            while(!game.Ready)yield return null;
            foreach(var size in new[]{new Vector2Int(360,640),new Vector2Int(390,844),new Vector2Int(430,932)})
            {
                PreviewSize(size.x,size.y);yield return Settle();PrepareLevelForChecks(1);game.Retry();yield return Settle();
                game.Campaign.data.reducedMotion=false;
                var bud=game.Campaign.Board.buds.First(v=>v.thirsty&&!v.bell);
                yield return HoldAndCheck(game.Root.Q("bud-"+bud.id),size.x==390?"thirsty-flower-hold":null,"Needs water");
                yield return Capture("thirsty-flower-dry-"+size.x);
                var route=new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;bool sawLift=false;
                foreach(var move in route)
                {
                    game.PlayBud(move);float deadline=Time.realtimeSinceStartup+5;
                    while(game.Busy && Time.realtimeSinceStartup<deadline)
                    {
                        var art=game.Root.Q("bud-"+bud.id).Q<ThirstyBud>();
                        if(art!=null && art.Watered && art.Freshness>0 && art.Freshness<1)sawLift=true;
                        yield return null;
                    }
                    Require(!game.Busy,"The watering turn finishes.");
                    if(game.Campaign.State.watered.Contains(bud.id))break;
                }
                yield return Settle();CheckGardenFeatures();Require(sawLift,"The thirsty flower lifts gradually as it receives water.");
                yield return Capture("thirsty-flower-fresh-"+size.x);
                game.Undo();yield return Settle();Require(!game.Root.Q("bud-"+bud.id).Q<ThirstyBud>().Watered,"Undo restores the droop and water cue.");
                game.Campaign.data.reducedMotion=true;

                foreach(int index in new[]{16,17})
                {
                    PrepareLevelForChecks(index);game.Retry();yield return Settle();CheckGardenFeatures();
                    var level=game.Campaign.Board;var gate=level.gates[0];
                    Require(!Rules.GateOpen(level,game.Campaign.State,gate),"The gate starts closed without pressure.");
                    yield return HoldAndCheck(game.Root.Q("tile-"+gate.x+"-"+gate.y),size.x==390?"leaf-gate-closed-hold-"+level.number:null,"closes when they leave");
                    yield return Capture("leaf-idle-"+level.number+"-"+size.x);
                    var winning=new Solver(level).Solve(game.Campaign.State).path;bool opened=false,closed=false;
                    foreach(string step in winning)
                    {
                        bool wasOpen=Rules.GateOpen(level,game.Campaign.State,gate);
                        game.PlayBud(step);yield return null;yield return null;CheckGardenFeatures();
                        bool nowOpen=Rules.GateOpen(level,game.Campaign.State,gate);
                        if(nowOpen && !opened)
                        {
                            opened=true;var leaf=level.plates.First(v=>v.link==gate.link);
                            var friend=game.Campaign.State.pets.First(v=>game.Campaign.State.Active(v)&&Point.Same(v,leaf));
                            if(!game.Campaign.State.events.Any(e=>e.type=="water")) Require(game.Root.Q<Label>("status").text.Contains("Gate "+gate.link+" is open"),"Opening the gate is explained immediately.");
                            yield return Capture("leaf-pressed-"+level.number+"-"+size.x);
                            yield return HoldAndCheck(game.Root.Q("pet-"+friend.id),size.x==390?"leaf-pressed-hold-"+level.number:null,"I'm pressing Leaf "+leaf.link);
                            string pressedKey=Rules.Key(game.Campaign.State);
                            game.Undo();yield return Settle();CheckGardenFeatures();Require(!Rules.GateOpen(level,game.Campaign.State,gate),"Undo releases the switch and closes its matching gate.");
                            game.PlayBud(step);yield return Settle();CheckGardenFeatures();Require(Rules.Key(game.Campaign.State)==pressedKey,"Replaying the move restores the same pressed switch and open gate.");
                        }
                        if(wasOpen && !nowOpen)
                        {
                            closed=true;
                            if(game.Campaign.State.outcome=="playing" && !game.Campaign.State.events.Any(e=>e.type=="water")) Require(game.Root.Q<Label>("status").text.Contains("Gate "+gate.link+" is closed"),"Releasing the switch explains why its gate closed.");
                        }
                    }
                    Require(opened && closed && game.Campaign.State.outcome=="won","A real winning route presses the switch, opens the gate, releases it and closes the gate.");
                    game.Retry();yield return Settle();CheckGardenFeatures();
                }
            }
            foreach(var level in game.Campaign.levels.Where(v=>v.gates.Length>0))
            {
                var locked=JsonUtility.FromJson<Level>(JsonUtility.ToJson(level));locked.plates=new Link[0];
                Require(new Solver(locked).Solve(Rules.Initial(locked)).count==0,"Level "+level.number+" cannot be won with its leaf switch disabled.");
            }
            checks.Add("Thirsty bud droop/drop cue, animated revival and Undo; real shared-leaf/gate opening and release, readable occupied markers and hold descriptions at three phone sizes. All levels 17–24 require their leaf switch to win.");
        }
    }
}
#endif
