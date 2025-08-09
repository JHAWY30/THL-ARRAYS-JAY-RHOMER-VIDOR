using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[5];
            int[,] grades = new int[5, 3];
            int[] totals = new int[5];


            Console.WriteLine("Enter the Names and grades for 5 Students:");

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"\nStudent #{i + 1} name: ");
                names[i] = Console.ReadLine();

                for (int j = 0; j < 3; j++)
                {
                    while (true)
                    {
                        Console.Write($"Grade for subject #{j + 1} (0-100): ");
                        if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 0 && grade <= 100)
                        {
                            grades[i, j] = grade;
                            totals[i] += grade;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid grade! Please enter a number between 0 and 100.");
                        }
                    }
                }
            }

            int[] indices = new int[5];
            for (int i = 0; i < 5; i++) indices[i] = i;

           
            for (int i = 0; i < 5 - 1; i++)
            {
                for (int j = i + 1; j < 5; j++)
                {
                    if (totals[indices[j]] > totals[indices[i]])
                    {
                        int temp = indices[i];
                        indices[i] = indices[j];
                        indices[j] = temp;
                    }
                }
            }

            // Display results
            Console.WriteLine("\nRanking Results:");
            for (int rank = 0; rank < 5; rank++)
            {
                int idx = indices[rank];
                Console.WriteLine($"Rank {rank + 1}: {names[idx]} → Total: {totals[idx]}");
            }

            Console.WriteLine($"\nTop Student: {names[indices[0]]} with {totals[indices[0]]} points!");
        }
    }
    }
