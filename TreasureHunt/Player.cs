using System;
using System.Collections.Generic;
using System.Text;

namespace TreasureHunt
{
    public class Player
    {
        public string Name { get; set; }

        public List<Treasure> CollectedTreasures { get; set; }

        public Location CurrentLocation { get; set; }

        public int Score { get; set; }

        public Player(string name)
        {
            Name = name;
            CollectedTreasures = new List<Treasure>();
            Score = 0;
        }

        public void CollectTreasure(Treasure treasure)
        {
            CollectedTreasures.Add(treasure);
            Score += 10;
        }

        public bool HasCollected(Treasure treasure)
        {
            return CollectedTreasures.Contains(treasure);
        }

        public void UseHint()
        {
            Score -= 2;
        }

        public void ShowTreasures()
        {
            Console.WriteLine("Collected treasures:");

            foreach (Treasure treasure in CollectedTreasures)
            {
                Console.WriteLine(treasure);
            }

            Console.WriteLine("Progress: " + CollectedTreasures.Count + "/4");
            Console.WriteLine("Score: " + Score);
        }
    }
}