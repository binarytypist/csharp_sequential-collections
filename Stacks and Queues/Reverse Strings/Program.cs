using System;
using System.Collections.Generic;

namespace Reverse_Strings
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                hello

                Meaning:
                Each character is pushed into a stack
                Stack reverses the order (LIFO)
            */

            Stack<string> stack = new Stack<string>();

            string input = Console.ReadLine();

            // Push each character into the stack
            for (int i = 0; i < input.Length; i++)
            {
                stack.Push(input[i].ToString());
            }

            /*
                Output:
                Characters printed in reverse order
            */

            Console.WriteLine(string.Join("", stack));
        }
    }
}