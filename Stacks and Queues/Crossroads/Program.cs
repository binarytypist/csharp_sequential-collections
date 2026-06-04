using System;
using System.Collections.Generic;

namespace Crossroads
{
    class Program
    {
        static void Main(string[] args)
        {
            // INPUT:
            // Line 1: durationLight (green light duration in seconds/units)
            // Line 2: windowPassage (free window after green light ends)
            // Next lines:
            //   - car name (string) -> car enters queue
            //   - "green" -> traffic light turns green
            //   - "END" -> stop input

            int durationLight = int.Parse(Console.ReadLine());
            int windowPassage = int.Parse(Console.ReadLine());

            Queue<string> cars = new Queue<string>();
            int passed = 0;

            string command = Console.ReadLine();

            while (command != "END")
            {
                // GREEN LIGHT EVENT
                if (command == "green")
                {
                    int greenLight = durationLight;
                    int window = windowPassage;

                    // process cars while green light is active
                    while (cars.Count > 0 && greenLight > 0)
                    {
                        string car = cars.Dequeue();

                        greenLight -= car.Length;

                        // car passes completely during green light
                        if (greenLight >= 0)
                        {
                            passed++;
                        }
                        else
                        {
                            // car enters the window period
                            window += greenLight;

                            // CRASH CASE
                            if (window < 0)
                            {
                                Console.WriteLine("A crash happened!");
                                Console.WriteLine($"{car} was hit at {car[car.Length + window]}.");
                                return;
                            }
                            else
                            {
                                passed++;
                            }
                        }
                    }
                }
                else
                {
                    // INPUT:
                    // car name -> added to queue
                    cars.Enqueue(command);
                }

                command = Console.ReadLine();
            }

            // OUTPUT (if no crash happened):
            Console.WriteLine("Everyone is safe.");
            Console.WriteLine($"{passed} total cars passed the crossroads.");
        }
    }
}