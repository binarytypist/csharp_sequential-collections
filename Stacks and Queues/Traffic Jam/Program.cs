using System;
using System.Collections.Generic;

namespace Traffic_Jam
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                3
                car1
                car2
                green
                car3
                car4
                green
                end

                Meaning:
                n -> number of cars that can pass per green light
                Queue -> cars waiting at the crossroads
            */

            int n = int.Parse(Console.ReadLine());

            string input = Console.ReadLine();

            Queue<string> queue = new Queue<string>();

            int count = 0;

            // Process input until "end"
            while (input != "end")
            {
                if (input == "green")
                {
                    // Allow up to n cars to pass during green light
                    for (int i = 0; i < n; i++)
                    {
                        if (queue.Count == 0)
                        {
                            break;
                        }

                        Console.WriteLine($"{queue.Dequeue()} passed!");
                        count++;
                    }
                }
                else
                {
                    // Add car to the queue
                    queue.Enqueue(input);
                }

                input = Console.ReadLine();
            }

            /*
                Final output:
                Total number of cars that passed
            */

            Console.WriteLine($"{count} cars passed the crossroads.");
        }
    }
}