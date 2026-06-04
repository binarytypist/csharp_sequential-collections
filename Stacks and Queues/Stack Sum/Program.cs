using System;
using System.Collections.Generic;
using System.Linq;

namespace Stack_Sum
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                1 2 3 4 5
                add 3 4
                remove 2
                add 10 20
                end

                Meaning:
                Initial stack -> numbers from input
                Commands:
                ADD x y -> push two elements
                REMOVE n -> pop n elements
                END -> stop program
            */

            int[] nums = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            Stack<int> stack = new Stack<int>(nums);

            string command = Console.ReadLine().ToUpper();

            // Process commands until END
            while (command != "END")
            {
                string[] operations = command.Split(" ", StringSplitOptions.RemoveEmptyEntries);

                // ADD operation -> push two elements
                if (operations[0] == "ADD")
                {
                    int first = int.Parse(operations[1]);
                    int second = int.Parse(operations[2]);

                    stack.Push(first);
                    stack.Push(second);
                }

                // REMOVE operation -> pop N elements safely
                else if (operations[0] == "REMOVE")
                {
                    int n = int.Parse(operations[1]);

                    for (int i = 0; i < n && stack.Count > 0; i++)
                    {
                        stack.Pop();
                    }
                }

                command = Console.ReadLine().ToUpper();
            }

            /*
                Final Output:
                Sum of all elements in the stack
            */

            Console.WriteLine($"Sum: {stack.Sum()}");
        }
    }
}