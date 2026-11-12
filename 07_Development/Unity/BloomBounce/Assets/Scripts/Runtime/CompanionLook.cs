using BloomBounce.Core;

namespace BloomBounce
{
    // Nori remains the stable rules/save identifier. Only chapter-two presentation changes.
    public static class CompanionLook
    {
        public static string Name(string id, int level) => Pet.GardenName(id, level);
        public static string Art(string id, int level) => Name(id,level).ToLowerInvariant();
        public static string Home(string id, int level) => Art(id,level) + "-home";
        public static string HomeColor(string id, int level) => id == "Pip" ? "yellow" : level >= 13 ? "lavender" : "teal";
        public static string Text(Level level, string text) => level.number >= 13 && text != null ? text.Replace("Nori", "Mallow") : text;
    }
}
