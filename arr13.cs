using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] emails = new string[5];

            Console.WriteLine("Enter 5 Email ASddresses:");

            for (int i = 0; i < emails.Length; i++)
            {
                Console.Write($"Email #{i + 1}: ");
                emails[i] = Console.ReadLine();
            }

            Console.WriteLine("\nValidation Results:");
            for (int i = 0; i < emails.Length; i++)
            {
                string email = emails[i];

                if (email.Contains("@") && (email.EndsWith(".com") || email.EndsWith(".edu")))
                {
                    int atIndex = email.IndexOf('@');
                    string username = email.Substring(0, atIndex);
                    Console.WriteLine($"Email #{i + 1}: Valid → Username: {username}");
                }
                else
                {
                    Console.WriteLine($"Email #{i + 1}: Invalid");
                }
            }
        }
    }
}

