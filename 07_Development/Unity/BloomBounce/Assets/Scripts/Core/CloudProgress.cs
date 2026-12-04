using System;
using System.Collections.Generic;
using System.Linq;

namespace BloomBounce.Core
{
    // Merge permanent rewards without concatenating incompatible puzzle histories.
    // The first result already accepted by the server is never replaced by a retry.
    public static class CloudProgress
    {
        public static SaveData Merge(Level[] levels, SaveData device, SaveData cloud)
        {
            var local = new Campaign(levels, device).data;
            if (cloud == null) return local;
            var remote = new Campaign(levels, cloud).data;
            var previousCards = new HashSet<string>(local.cards);
            local.earned = local.earned.Union(remote.earned).ToList();
            local.cards = local.cards.Union(remote.cards).ToList();
            local.unopenedCards = local.unopenedCards.Union(remote.cards.Where(c => !previousCards.Contains(c))).ToList();
            for (int i = 0; i < local.progress.Count; i++)
            {
                var a = local.progress[i]; var b = remote.progress[i];
                if (b.firstTry != FirstTry.Open)
                { a.firstTry = b.firstTry; a.gardenRating = b.gardenRating; }
                else if (a.firstTry == FirstTry.Open)
                {
                    a.attempt.moves = Math.Max(a.attempt.moves, b.attempt.moves);
                    a.attempt.hints = Math.Max(a.attempt.hints, b.attempt.hints);
                    a.attempt.undos = Math.Max(a.attempt.undos, b.attempt.undos);
                    a.attempt.seconds = Math.Max(a.attempt.seconds, b.attempt.seconds);
                    // Concurrent branches cannot produce a defensible first-attempt rating.
                    if (a.moves.Count > 0 && b.moves.Count > 0 &&
                        !a.moves.Take(b.moves.Count).SequenceEqual(b.moves) &&
                        !b.moves.Take(a.moves.Count).SequenceEqual(a.moves)) a.firstTry = FirstTry.Unavailable;
                }
            }
            return local;
        }

        public static string PlayerCode(string uid) => "BB-" + uid;
        public static bool TryPlayerId(string text, out string uid)
        {
            uid = (text ?? "").Trim();
            if (uid.StartsWith("BB-", StringComparison.OrdinalIgnoreCase)) uid = uid.Substring(3);
            return uid.Length >= 20 && uid.Length <= 128 && uid.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-');
        }
    }
}
