using System;
using System.Collections.Generic;
using System.Text;


namespace TreasureHunt
{
    public class Canteen : Location
    {
        public Canteen()
            : base(
                "Canteen",
                new Clue(
                    "What drink do many students buy to stay awake?",
                    "It is a popular hot drink.",
                    "coffee"),
                new Treasure("Golden Spoon", "A golden spoon token"))
        {
        }

        public override string Describe()
        {
            return "You are in the Canteen. Students are buying food and drinks.";
        }

        public override string GetNextHint()
        {
            return "Go north to the Library.";
        }
    }
}
