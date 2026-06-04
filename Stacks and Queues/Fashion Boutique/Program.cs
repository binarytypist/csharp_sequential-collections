using System;
using System.Collections.Generic;
using System.Linq;

namespace Fashion_Boutique
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                5 4 8 6 3 8 7 7 9
                16

                Meaning:
                First line -> clothes values (stack of clothes)
                Second line -> rack capacity
            */

            int[] basket = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            int capacity = int.Parse(Console.ReadLine());

            Stack<int> clothes = new Stack<int>(basket);

            int racksNeeded = 0;
            int currentRackSum = 0;

            // Process clothes from stack (LIFO)
            while (clothes.Count > 0)
            {
                // If current item fits in the rack
                if (currentRackSum + clothes.Peek() <= capacity)
                {
                    currentRackSum += clothes.Pop();
                }
                else
                {
                    // Rack is full, move to next rack
                    racksNeeded++;
                    currentRackSum = 0;
                }
            }

            /*
                Output:
                Total racks needed = racksNeeded + 1

                Because last rack is not counted inside loop
            */

            Console.WriteLine(racksNeeded + 1);
        }
    }
}