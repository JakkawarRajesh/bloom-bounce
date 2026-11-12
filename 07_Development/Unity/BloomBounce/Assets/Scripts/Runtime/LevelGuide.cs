using System.Collections.Generic;
using System.Linq;
using BloomBounce.Core;

namespace BloomBounce
{
    public static class LevelGuide
    {
        static readonly string[] ShortNames = {
            "First bloom", "Pond detour", "Two friends", "Stone stop", "Stay a while", "Help a friend",
            "Lily crossing", "Twin paths", "Ripple chain", "River bend", "Ride the flow", "Home together",
            "Honey garden", "Ripple & honey", "Save a bloom", "Share a scent", "Leaf keeper", "Push & drift",
            "After you", "Gatekeeper", "Rose garden", "Full bloom", "Leaf & rose", "Grand finale"
        };
        public static string ShortName(Level level) => level.number >= 1 && level.number <= ShortNames.Length ? ShortNames[level.number - 1] : "Garden " + level.number;
        // Display names may change without changing the catalog IDs, revisions or challenge codes.
        public static string Intro(Level b) => b.number == 5 ? "Pip is standing on thirsty bud C. Water it, then free it." : b.number == 13 ? "Meet Mallow! Honey pots bring friends closer. Watch the sticky spills." : b.number == 20 ? "Check the gate, the current and both landings before each move." : CompanionLook.Text(b,b.intro);
        public static string DisplayName(Level b) => b.number == 13 ? "A sweet scent across the garden" : b.number == 14 ? "Ripple before the honey" : b.number == 16 ? "Two paths, one honey pot" : b.name;
        public static string Charm(Level b) => b.number == 13 ? "Honey explorer" : b.number == 16 ? "Sweet companion" : b.charm;
        public sealed class Card
        {
            public string art, title, text;
            public Card(string art, string title, string text) { this.art = art; this.title = title; this.text = text; }
        }
        public static string FocusTitle(Level b)
        {
            switch (b.number)
            {
                case 13: return "New - Honey pots";
                case 17: return "New - Leaf switches & vine gates";
                case 21: return "New - Two-stage roses";
                case 1: return "Your first bloom";
                case 2: return "New - Ponds & thirsty buds";
                case 3: return "New - Two friends, one bloom";
                case 4: return "New - Helpful stones";
                case 7: return "New - Lily crossings";
                case 9: return "New challenge - Two ponds";
                case 10: return "New - River currents";
                case 11: return "New challenge - A second arrow";
                default: return "This garden's challenge";
            }
        }
        public static string FocusText(Level b)
        {
            if (b.number == 13) return "Mallow joins Pip from this garden onward. Bring Mallow to the lavender home. Both friends follow the same movement rules. Open a honey pot to bring friends 2 squares away, in its row or column, 1 square closer. Avoid sticky spills.";
            if (b.number >= 13) return Intro(b);
            switch (b.number)
            {
                case 1: return "A bloom pushes Pip away by one square. Before tapping, look at the square where Pip will land.";
                case 2: return "Bloom directly beside the pond to water its matching thirsty bud. That bud can then bloom when a friend is beside it.";
                case 3: return "A single flower pushes every friend beside it at the same time. Pip and Nori each need their own home.";
                case 4: return "A stone can hold one friend safely in place while a shared bloom moves the other. The bloom is still used.";
                case 5: return "The small bud beside Pip is C, in the same square. It needs water from pond C. Water can reach it while Pip stands there, but he must move before C can bloom.";
                case 6: return "A friend who reaches home stops taking part. Make sure the other friend still has a way forward before saying goodbye.";
                case 7: return "Landing on a lily keeps a friend safe and waters the pond's matching bud. The lily sinks as soon as that friend leaves.";
                case 8: return "Both friends share the same flowers and one-use lily. Plan a safe route for each before using the crossing.";
                case 9: return "Each pond waters a different bud. Match the pond letter to the flower letter; one ripple cannot water both.";
                case 10: return "After the bloom pushes finish, a friend on an arrow drifts one square in its direction. Check both the push and the drift.";
                case 11: return "Landing on another arrow does not move a friend again immediately. The next successful bloom triggers that next arrow step.";
                default: return "Use ponds, the stone, the lily and the current together. Check both friends' landings and keep useful closed buds for later.";
            }
        }
        public static IEnumerable<Card> Cards(Level b)
        {
            yield return new Card("pip-home", "The goal", b.pets.Length == 1 ? "Bring Pip to Pip's home. There is no timer." : CompanionLook.Text(b,"Bring Pip and Nori to their own homes. Another friend's home is never a safe landing."));
            yield return new Card("bud", "Push beside a friend", b.buds.Any(v => v.echo) ? "Choose an unoccupied bud or half-open rose beside a friend. Each opening step pushes every adjacent friend one square away." : "Choose an unused, unoccupied ordinary bud directly above, below, left or right of a friend. Every adjacent friend is pushed one square away.");
            yield return new Card("flower", "Fully open flowers block landings", b.buds.Any(v => v.echo) ? "Closed buds and half-open roses are safe to stand on. Fully open flowers block landings. Avoid edges and collisions. Undo and Retry are free." : "Each bud blooms once. Closed buds are safe to stand on; open flowers block landings. Avoid edges and collisions. Undo and Retry are free.");
            if (b.buds.Any(v => v.bell)) yield return new Card("honey", "Honey pots invite friends closer", "Open an unoccupied pot once. Its scent brings every friend exactly two squares away in the same row or column one square closer. Adjacent and diagonal friends stay still. Stones and closed gates stop movement safely. A used pot leaves sticky honey: do not land there. Opening a pot triggers nearby ponds and currents too.");
            if ((b.gates ?? new Link[0]).Length > 0) yield return new Card("gate", "Hold the matching leaf", "Stand on Leaf 1 to open Gate 1. Gate state is checked before each push or current phase; arriving on a leaf opens the gate for the next phase. Leaving closes it for the next phase. A closed gate safely stops entry, but a friend already there can leave. A flower can grow on a leaf switch: the small leaf badge and number show the matching gate. The switch is held only by a friend standing there, not by the flower. Friends at home no longer hold leaves.");
            if (b.buds.Any(v => v.echo)) yield return new Card("rose", "One rose, two opening steps", "First, the outer petals open halfway (1/2). Next, the inner petals unfold fully (2/2). Each step pushes nearby friends and triggers water and currents. The rose stays half-open between moves. Friends can stand there until it opens fully; move them off before opening it. Save the final opening for later.");
            if (b.ponds.Length > 0) yield return new Card("pond", "Ponds wake thirsty buds", "A bloom directly beside a pond makes a ripple. The pond letter names the bud it waters. A thirsty bud cannot bloom before it is watered. Uncovered water is unsafe.");
            if (b.rocks.Length > 0) yield return new Card("rock", "Stones hold a friend", "A stone blocks a push or drift into its square. That friend stays safely in place; the bloom still opens and other friends can move.");
            if (b.lilies.Length > 0) yield return new Card("lily", "One-use lily crossing", "Landing on the lily is safe and makes a watering ripple. It sinks when the friend leaves, leaving uncovered water.");
            if (b.currents.Length > 0) yield return new Card(null, "One arrow step per bloom", "After all pushes, every friend on an arrow drifts one square. A second arrow waits for another successful bloom. A failed or ignored tap does not trigger a current.");
        }
    }
}
