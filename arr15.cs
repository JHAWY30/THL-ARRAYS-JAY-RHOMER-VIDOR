using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] luckyNumbers = new int[20];
            int[] winningNumbers = { 7, 13, 21, 42, 55 }; 

            Console.WriteLine("Enter your Lucky Number (1–99).");
            Console.WriteLine($"Winning Numbers: {string.Join(", ", winningNumbers)}\n");

            for (int i = 0; i < luckyNumbers.Length; i++)
            {
                while (true)
                {
                    Console.Write($"User #{i + 1} Lucky Number: ");
                    if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= 99)
                    {
                        luckyNumbers[i] = num;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid number!");
                    }
                }
            }

            Console.WriteLine("\nResults:");
            for (int i = 0; i < luckyNumbers.Length; i++)
            {
                bool isWinner = false;

                foreach (int winNum in winningNumbers)
                {
                    if (luckyNumbers[i] == winNum)
                    {
                        isWinner = true;
                        break;
                    }
                }

                if (isWinner)
                {
                    Console.WriteLine($"User #{i + 1}: {luckyNumbers[i]} → 🎉 Congratulations!");
                }
                else
                {
                    Console.WriteLine($"User #{i + 1}: {luckyNumbers[i]} → Better luck next time.");
                }
            }
        }
    }
}
