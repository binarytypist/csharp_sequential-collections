using System;
using System.Collections.Generic;
using System.Linq;

namespace Poisonous_Plants
{
    class Program
    {
        static void Main(string[] args)
        {
            // INPUT:
            // Line 1: n (number of plants)
            // Line 2: pesticide levels of plants (list of integers)

            int n = int.Parse(Console.ReadLine());

            List<int> plants = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();

            int daysCount = 0;

            // PROCESS:
            // Each day, plants with higher pesticide than left neighbor die
            while (true)
            {
                List<int> indicesToRemove = new List<int>();

                // find plants that will die today
                for (int i = 1; i < plants.Count; i++)
                {
                    if (plants[i] > plants[i - 1])
                    {
                        indicesToRemove.Add(i);
                    }
                }

                // if no plants die -> stop
                if (indicesToRemove.Count == 0)
                {
                    break;
                }

                // remove from right to left (important to avoid shifting issues)
                for (int i = indicesToRemove.Count - 1; i >= 0; i--)
                {
                    plants.RemoveAt(indicesToRemove[i]);
                }

                daysCount++;
            }

            // OUTPUT:
            // number of days until no plants die
            Console.WriteLine(daysCount);
        }
    }
}