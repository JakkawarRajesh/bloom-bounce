using System;

namespace BloomBounce.Core
{
    [Serializable]
    public sealed class PlayMetrics
    {
        public int moves, hints, undos;
        public double seconds;
        public bool IsValid => moves >= 0 && hints >= 0 && undos >= 0 && undos <= moves &&
            seconds >= 0 && !double.IsNaN(seconds) && !double.IsInfinity(seconds);
    }

    // Points describe a recorded solution under the game's own rubric.
    public sealed class PuzzleMastery
    {
        public const int SecondsPerMove = 30;
        public readonly double route, hints, undos, pace;
        public int Score => Round(route + hints + undos + pace);
        public static int Round(double points) => (int)Math.Round(points, MidpointRounding.AwayFromZero);

        public PuzzleMastery(int shortest, PlayMetrics run)
        {
            if (shortest <= 0) throw new ArgumentOutOfRangeException(nameof(shortest));
            if (run == null || !run.IsValid) throw new ArgumentException("Invalid first-attempt metrics.", nameof(run));
            // The final route and its revisions are separate parts of the score.
            int finalMoves = Math.Max(shortest, run.moves - run.undos);
            route = 60.0 * shortest / finalMoves;
            hints = 20.0 * shortest / (shortest + (double)run.hints);
            undos = 10.0 * shortest / (shortest + (double)run.undos);
            double target = SecondsPerMove * (double)shortest;
            pace = 10.0 * target / Math.Max(target, run.seconds);
        }
    }
}
