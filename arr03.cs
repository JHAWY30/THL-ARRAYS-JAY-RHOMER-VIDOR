using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float[] scores = new float[5];
            char[] grades = new char[5];

           
            for (int i = 0; i < scores.Length; i++)
            {
                Console.Write($"Enter score #{i + 1} (0-100): ");
                scores[i] = float.Parse(Console.ReadLine());

                //  using if-else
                if (scores[i] >= 90 && scores[i] <= 100)
                    grades[i] = 'A';
                else if (scores[i] >= 80)
                    grades[i] = 'B';
                else if (scores[i] >= 70)
                    grades[i] = 'C';
                else if (scores[i] >= 60)
                    grades[i] = 'D';
                else
                    grades[i] = 'F';
            }
                Console.WriteLine("\nResults:");
                for (int i = 0; i < scores.Length; i++)
                {
                    Console.Write($"Score: {scores[i]}% → Grade: {grades[i]} → Feedback: ");
                    switch (grades[i])
                    {
                        case 'A':
                            Console.WriteLine("Excellent work!");
                            break;
                        case 'B':
                            Console.WriteLine("Good job!");
                            break;
                        case 'C':
                            Console.WriteLine("Fair effort.");
                            break;
                        case 'D':
                            Console.WriteLine("Needs improvement. ");
                            break;
                        case 'F':
                            Console.WriteLine("Failing.");
                          
                        
                        break;

                    }
                }
            }
        }
    }
