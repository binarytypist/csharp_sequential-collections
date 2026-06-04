using System;
using System.Collections.Generic;

namespace Supermarket
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                Peter
                George
                Paid
                John
                Paid
                End

                Meaning:
                Queue -> people waiting in supermarket line

                Commands:
                - Name -> person joins queue
                - Paid -> all current people leave (served)
                - End -> stop program
            */

            string name = Console.ReadLine();

            Queue<string> queue = new Queue<string>();

            int counter = 0;

            // Process input until "End"
            while (name != "End")
            {
                if (name == "Paid")
                {
                    // Serve all people in queue
                    while (queue.Count > 0)
                    {
                        Console.WriteLine(queue.Dequeue());
                    }

                    counter = 0; // reset remaining counter after serving
                }
                else
                {
                    // Add person to queue
                    queue.Enqueue(name);
                    counter++;
                }

                name = Console.ReadLine();
            }

            /*
                Final output:
                Number of people still waiting in queue
            */

            Console.WriteLine($"{counter} people remaining.");
        }
    }
}