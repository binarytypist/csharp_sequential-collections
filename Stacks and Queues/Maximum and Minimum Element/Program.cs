using System;
using System.Collections.Generic;
using System.Linq;

namespace Maximum_and_Minimum_Element
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                5
                1 97
                2
                1 20
                2
                1 26

                Meaning:
                n -> number of commands
                Commands:
                1 x -> push x into stack
                2   -> pop top element
                3   -> print max element
                4   -> print min element
            */

            int n = int.Parse(Console.ReadLine());

            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < n; i++)
            {
                int[] operations = Console.ReadLine()
                    .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToArray();

                // Command type 1 -> Push element
                if (operations[0] == 1)
                {
                    stack.Push(operations[1]);
                }

                // Command type 2 -> Pop element
                else if (operations[0] == 2)
                {
                    if (stack.Count > 0)
                    {
                        stack.Pop();
                    }
                }

                // Command type 3 -> Print maximum element
                else if (operations[0] == 3)
                {
                    if (stack.Count > 0)
                    {
                        Console.WriteLine(stack.Max());
                    }
                }

                // Command type 4 -> Print minimum element
                else if (operations[0] == 4)
                {
                    if (stack.Count > 0)
                    {
                        Console.WriteLine(stack.Min());
                    }
                }
            }

            /*
                Final Output:
                Print remaining stack elements
            */

            Console.WriteLine(string.Join(", ", stack));
        }
    }
}