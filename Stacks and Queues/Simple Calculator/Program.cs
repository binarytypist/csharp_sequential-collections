using System;
using System.Collections.Generic;
using System.Linq;

namespace Simple_Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                2 + 5 + 10 - 2

                Meaning:
                Expression is evaluated from left to right
                using a stack (numbers and operators)
            */

            string[] nums = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .ToArray();

            // Reverse to maintain correct evaluation order in stack
            Array.Reverse(nums);

            Stack<string> stack = new Stack<string>(nums);

            // Process until only one result remains
            while (stack.Count > 1)
            {
                int first = int.Parse(stack.Pop());
                string sign = stack.Pop();
                int second = int.Parse(stack.Pop());

                // Perform addition
                if (sign == "+")
                {
                    stack.Push((first + second).ToString());
                }
                // Perform subtraction
                else if (sign == "-")
                {
                    stack.Push((first - second).ToString());
                }
            }

            /*
                Final Output:
                Result of the arithmetic expression
            */

            Console.WriteLine(stack.Peek());
        }
    }
}