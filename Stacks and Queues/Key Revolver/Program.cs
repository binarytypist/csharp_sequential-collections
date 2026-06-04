using System;
using System.Collections.Generic;
using System.Linq;

namespace Key_Revolver
{
    class Program
    {
        static void Main(string[] args)
        {
            // INPUT:
            // Line 1: bullet price (cost per shot)
            // Line 2: gun barrel size (max shots before reload)
            // Line 3: bullets (stack - last bullet is used first)
            // Line 4: locks (queue - must be unlocked in order)
            // Line 5: intelligence value (reward money if successful)

            int bulletPr = int.Parse(Console.ReadLine());
            int gunBarrel = int.Parse(Console.ReadLine());

            int[] bulletsInput = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            int[] locksInput = Console.ReadLine()
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            int secretPr = int.Parse(Console.ReadLine());

            Stack<int> bullets = new Stack<int>(bulletsInput);
            Queue<int> locks = new Queue<int>(locksInput);

            int shotsFired = 0;

            // PROCESS:
            // Try to unlock locks using bullets
            while (bullets.Any() && locks.Any())
            {
                int currentBullet = bullets.Peek();
                int currentLock = locks.Peek();

                // CASE 1: bullet can unlock the lock
                if (currentBullet <= currentLock)
                {
                    Console.WriteLine("Bang!");
                    locks.Dequeue();
                    bullets.Pop();
                }
                // CASE 2: bullet fails to unlock lock
                else
                {
                    Console.WriteLine("Ping!");
                    bullets.Pop();
                }

                shotsFired++;
                secretPr -= bulletPr;

                // reload condition
                if (shotsFired == gunBarrel && bullets.Any())
                {
                    Console.WriteLine("Reloading!");
                    shotsFired = 0;
                }
            }

            // OUTPUT:
            if (!locks.Any())
            {
                Console.WriteLine($"{bullets.Count} bullets left. Earned ${secretPr}");
            }
            else
            {
                Console.WriteLine($"Couldn't get through. Locks left: {locks.Count}");
            }
        }
    }
}