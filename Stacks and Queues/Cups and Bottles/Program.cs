using System;
using System.Collections.Generic;
using System.Linq;

namespace Cups_and_Bottles
{
    class Program
    {
        static void Main(string[] args)
        {
            // INPUT:
            // Line 1: integers representing cups (queue - needed water per cup)
            // Line 2: integers representing bottles (stack - available water per bottle)

            int[] cupsInput = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            int[] bottlesInput = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            Queue<int> cups = new Queue<int>(cupsInput);
            Stack<int> bottles = new Stack<int>(bottlesInput);

            int wasted = 0;

            // PROCESS:
            // Fill cups using bottles until one of them is empty
            while (bottles.Any() && cups.Any())
            {
                int currentBottle = bottles.Peek();
                int currentCup = cups.Peek();

                // CASE 1: Bottle has enough or more water than needed
                if (currentBottle >= currentCup)
                {
                    wasted += currentBottle - currentCup;

                    bottles.Pop();
                    cups.Dequeue();
                }
                // CASE 2: Cup needs more water than one bottle can provide
                else
                {
                    int remainingCupWater = currentCup - currentBottle;

                    bottles.Pop();

                    // keep using next bottles until cup is filled
                    while (remainingCupWater > 0 && bottles.Count > 0)
                    {
                        int nextBottle = bottles.Peek();
                        bottles.Pop();

                        if (nextBottle > remainingCupWater)
                        {
                            wasted += nextBottle - remainingCupWater;
                            remainingCupWater = 0;
                        }
                        else
                        {
                            remainingCupWater -= nextBottle;
                        }
                    }

                    cups.Dequeue();
                }
            }

            // OUTPUT:
            // If bottles remain -> print bottles
            // If cups remain -> print cups
            // Always print wasted water
            if (bottles.Any())
            {
                Console.WriteLine($"Bottles: {string.Join(" ", bottles)}");
                Console.WriteLine($"Wasted litters of water: {wasted}");
            }
            else if (cups.Any())
            {
                Console.WriteLine($"Cups: {string.Join(" ", cups)}");
                Console.WriteLine($"Wasted litters of water: {wasted}");
            }
        }
    }
}