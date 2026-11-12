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
        void CheckOccupiedBuds()
        {
            if (game.Busy || game.Campaign.State.outcome != "playing") return;
            var b = game.Campaign.Board; var s = game.Campaign.State;
            var board = game.Root.Q("garden");
            foreach (var pet in s.pets.Where(s.Active))
            {
                var bud = b.buds.FirstOrDefault(v => Point.Same(v, pet));
                var node = board.Q("pet-" + pet.id); var peek = node.Q<OccupiedBud>();
                Require((peek != null) == (bud != null), "Only a friend actually standing on a bud has an occupied-bud view.");
                if (bud == null) continue;
                Require(peek.Id == bud.id && peek.Dry == (bud.thirsty && !s.watered.Contains(bud.id)), "Covered buds retain their identity and true water state.");
                Require(peek.Letter.text == bud.id && peek.resolvedStyle.visibility == Visibility.Visible && peek.Art.resolvedStyle.opacity == 1, "Occupied buds are visible from the first frame, including their letter.");
                if (peek.Art is Image picture)
                    Require(picture.image == ArtBank.Get(Rules.Spent(s,bud) ? "flower" : peek.Dry ? "thirsty" : "bud"), "Covered bud art is dry, fresh or spent according to the real state.");
                if (peek.Art is ThirstyBud thirsty)
                    Require(thirsty.Watered == !peek.Dry && thirsty.Freshness == (peek.Dry ? 0 : 1), "The exposed thirsty bud keeps its correct posture.");
                if (peek.Art is BloomFlower flower)
                    Require(flower.Spent==Rules.Spent(s,bud) && flower.Opening==-1,"Covered ordinary flowers retain their settled bud/open state.");
                var face = node.Q<PetFace>().worldBound;
                // Eyes and smile in the approved sprites; the image rectangle includes transparent margins.
                var features = new Rect(face.x + face.width * .27f, face.y + face.height * .38f, face.width * .48f, face.height * .3f);
                Require(!features.Overlaps(peek.Letter.worldBound) && !features.Contains(peek.BlossomWorld), "The letter and water landing stay clear of " + pet.id + "'s face in level " + b.number + ".");
                Require(board.worldBound.Contains(peek.BlossomWorld), "The visible bud stays within the garden.");
            }
        }

        IEnumerator RunOccupiedBuds()
        {
            while (!game.Ready) yield return null;
            foreach (var size in new[] { new Vector2Int(360,640), new Vector2Int(390,844), new Vector2Int(430,932) })
            {
                PreviewSize(size.x,size.y); yield return Settle();
                PrepareLevelForChecks(4); game.Retry(); game.Campaign.data.reducedMotion = true; yield return Settle();
                Layout(); CheckBoardLabels(); CheckOccupiedBuds();
                Require(game.Root.Q<Label>("status").text.Contains("thirsty bud C"), "Level 5 explains the hidden relationship before the first move.");
                yield return Capture("occupied-start-" + size.x);
                yield return HoldAndCheck(game.Root.Q("pet-Pip"), size.x == 390 ? "occupied-thirsty-hold" : null, "thirsty bud C");
                int moves = game.Campaign.Current.moves.Count;
                var petNode = game.Root.Q("pet-Pip"); PointerDown(petNode); PointerUp(petNode.worldBound.center); yield return null;
                Require(game.Campaign.Current.moves.Count == moves, "Tapping a friend does not bloom the occupied flower.");

                game.PlayBud("A"); yield return Settle();
                game.Campaign.data.reducedMotion = false; game.PlayBud("B");
                float deadline = Time.realtimeSinceStartup + 5; bool sawWater = false, sawFresh = false;
                while (game.Busy && Time.realtimeSinceStartup < deadline)
                {
                    var board = game.Root.Q("garden");
                    var drop = board.Q("watering-drop"); var peek = board.Q<OccupiedBud>("occupied-bud-C");
                    if (drop != null && peek != null && peek.Art.worldBound.width > 0)
                    {
                        Vector2 destination = board.LocalToWorld((Vector2)drop.userData);
                        Require(Vector2.Distance(destination, peek.BlossomWorld) < 2, "Water targets the visible C bud, not Pip's centre.");
                        if (!sawWater && size.x == 390) ScreenCapture.CaptureScreenshot(Path.Combine(output,"occupied-water-flight.png"));
                        sawWater = true;
                    }
                    if (peek != null && !peek.Dry && peek.Art.worldBound.width > 0) sawFresh = true;
                    yield return null;
                }
                Require(!game.Busy && sawWater && sawFresh, "Water travels to C and visibly refreshes it before the turn ends.");
                yield return Settle(); CheckBoardLabels(); CheckOccupiedBuds();
                Require(Point.Same(game.Campaign.State.pets.First(p=>p.id=="Pip"),new Point(2,2)), "The rock still holds Pip on C while it is watered.");
                Require(game.Root.Q<Label>("status").text == "Bud C has water. Move Pip to free it.", "The watering result names the bud and explains its occupied state.");
                yield return Capture("occupied-watered-" + size.x);
                yield return HoldAndCheck(game.Root.Q("pet-Pip"), size.x == 390 ? "occupied-watered-hold" : null, "C has water");

                game.Undo(); yield return Settle();
                Require(game.Root.Q<OccupiedBud>("occupied-bud-C").Dry, "Undo restores the visible thirsty state.");
                game.Campaign.data.reducedMotion = true; game.PlayBud("B"); yield return Settle();
                Require(!game.Root.Q<OccupiedBud>("occupied-bud-C").Dry, "Reduced motion also shows C watered.");
                game.PlayBud("E"); yield return Settle();
                Require(game.Root.Q<OccupiedBud>("occupied-bud-C") == null && game.Root.Q("bud-C").Q(className:"bud-image").resolvedStyle.opacity == 1, "Leaving C restores the full ordinary bud; it never follows Pip.");
                yield return Capture("occupied-freed-" + size.x);
                game.PlayBud("C"); yield return Settle(); game.PlayBud("F"); yield return null;
                Require(game.Campaign.State.outcome == "won", "The original A-B-E-C-F route still wins.");
                game.Retry(); yield return Settle();
                Require(game.Campaign.Current.moves.Count == 0 && game.Root.Q<OccupiedBud>("occupied-bud-C").Dry, "Replay begins with the visible thirsty C again.");
            }
            checks.Add("Level 5 at three phone sizes: C visible before input, dry/wet hold copy, correct water destination, still-occupied explanation, Undo, reduced motion, free-bud reveal, original winning route and fresh replay.");
        }
    }
}
#endif
