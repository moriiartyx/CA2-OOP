using System;
using System.Collections.Generic;
using System.Text;

namespace TreasureHunt
{
    public class CarPark : Location
    {
        public CarPark()
            : base(
                "Car Park",
                new Clue(
                    "What do students use to travel by road?",
                    "It has four wheels.",
                    "car"),
                new Treasure("Golden Car Key", "A golden car key token"))
        {
        }

        public override string Describe()
        {
            return "You are in the Car Park. Cars are parked here.";
        }

        public override string GetNextHint()
        {
            return "You have found all locations. Collect every token and finish the game here.";
        }
    }
}

