using System;
using System.Collections.Generic;
using System.Text;

namespace Simple_Text_Editor
{
    class Program
    {
        static void Main(string[] args)
        {
            // INPUT:
            // First line: integer n (number of operations)
            // Next n lines: operations in one of the formats:
            // 1 {text}   -> append text
            // 2 {k}      -> delete last k characters
            // 3 {idx}    -> print character at position idx (1-based)
            // 4          -> undo last operation

            int n = int.Parse(Console.ReadLine());

            StringBuilder result = new StringBuilder();
            Stack<string> stack = new Stack<string>();

            for (int i = 0; i < n; i++)
            {
                string[] operations = Console.ReadLine()
                    .Split(" ", StringSplitOptions.RemoveEmptyEntries);

                // OPERATION 1: Append text
                if (operations[0] == "1")
                {
                    string text = operations[1];
                    result.Append(text);

                    // save state for undo
                    stack.Push(result.ToString());
                }

                // OPERATION 2: Delete last k characters
                else if (operations[0] == "2")
                {
                    int count = int.Parse(operations[1]);
                    result.Remove(result.Length - count, count);

                    // save state for undo
                    stack.Push(result.ToString());
                }

                // OPERATION 3: Print character at index
                else if (operations[0] == "3")
                {
                    int idx = int.Parse(operations[1]);

                    // OUTPUT:
                    // prints single character at position idx (1-based)
                    Console.WriteLine(result[idx - 1]);
                }

                // OPERATION 4: Undo last change
                else if (operations[0] == "4")
                {
                    if (stack.Count > 0)
                    {
                        stack.Pop(); // remove current state

                        if (stack.Count > 0)
                        {
                            result = new StringBuilder(stack.Peek());
                        }
                        else
                        {
                            result = new StringBuilder();
                        }
                    }
                }
            }

            // FINAL OUTPUT:
            // only operation type 3 produces output during execution
        }
    }
}