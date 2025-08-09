using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] votes = new string[10];
            int countA = 0, countB = 0, countC = 0;

            Console.WriteLine("Candidates: Sam, Angela, Nicole");
            Console.WriteLine("Enter 10 votes:");

            for (int i = 0; i < votes.Length; i++)
            {
                Console.Write($"Vote #{i + 1}: ");
                string input = Console.ReadLine().Trim().ToLower();

                if (input == "sam" )
                {
                    countA++;
                    votes[i] = "Sam";
                }
                else if (input == "angela")
                {
                    countB++;
                    votes[i] = "Angela";
                }
                else if (input == "nicole")
                {
                    countC++;
                    votes[i] = "Nicole";
                }
                else
                {
                    Console.WriteLine("Invalid vote!");
                    votes[i] = "Invalid";
                }
            }

            
            Console.WriteLine("\nVote Results:");
            Console.WriteLine($"Sam: {countA}");
            Console.WriteLine($"Angela: {countB}");
            Console.WriteLine($"Nicole: {countC}");

            // Determine winner
            string winner;
            if (countA > countB && countA > countC)
                winner = "Sam";
            else if (countB > countA && countB > countC)
                winner = "Angela";
            else if (countC > countA && countC > countB)
                winner = "Nicole";
            else
                winner = "Tie";

            Console.WriteLine($"\nThe is Winner: {winner}");
        }
    }
}
