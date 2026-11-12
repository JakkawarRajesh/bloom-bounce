using System;
using System.Collections.Generic;
using System.Linq;

namespace BloomBounce.Core
{
    [Serializable] public class Point
    {
        public int x, y;
        public Point() { }
        public Point(int x, int y) { this.x = x; this.y = y; }
        public Point Copy() => new Point(x, y);
        public string Key => x + "," + y;
        public static bool Same(Point a, Point b) => a != null && b != null && a.x == b.x && a.y == b.y;
        public static int Distance(Point a, Point b) => Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
    }
    // Keep legacy serialized names: bell = honey pot; echo = rose opening in two stages.
    [Serializable] public class Bud : Point { public string id; public bool thirsty, bell, echo; }
    [Serializable] public class Pond : Point { public string waters; }
    [Serializable] public class Link : Point { public string link; }
    [Serializable] public class Current : Point { public string dir; }
    [Serializable] public class Pet : Point
    {
        public string id;
        public Point home;
        public static string GardenName(string id, int garden) => id == "Nori" && garden >= 13 ? "Mallow" : id;
        public Pet Clone() => new Pet { id = id, x = x, y = y, home = home.Copy() };
    }
    [Serializable] public class Level
    {
        public string id, name, charm, intro, lesson;
        public int number, size, revision, optimalMoves;
        public Bud[] buds;
        public Pet[] pets;
        public Point[] rocks, lilies;
        public Pond[] ponds;
        public Current[] currents;
        public Link[] gates = new Link[0], plates = new Link[0];
        public string[] hints;
    }
    [Serializable] public class LevelCatalog { public Level[] levels; }
    [Serializable] public class Failure : Point { public string id, phase, reason; }
    [Serializable] public class TurnEvent
    {
        public string type, phase, id;
        public Point from, to;
        public int x, y;
    }
    [Serializable] public class Frame
    {
        public string phase;
        public List<Pet> pets;
        public List<string> saved, sunk;
        public List<Failure> bad;
    }
    [Serializable] public class GameState
    {
        public List<Pet> pets = new List<Pet>();
        public List<string> used = new List<string>(), watered = new List<string>(), saved = new List<string>(), sunk = new List<string>();
        public string outcome = "playing", reason = "";
        public List<Failure> bad = new List<Failure>();
        public List<TurnEvent> events = new List<TurnEvent>();
        public List<Frame> frames = new List<Frame>();
        public GameState Clone() => new GameState { pets = pets.Select(p => p.Clone()).ToList(), used = new List<string>(used), watered = new List<string>(watered), saved = new List<string>(saved), sunk = new List<string>(sunk), outcome = outcome, reason = reason };
        public bool Active(Pet p) => !saved.Contains(p.id);
    }
    public class Solution
    {
        public long count;
        public int min = -1, max = -1;
        public List<string> path;
    }
}
