using System;
using System.Collections.Generic;
using System.Linq;


namespace Basic_Queue_Operations
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                5 2 13
                1 13 45 32 4

                Meaning:
                5 -> enqueue first 5 elements
                2 -> dequeue 2 elements
                13 -> search value in queue
            */

            int[] operations = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            int[] nums = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            Queue<int> numbers = new Queue<int>();

            int toBeEnqueued = operations[0];
            int toBeDequeued = operations[1];
            int toBeSearched = operations[2];

            // Enqueue elements into queue
            for (int i = 0; i < toBeEnqueued; i++)
            {
                numbers.Enqueue(nums[i]);
            }

            // Dequeue elements from queue
            for (int i = 0; i < toBeDequeued && numbers.Count > 0; i++)
            {
                numbers.Dequeue();
            }

            // If queue is empty → output 0
            if (numbers.Count == 0)
            {
                Console.WriteLine("0");
                return;
            }

            // If element exists → output true
            if (numbers.Contains(toBeSearched))
            {
                Console.WriteLine("true");
            }
            else
            {
                // Otherwise print smallest element
                Console.WriteLine(numbers.Min());
            }

            /*
                Output Example:
                4

                Step-by-step:

                Queue after enqueue:
                1 13 45 32 4

                After dequeue (2 elements removed):
                45 32 4

                Check:
                13 exists? -> No

                Result:
                print minimum -> 4
            */
        }
    }
}