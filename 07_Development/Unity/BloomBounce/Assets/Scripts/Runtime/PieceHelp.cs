using System.Linq;
using BloomBounce.Core;

namespace BloomBounce
{
    public static class PieceHelp
    {
        public const string HowTo = "Hold a character or garden piece to learn what it does. Tap anywhere to close.";
        public static string Flower(Level b, GameState s, Bud bud)
        {
            string text;
            int remaining = Rules.Charges(bud) - s.used.Count(id => id == bud.id);
            if (bud.bell)
            {
                if (Rules.Spent(s, bud)) text = "Honey spill " + bud.id + " · Sticky honey! Avoid landing here.";
                else text = "Honey pot " + bud.id + " · Brings friends 2 squares away, in its row or column, 1 square closer.";
            }
            else if (Rules.Spent(s, bud)) text = (bud.echo ? "Full rose " : "Open flower ") + bud.id + " · Fully open. Avoid landing here.";
            else if (Rules.NeedsWater(bud) && !s.watered.Contains(bud.id)) text = "Thirsty bud " + bud.id + " · Needs water. Bloom beside pond " + bud.id + " to wake it.";
            else if (bud.echo) text = remaining == 1 ? "Half-open rose " + bud.id + " · Open fully to push friends beside it 1 square away." : "Rose " + bud.id + " · Opens halfway, then fully. Each step pushes friends beside it 1 square away.";
            else text = "Bud " + bud.id + " · " + (bud.thirsty ? "Watered! " : "") + "Pushes friends beside it 1 square away.";
            var leaf = b.plates.FirstOrDefault(p => Point.Same(p,bud));
            if (leaf != null && !Rules.Spent(s, bud)) text += " Keep a friend here to open Gate " + leaf.link + ".";
            return text;
        }
        public static string Terrain(Level b, GameState s, Point point)
        {
            var owner = b.pets.FirstOrDefault(p => Point.Same(p.home,point));
            if (owner != null) return owner.id + "'s home · Only " + owner.id + " can finish here.";
            var pond = b.ponds.FirstOrDefault(p => Point.Same(p,point));
            if (pond != null)
            {
                if (b.lilies.Any(p => Point.Same(p,point)) && !s.sunk.Contains(point.Key))
                    return "Lily · Land here to " + WaterAction(b, pond.waters) + ". Sinks when you leave.";
                return "Pond " + pond.waters + " · Bloom beside it to " + WaterAction(b, pond.waters) + ". Unsafe to land in.";
            }
            if (b.rocks.Any(p => Point.Same(p,point))) return "Stone · Blocks movement. Your friend stays in place.";
            var flow = b.currents.FirstOrDefault(p => Point.Same(p,point));
            if (flow != null) return "Current · Carries friends 1 square " + flow.dir + " after each move.";
            var gate = b.gates.FirstOrDefault(p => Point.Same(p,point));
            if (gate != null) return "Gate " + gate.link + " · " + (Rules.GateOpen(b,s,gate) ? "Open: a friend is on Leaf " + gate.link + ". It closes when they leave." : "Stand a friend on Leaf " + gate.link + " to open. It closes when they leave.");
            var leaf = b.plates.FirstOrDefault(p => Point.Same(p,point));
            return leaf == null ? null : "Leaf switch " + leaf.link + " · Stand a friend here to open Gate " + leaf.link + ". Step off and it closes.";
        }
        static string WaterAction(Level b, string id) => "water bud " + id;
        public static string PotUnavailable(Level b, GameState s, Bud pot)
        {
            if (Rules.Spent(s, pot)) return "Pot " + pot.id + " is empty. Choose another move.";
            if (s.pets.Any(p => s.Active(p) && Point.Same(p, pot))) return "Move your friend off pot " + pot.id + " before opening it.";
            return "Place a friend 2 squares from pot " + pot.id + " in its row or column.";
        }
        public static string FailureReason(Level b, GameState s)
        {
            if (s.bad.Count == 0) return s.reason == "No usable buds remain. Undo or retry." ? "No moves remain. Undo or retry." : s.reason;
            var bad = s.bad[0];
            // Keep the deterministic core/old-save reasons intact; translate their presentation.
            if (bad.reason.Contains("open flower") && b.buds.Any(v => v.bell && v.x == bad.x && v.y == bad.y && Rules.Spent(s, v)))
                return bad.id + " landed in sticky honey.";
            return bad.reason;
        }
        public static string Friend(Level b, GameState s, Pet friend, Point shown)
        {
            if (s.bad.Any(p => p.id == friend.id)) return friend.id + " · Oops! Wrong landing. Tap Undo.";
            if (s.outcome == "failed") return friend.id + (s.bad.Count > 0 ? " · A friend needs help. Tap Undo." : " · No moves left. Undo or retry.");
            string text = friend.id + " · Bring me to the " + CompanionLook.HomeColor(friend.id,b.number) + " home.";
            var leaf = b.plates.FirstOrDefault(p => Point.Same(p,shown));
            if (leaf != null) return friend.id + " · I'm pressing Leaf " + leaf.link + ". Gate " + leaf.link + " stays open while I stay here.";
            if (b.lilies.Any(p => Point.Same(p,shown)) && !s.sunk.Contains(shown.Key)) return text + " This lily sinks when I leave.";
            var flow = b.currents.FirstOrDefault(p => Point.Same(p,shown));
            if (flow != null) return text + " I drift 1 square " + flow.dir + " after each move.";
            var bud = b.buds.FirstOrDefault(p => Point.Same(p,shown));
            if (bud != null)
            {
                if (Rules.NeedsWater(bud) && !s.watered.Contains(bud.id))
                    return friend.id + " · I'm on thirsty bud " + bud.id + ". Water " + bud.id + ", then move me to free it.";
                if (Rules.NeedsWater(bud))
                    return friend.id + " · Bud " + bud.id + " has water. Move me off it before blooming " + bud.id + ".";
                if (bud.echo) return friend.id + " · Move me off rose " + bud.id + (s.used.Contains(bud.id) ? " to open it fully." : " to open its outer petals.");
                return text + (bud.bell ? " Move me to open pot " : " Move me to use bud ") + bud.id + ".";
            }
            return text;
        }
    }
}
