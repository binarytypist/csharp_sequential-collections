using System;
using System.Collections.Generic;
using System.Linq;

namespace Print_Even_Numbers
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                1 2 3 4 5 6 7 8

                Meaning:
                Read a list of numbers
                Keep only even numbers using a queue
            */

            int[] nums = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            Queue<int> queue = new Queue<int>();

            // Add only even numbers to the queue
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] % 2 == 0)
                {
                    queue.Enqueue(nums[i]);
                }
            }

            /*
                Output:
                Even numbers in the same order they appear
            */

            Console.WriteLine(string.Join(", ", queue));
        }
    }
}