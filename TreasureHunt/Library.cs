using System;
using System.Collections.Generic;
using System.Text;

namespace TreasureHunt
{
    public class Library : Location
    {
        public Library()
            : base(
                "Library",
                new Clue(
                    "What can you borrow from a library?",
                    "It contains pages and information.",
                    "book"),
                new Treasure("Golden Bookmark", "A golden bookmark token"))
        {
        }

        public override string Describe()
        {
            return "You are in the Library. It is a quiet place to study.";
        }

        public override string GetNextHint()
        {
            return "Go east to the Car Park.";
        }
    }
}