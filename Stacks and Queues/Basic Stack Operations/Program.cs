using System;
using System.Collections.Generic;
using System.Linq;

namespace Basic_Stack_Operations
{
    class Program
    {
        static void Main(string[] args)
        {
            // Input Example:
            // Line 1: 5 2 13
            // Line 2: 1 13 45 32 4
            //
            // Meaning:
            // 5 -> push first 5 elements
            // 2 -> pop 2 elements
            // 13 -> search value

            int[] operations = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            int[] nums = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            Stack<int> numbers = new Stack<int>();

            int toBePushed = operations[0];
            int toBePopped = operations[1];
            int toBeSearched = operations[2];

            // Push elements into stack
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = 0; j < toBePushed; j++)
                {
                    numbers.Push(nums[i]);
                    i++;
                }
            }

            // Pop elements from stack
            for (int i = 0; i < toBePopped; i++)
            {
                numbers.Pop();
            }

            // If stack is empty → output 0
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
                int[] array = numbers.ToArray();
                Console.WriteLine(array.Min());
            }

            // Output Example:
            // 4
        }
    }
}