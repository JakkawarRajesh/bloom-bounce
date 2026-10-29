using System.Collections.Generic;
using System.Linq;
using BloomBounce.Core;

namespace BloomBounce
{
    public static class LevelGuide
    {
        public sealed class Card
        {
            public string art, title, text;
            public Card(string art, string title, string text) { this.art = art; this.title = title; this.text = text; }
        }
        public static string FocusTitle(Level b)
        {
            switch (b.number)
            {
                case 1: return "Your first bloom";
                case 2: return "New · Ponds & thirsty buds";
                case 3: return "New · Two friends, one bloom";
                case 4: return "New · Helpful stones";
                case 7: return "New · Lily crossings";
                case 9: return "New challenge · Two ponds";
                case 10: return "New · River currents";
                case 11: return "New challenge · A second arrow";
                default: return "This garden’s challenge";
            }
        }
        public static string FocusText(Level b)
        {
            switch (b.number)
            {
                case 1: return "A bloom pushes Pip away by one square. Before tapping, look at the square where Pip will land.";
                case 2: return "Bloom directly beside the pond to water its matching thirsty bud. That bud can then bloom when a friend is beside it.";
                case 3: return "A single flower pushes every friend beside it at the same time. Pip and Nori each need their own named home.";
                case 4: return "A stone can hold one friend safely in place while a shared bloom moves the other. The bloom is still used.";
                case 5: return "A friend may stand on a closed bud, but you cannot bloom it while occupied. Think about which flower you will need later.";
                case 6: return "A friend who reaches home stops taking part. Make sure the other friend still has a way forward before saying goodbye.";
                case 7: return "Landing on a lily keeps a friend safe and waters the pond’s matching bud. The lily sinks as soon as that friend leaves.";
                case 8: return "Both friends share the same flowers and one-use lily. Plan a safe route for each before using the crossing.";
                case 9: return "Each pond waters a different bud. Match the Water letter to the flower letter; one ripple cannot water both.";
                case 10: return "After the bloom pushes finish, a friend on an arrow drifts one square in its direction. Check both the push and the drift.";
                case 11: return "Landing on another arrow does not move a friend again immediately. The next successful bloom triggers that next arrow step.";
                default: return "Use ponds, the stone, the lily and the current together. Check both friends’ landings and keep useful closed buds for later.";
            }
        }
        public static IEnumerable<Card> Cards(Level b)
        {
            yield return new Card("pip-home", "The goal", b.pets.Length == 1 ? "Bring Pip to Pip’s home. There is no timer." : "Bring Pip and Nori to their own named homes. Another friend’s home is never a safe landing.");
            yield return new Card("bud", "Tap beside a friend", "Choose an unused, unoccupied bud directly above, below, left or right of a friend. Every adjacent friend is pushed one square away.");
            yield return new Card("flower", "Every bloom is used once", "Closed buds are safe to stand on. Open flowers block landings. Avoid the garden edge and collisions; Undo and Retry are always free.");
            if (b.ponds.Length > 0) yield return new Card("pond", "Ponds wake thirsty buds", "A bloom directly beside a pond makes a ripple. The Water letter names the bud it waters. A thirsty bud cannot bloom before it is watered. Uncovered water is unsafe.");
            if (b.rocks.Length > 0) yield return new Card("rock", "Stones hold a friend", "A stone blocks a push or drift into its square. That friend stays safely in place; the bloom still opens and other friends can move.");
            if (b.lilies.Length > 0) yield return new Card("lily", "One-use lily crossing", "Landing on the lily is safe and makes a watering ripple. It sinks when the friend leaves, leaving uncovered water.");
            if (b.currents.Length > 0) yield return new Card(null, "One arrow step per bloom", "After all pushes, every friend on an arrow drifts one square. A second arrow waits for another successful bloom. A failed or ignored tap does not trigger a current.");
        }
    }
}
