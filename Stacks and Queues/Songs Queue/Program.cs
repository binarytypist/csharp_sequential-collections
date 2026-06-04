using System;
using System.Collections.Generic;
using System.Linq;

namespace Songs_Queue
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
                Input Example:
                Song1, Song2, Song3
                Play
                Add Song4
                Show
                Play
                Play

                Meaning:
                Queue of songs is created
                Commands:
                Play -> remove first song
                Add -> add new song
                Show -> print current queue
            */

            string[] input = Console.ReadLine()
                .Split(", ", StringSplitOptions.RemoveEmptyEntries)
                .ToArray();

            Queue<string> songs = new Queue<string>(input);

            string command = Console.ReadLine();

            // Process commands until queue becomes empty
            while (songs.Count > 0)
            {
                if (command == "Play")
                {
                    // Remove currently playing song
                    songs.Dequeue();
                }
                else if (command.StartsWith("Add"))
                {
                    // Extract song name after "Add "
                    string song = command.Substring(4);

                    // Check if song already exists
                    if (songs.Contains(song))
                    {
                        Console.WriteLine($"{song} is already contained!");
                    }
                    else
                    {
                        songs.Enqueue(song);
                    }
                }
                else if (command == "Show")
                {
                    // Print all songs in queue
                    Console.WriteLine(string.Join(", ", songs));
                }

                command = Console.ReadLine();
            }

            /*
                Output:
                When queue becomes empty
            */
            Console.WriteLine("No more songs!");
        }
    }
}