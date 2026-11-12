using System;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace BloomBounce.Core
{
    // A versioned puzzle locator, not an identity, score, or proof of completion.
    public static class FriendChallenges
    {
        static string Tag(Level level)
        {
            string value = "BB1|rules5|" + level.id + "|" + level.number + "|" + level.revision;
            using (var hash = SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "").Substring(0, 6);
        }
        public static string Code(Level level) => "BB1-" + level.number.ToString("D2", CultureInfo.InvariantCulture) + "-" + level.revision.ToString(CultureInfo.InvariantCulture) + "-" + Tag(level);
        public static string Invitation(Level level, bool completed) =>
            (completed ? "I brought everyone home in " : "A little garden challenge for you: ") +
            "Bloom Bounce Level " + level.number + " - " + level.name + "!\n" +
            "Can you help " + (level.pets.Length > 1 ? "Pip and Nori" : "Pip") + " bloom a path home?\n\n" +
            "Challenge code: " + Code(level) + "\n" +
            "In Bloom Bounce, open Settings > Play with friends > Enter a code.\n" +
            "You will need Bloom Bounce installed. No timer - take your time!";
        public static bool TryRead(string input, Level[] levels, out int index, out string error)
        {
            index = -1; error = "That code does not look right. Ask your friend to copy it again.";
            if (string.IsNullOrWhiteSpace(input) || input.Length > 80 || levels == null) return false;
            string code = input.Trim().ToUpperInvariant().Replace(" ", "");
            var match = Regex.Match(code, @"^BB1-([0-9]{1,3})-([0-9]{1,5})-([A-F0-9]{6})$");
            if (!match.Success) return false;
            int number = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            int revision = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            int found = Array.FindIndex(levels, level => level.number == number);
            if (found < 0) { error = "This garden is not in your game yet. Check that you and your friend have the same version."; return false; }
            if (levels[found].revision != revision) { error = "This challenge uses a different garden version. Update the game or ask for a new code."; return false; }
            if (!string.Equals(Tag(levels[found]), match.Groups[3].Value, StringComparison.Ordinal)) return false;
            index = found; error = null; return true;
        }
    }
}
