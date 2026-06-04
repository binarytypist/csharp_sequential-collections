using System;
using System.Collections.Generic;
using System.Linq;

namespace Fast_Food
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                348
                20 54 30 16 7 9

                Meaning:
                348 -> total available food
                Queue -> customer orders
            */

            int food = int.Parse(Console.ReadLine());

            int[] array = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            Queue<int> orders = new Queue<int>(array);

            // Print the largest order in the queue
            Console.WriteLine(orders.Max());

            // Process orders in FIFO order
            while (orders.Count > 0)
            {
                // If current order can be fulfilled
                if (orders.Peek() <= food)
                {
                    food -= orders.Dequeue();
                }
                else
                {
                    // Stop if current order cannot be fulfilled
                    break;
                }
            }

            /*
                Output rules:

                If orders remain:
                -> print remaining orders

                If all orders are completed:
                -> print "Orders complete"
            */

            if (orders.Count > 0)
            {
                Console.WriteLine($"Orders left: {string.Join(" ", orders)}");
            }
            else
            {
                Console.WriteLine("Orders complete");
            }
        }
    }
}