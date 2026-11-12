using System;
using System.Collections.Generic;
using System.Linq;

namespace BloomBounce.Core
{
    // Rules v7: ponds water plants only; legacy echo flags are two-stage roses.
    public static class Rules
    {
        public static GameState Initial(Level b) => new GameState { pets = b.pets.Select(p => p.Clone()).ToList() };
        public static int Charges(Bud bud) => bud.echo ? 2 : 1;
        public static bool NeedsWater(Bud bud) => bud.thirsty && !bud.bell;
        public static bool Spent(GameState s, Bud bud) => s.used.Count(id => id == bud.id) >= Charges(bud);
        public static bool Affects(Bud bud, Pet pet) => bud.bell ? (bud.x == pet.x || bud.y == pet.y) && Point.Distance(bud, pet) == 2 : Point.Distance(bud, pet) == 1;
        public static bool GateOpen(Level b, GameState s, Link gate) => (b.plates ?? new Link[0]).Any(l => l.link == gate.link && s.pets.Any(p => s.Active(p) && Point.Same(p, l)));
        public static bool Usable(Level b, GameState s, string id)
        {
            var bud = b.buds.FirstOrDefault(v => v.id == id);
            return bud != null && (!NeedsWater(bud) || s.watered.Contains(id)) && s.outcome == "playing" && !Spent(s, bud)
                && !s.pets.Any(p => s.Active(p) && Point.Same(p, bud)) && s.pets.Any(p => s.Active(p) && Affects(bud, p));
        }
        static void Water(Level b, GameState s, Pond pond, string phase)
        {
            if (pond == null || string.IsNullOrEmpty(pond.waters) || s.watered.Contains(pond.waters)) return;
            var plant = b.buds.FirstOrDefault(v => v.id == pond.waters && NeedsWater(v));
            if (plant == null) return;
            s.watered.Add(pond.waters); s.watered.Sort(StringComparer.Ordinal);
            s.events.Add(new TurnEvent { type = "water", phase = phase, id = pond.waters, from = pond.Copy(), to = plant.Copy() });
        }
        static void Phase(Level b, GameState s, Func<Pet, Point> delta, string kind)
        {
            var before = s.pets.Select(p => p.Clone()).ToList();
            s.pets = s.pets.Select(p => {
                if (!s.Active(p)) return p;
                var d = delta(p); if (d == null) return p;
                var to = p.Clone(); to.x += d.x; to.y += d.y;
                if ((b.gates ?? new Link[0]).Any(g => Point.Same(g, to) && !GateOpen(b, s, g))) { s.events.Add(new TurnEvent { type = "gate-stop", phase = kind, id = p.id, x = to.x, y = to.y }); return p; }
                if (b.rocks.Any(r => Point.Same(r, to))) { s.events.Add(new TurnEvent { type = "stop", phase = kind, id = p.id, x = to.x, y = to.y }); return p; }
                s.events.Add(new TurnEvent { type = kind, id = p.id, from = p.Copy(), to = to.Copy() }); return to;
            }).ToList();
            foreach (var p in before.Where(s.Active))
            {
                var now = s.pets.First(q => q.id == p.id);
                if (!Point.Same(p, now) && b.lilies.Any(l => Point.Same(l, p)) && !s.sunk.Contains(p.Key))
                { s.sunk.Add(p.Key); s.events.Add(new TurnEvent { type = "sink", x = p.x, y = p.y }); }
            }
            foreach (var p in s.pets.Where(s.Active))
            {
                string reason = "";
                if (p.x < 0 || p.y < 0 || p.x >= b.size || p.y >= b.size) reason = p.id + " would leave the garden.";
                else if (b.ponds.Any(v => Point.Same(v, p)) && (!b.lilies.Any(v => Point.Same(v, p)) || s.sunk.Contains(p.Key))) reason = p.id + " landed in uncovered pond water.";
                else if (b.buds.Any(v => Spent(s, v) && Point.Same(v, p))) reason = p.id + " landed on an open flower.";
                else if (b.pets.Any(q => q.id != p.id && Point.Same(q.home, p))) reason = p.id + " cannot enter " + b.pets.First(q => q.id != p.id && Point.Same(q.home, p)).id + "'s home. Match each friend to their own home.";
                else if (s.pets.Any(q => q.id != p.id && s.Active(q) && Point.Same(q, p))) reason = p.id + " collided with a friend.";
                else if (s.pets.Any(q => q.id != p.id && s.Active(q) && Point.Same(p, before.First(v => v.id == q.id)) && Point.Same(q, before.First(v => v.id == p.id)))) reason = p.id + " crossed head-on with a friend.";
                if (reason.Length > 0) s.bad.Add(new Failure { id = p.id, x = p.x, y = p.y, phase = kind, reason = reason });
            }
            if (s.bad.Count == 0) foreach (var p in s.pets.Where(s.Active))
                if (!Point.Same(p, before.First(q => q.id == p.id))) Water(b, s, b.ponds.FirstOrDefault(v => Point.Same(v, p)), kind);
            foreach (var p in s.pets.Where(s.Active).ToArray())
                if (Point.Same(p, p.home) && !s.bad.Any(v => v.id == p.id)) { s.saved.Add(p.id); s.events.Add(new TurnEvent { type = "rescue", id = p.id }); }
            s.saved.Sort(StringComparer.Ordinal); s.sunk.Sort(StringComparer.Ordinal); s.bad.Sort((a, c) => string.CompareOrdinal(a.id, c.id));
            if (s.bad.Count > 0) { s.outcome = "failed"; s.reason = string.Join(" ", s.bad.Select(v => v.reason)); }
            s.frames.Add(new Frame { phase = kind, pets = s.pets.Select(p => p.Clone()).ToList(), saved = new List<string>(s.saved), sunk = new List<string>(s.sunk), bad = new List<Failure>(s.bad) });
        }
        public static GameState Step(Level b, GameState s, string id)
        {
            if (!Usable(b, s, id)) return s;
            var bud = b.buds.First(v => v.id == id); var n = s.Clone();
            n.used.Add(id); n.reason = "";
            foreach (var pond in b.ponds) if (Point.Distance(pond, bud) == 1) Water(b, n, pond, "bloom");
            Phase(b, n, p => Affects(bud, p) ? (bud.bell ? new Point((bud.x - p.x) / 2, (bud.y - p.y) / 2) : new Point(p.x - bud.x, p.y - bud.y)) : null, "push");
            if (n.outcome != "failed") Phase(b, n, p => {
                var c = b.currents.FirstOrDefault(v => Point.Same(v, p));
                if (c == null) return null;
                switch (c.dir) { case "up": return new Point(0, -1); case "right": return new Point(1, 0); case "down": return new Point(0, 1); case "left": return new Point(-1, 0); default: throw new InvalidOperationException("Unknown current direction"); }
            }, "drift");
            if (n.outcome != "failed")
            {
                if (n.saved.Count == b.pets.Length) n.outcome = "won";
                else if (!b.buds.Any(v => Usable(b, n, v.id))) { n.outcome = "failed"; n.reason = "No usable buds remain. Undo or retry."; }
            }
            return n;
        }
        public static GameState Replay(Level b, IEnumerable<string> moves)
        {
            if (moves == null) return null;
            var list = moves.ToList(); if (list.Count > b.buds.Sum(Charges)) return null;
            var s = Initial(b);
            foreach (var id in list) { var n = Step(b, s, id); if (ReferenceEquals(n, s)) return null; s = n; }
            return s;
        }
        public static string Key(GameState s) => string.Join(";", s.pets.OrderBy(p => p.id, StringComparer.Ordinal).Select(p => p.id + ":" + p.Key)) + "|" + string.Join(",", s.used.OrderBy(v => v, StringComparer.Ordinal)) + "|" + string.Join(",", s.watered.OrderBy(v => v, StringComparer.Ordinal)) + "|" + string.Join(",", s.saved.OrderBy(v => v, StringComparer.Ordinal)) + "|" + string.Join(",", s.sunk.OrderBy(v => v, StringComparer.Ordinal)) + "|" + s.outcome;
        public static List<string> Validate(Level b)
        {
            var e = new List<string>();
            if (b == null || b.size < 3 || b.size > 6) { e.Add("Board size must be 3-6."); return e; }
            if (b.buds == null || b.pets == null || b.ponds == null || b.rocks == null || b.lilies == null || b.currents == null) { e.Add("Missing level arrays."); return e; }
            Func<Point, bool> bounds = p => p != null && p.x >= 0 && p.y >= 0 && p.x < b.size && p.y < b.size;
            foreach (var group in new IEnumerable<Point>[] { b.buds, b.pets, b.ponds, b.rocks, b.lilies, b.currents, b.gates ?? new Link[0], b.plates ?? new Link[0] })
            { if (group.Any(p => !bounds(p))) e.Add("Out of bounds."); if (group.Where(p => p != null).Select(p => p.Key).Distinct().Count() != group.Count()) e.Add("Duplicate position."); }
            if (e.Count > 0) return e;
            if (b.buds.Length == 0 || b.pets.Length == 0) e.Add("Need buds and friends.");
            if (b.buds.Any(p => string.IsNullOrEmpty(p.id)) || b.buds.Select(p => p.id).Distinct().Count() != b.buds.Length || b.pets.Any(p => string.IsNullOrEmpty(p.id)) || b.pets.Select(p => p.id).Distinct().Count() != b.pets.Length) e.Add("Invalid IDs.");
            if (b.currents.Any(c => !new[] { "up", "right", "down", "left" }.Contains(c.dir))) e.Add("Invalid current.");
            var solid = b.rocks.Concat<Point>(b.ponds).Concat(b.currents).Concat(b.gates ?? new Link[0]).ToArray();
            if (solid.Select(p => p.Key).Distinct().Count() != solid.Length) e.Add("Overlapping terrain.");
            if (b.lilies.Any(l => !b.ponds.Any(p => Point.Same(l, p)))) e.Add("Lily requires pond.");
            if (b.ponds.Any(p => !string.IsNullOrEmpty(p.waters) && !b.buds.Any(v => v.id == p.waters && NeedsWater(v)))) e.Add("A pond must water a thirsty plant.");
            if (b.buds.Any(v => NeedsWater(v) && !b.ponds.Any(p => p.waters == v.id))) e.Add("Thirsty bud requires pond.");
            if (b.buds.Any(v => v.bell && v.thirsty)) e.Add("Honey pots cannot require water.");
            if (b.buds.Any(v => solid.Any(p => Point.Same(v, p)))) e.Add("Bud needs ground.");
            if (b.pets.Any(v => !bounds(v.home) || solid.Any(p => Point.Same(p, v.home)) || b.buds.Any(p => Point.Same(p, v.home)))) e.Add("Home needs free ground.");
            if (b.pets.Any(v => b.rocks.Any(p => Point.Same(p, v)) || (b.ponds.Any(p => Point.Same(p, v)) && !b.lilies.Any(p => Point.Same(p, v))) || Point.Same(v, v.home))) e.Add("Invalid start.");
            if (b.pets.Any(v => b.pets.Any(q => q.id != v.id && Point.Same(v, q.home)))) e.Add("Start in foreign home.");
            if (b.pets.All(v => v.home != null) && b.pets.Select(v => v.home.Key).Distinct().Count() != b.pets.Length) e.Add("Homes must be distinct.");
            var gates = b.gates ?? new Link[0]; var plates = b.plates ?? new Link[0];
            if (gates.Concat(plates).Any(p => string.IsNullOrEmpty(p.link))) e.Add("Missing gate/leaf link.");
            if (gates.Any(g => !plates.Any(p => p.link == g.link)) || plates.Any(p => !gates.Any(g => p.link == g.link))) e.Add("Gate and leaf need matching links.");
            if (plates.Any(v => solid.Any(p => Point.Same(v, p)) || b.pets.Any(p => Point.Same(p.home, v)))) e.Add("Leaf needs ordinary ground.");
            if (b.pets.Any(p => gates.Any(g => Point.Same(p, g)))) e.Add("Start inside gate.");
            if (b.buds.Any(v => v.bell && v.echo)) e.Add("A flower cannot be both bell and echo.");
            return e;
        }
    }
    public sealed class Solver
    {
        readonly Level board;
        readonly Dictionary<string, Solution> memo = new Dictionary<string, Solution>();
        public Solver(Level board) { this.board = board; }
        readonly Dictionary<string, string> hintMoves = new Dictionary<string, string>();
        // Hints need one safe next move, not a count of every winning sequence.
        // Keep this cache separate so the exhaustive solver remains the validation oracle.
        public string NextBloom(GameState s)
        {
            if (s.outcome != "playing") return null;
            string key = Rules.Key(s);
            if (hintMoves.TryGetValue(key, out var cached)) return cached;
            hintMoves[key] = null;
            foreach (var bud in board.buds)
            {
                if (!Rules.Usable(board, s, bud.id)) continue;
                var next = Rules.Step(board, s, bud.id);
                if (next.outcome == "won" || next.outcome == "playing" && NextBloom(next) != null)
                { hintMoves[key] = bud.id; return bud.id; }
            }
            return null;
        }
        public Solution Solve(GameState s)
        {
            if (s.outcome == "won") return new Solution { count = 1, min = 0, max = 0, path = new List<string>() };
            if (s.outcome == "failed") return new Solution();
            var key = Rules.Key(s); if (memo.TryGetValue(key, out var known)) return known;
            if (memo.Count > 100000) throw new InvalidOperationException("Solver validation budget exceeded.");
            var r = new Solution(); memo[key] = r;
            foreach (var bud in board.buds)
            {
                var next = Rules.Step(board, s, bud.id); if (ReferenceEquals(next, s)) continue;
                var tail = Solve(next); if (tail.count == 0) continue;
                r.count += tail.count;
                if (r.min < 0 || tail.min + 1 < r.min) { r.min = tail.min + 1; r.path = new List<string> { bud.id }; r.path.AddRange(tail.path); }
                r.max = Math.Max(r.max, tail.max + 1);
            }
            return r;
        }
    }
}
