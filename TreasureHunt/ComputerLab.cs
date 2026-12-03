using System;
using System.Collections.Generic;
using System.Text;


namespace TreasureHunt
{
    public class ComputerLab : Location
    {
        public ComputerLab()
            : base(
                "Computer Lab",
                new Clue(
                    "What machine do students use to write code?",
                    "It has a keyboard and a screen.",
                    "computer"),
                new Treasure("Golden USB", "A golden USB token"))
        {
        }

        public override string Describe()
        {
            return "You are in the Computer Lab. Computers are ready for students.";
        }

        public override string GetNextHint()
        {
            return "Go east to the Canteen.";
        }
    }
}

