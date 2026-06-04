using System;
using System.Collections.Generic;

namespace Matching_Brackets
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                INPUT EXAMPLE:
                1 + (2 - (2 + 3)) + (4 + 5)

                MEANING:
                We find and print every expression inside matching brackets ()
            */

            string input = Console.ReadLine();

            Stack<int> stack = new Stack<int>();

            // Scan the whole expression
            for (int i = 0; i < input.Length; i++)
            {
                // If opening bracket -> store its index
                if (input[i] == '(')
                {
                    stack.Push(i);
                }
                // If closing bracket -> extract substring
                else if (input[i] == ')')
                {
                    int startIndex = stack.Pop();
                    int endIndex = i;

                    string expression = input.Substring(startIndex, endIndex - startIndex + 1);

                    Console.WriteLine(expression);
                }
            }

            /*
                OUTPUT EXAMPLE:
                (2 - (2 + 3))
                (2 + 3)
                (4 + 5)

                Each line is a matched bracket expression
            */
        }
    }
}