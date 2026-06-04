using System;
using System.Collections.Generic;
using System.Linq;

namespace Hot_Potato
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                INPUT EXAMPLE:
                Peter George Mike John
                3

                MEANING:
                Players stand in a circle (queue)
                A "hot potato" is passed n times
                The player holding it is removed
            */

            string[] names = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .ToArray();

            int n = int.Parse(Console.ReadLine());

            Queue<string> queue = new Queue<string>(names);

            // Continue until only one player remains
            while (queue.Count > 1)
            {
                // Pass the potato n-1 times
                for (int i = 1; i < n; i++)
                {
                    queue.Enqueue(queue.Dequeue());
                }

                // Remove the player holding the potato
                Console.WriteLine($"Removed {queue.Dequeue()}");
            }

            /*
                OUTPUT:
                Last remaining player in the game
            */

            Console.WriteLine($"Last is {queue.Peek()}");
        }
    }
}