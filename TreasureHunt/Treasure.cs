using System;
using System.Collections.Generic;
using System.Text;


namespace TreasureHunt
{
    public class Treasure
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Treasure(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public override string ToString()
        {
            return Name + ": " + Description;
        }
    }
}