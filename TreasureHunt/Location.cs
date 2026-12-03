using System;
using System.Collections.Generic;
using System.Text;


namespace TreasureHunt
{
    public abstract class Location
    {
        public string Name { get; set; }
        public Clue Clue { get; set; }
        public Treasure Treasure { get; set; }

        private Dictionary<string, Location> exits =
            new Dictionary<string, Location>();

        protected Location(string name, Clue clue, Treasure treasure)
        {
            Name = name;
            Clue = clue;
            Treasure = treasure;
        }

        public abstract string Describe();

        public virtual string GetNextHint()
        {
            return "Look around the campus for the next location.";
        }

        public void AddExit(string direction, Location location)
        {
            exits[direction.ToLower()] = location;
        }

        public Location GetExit(string direction)
        {
            if (exits.TryGetValue(direction.ToLower(), out Location location))
            {
                return location;
            }

            return null;
        }

        public void ShowExits()
        {
            Console.WriteLine("Available directions:");

            foreach (KeyValuePair<string, Location> exit in exits)
            {
                Console.WriteLine(exit.Key);
            }
        }
    }
}