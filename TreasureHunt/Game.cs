using System;
using System.Collections.Generic;
using System.Text;


namespace TreasureHunt
{
    public class Game
    {
        private Player player;
        private CarPark finishLocation;

        public void Start()
        {
            Console.WriteLine("Welcome to The Great ATU Treasure Hunt!");
            Console.Write("Enter your name: ");

            string name = Console.ReadLine();

            player = new Player(name);

            ComputerLab computerLab = new ComputerLab();
            Canteen canteen = new Canteen();
            Library library = new Library();
            CarPark carPark = new CarPark();

            computerLab.AddExit("east", canteen);

            canteen.AddExit("west", computerLab);
            canteen.AddExit("north", library);

            library.AddExit("south", canteen);
            library.AddExit("east", carPark);

            carPark.AddExit("west", library);

            player.CurrentLocation = computerLab;
            finishLocation = carPark;

            bool playing = true;

            while (playing)
            {
                Console.WriteLine();
                Console.WriteLine(player.CurrentLocation.Describe());

                Console.WriteLine();
                Console.WriteLine("Choose an action:");
                Console.WriteLine("move - Move to another location");
                Console.WriteLine("solve - Answer the clue");
                Console.WriteLine("hint - Get a hint (-2 points)");
                Console.WriteLine("treasures - Show collected treasures");
                Console.WriteLine("finish - Finish the game");
                Console.WriteLine("quit - Exit the game");

                Console.Write("Your choice: ");

                string choice = Console.ReadLine().Trim().ToLower();

                if (choice == "move")
                {
                    MovePlayer();
                }
                else if (choice == "solve")
                {
                    SolveClue();
                }
                else if (choice == "hint")
                {
                    player.UseHint();
                    Console.WriteLine(player.CurrentLocation.Clue.Hint);
                }
                else if (choice == "treasures")
                {
                    player.ShowTreasures();
                }
                else if (choice == "finish")
                {
                    if (player.CurrentLocation == finishLocation &&
                        player.CollectedTreasures.Count == 4)
                    {
                        Console.WriteLine("Congratulations " + player.Name + "!");
                        Console.WriteLine("You collected all treasures and won the game!");
                        Console.WriteLine("Final score: " + player.Score);

                        playing = false;
                    }
                    else
                    {
                        Console.WriteLine("You need all four treasures and must reach the Car Park to finish.");
                    }
                }
                else if (choice == "quit")
                {
                    playing = false;
                }
                else
                {
                    Console.WriteLine("Invalid command. Please try again.");
                }
            }

            Console.WriteLine("Thank you for playing!");
        }

        private void MovePlayer()
        {
            player.CurrentLocation.ShowExits();

            Console.Write("Choose a direction: ");

            string direction = Console.ReadLine().Trim().ToLower();

            Location nextLocation = player.CurrentLocation.GetExit(direction);

            if (nextLocation == null)
            {
                Console.WriteLine("You cannot go in that direction.");
            }
            else
            {
                player.CurrentLocation = nextLocation;

                Console.WriteLine("You moved to " + player.CurrentLocation.Name);
                Console.WriteLine(player.CurrentLocation.Describe());
            }
        }

        private void SolveClue()
        {
            Clue clue = player.CurrentLocation.Clue;
            Treasure treasure = player.CurrentLocation.Treasure;

            if (player.HasCollected(treasure))
            {
                Console.WriteLine("You have already collected this treasure.");
                return;
            }

            Console.WriteLine(clue.Question);
            Console.Write("Your answer: ");

            string answer = Console.ReadLine();

            if (clue.TryAnswer(answer))
            {
                Console.WriteLine("Correct answer!");
                player.CollectTreasure(treasure);

                Console.WriteLine("You collected: " + treasure.Name);
                Console.WriteLine("You earned 10 points.");

                Console.WriteLine(player.CurrentLocation.GetNextHint());
            }
            else
            {
                Console.WriteLine("Wrong answer. Try again!");
            }
        }
    }
}