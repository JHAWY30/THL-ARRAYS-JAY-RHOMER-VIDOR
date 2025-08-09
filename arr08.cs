using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] passwords = new string[4];

            Console.WriteLine("Enter 4 Passwords:");

            for (int i = 0; i < passwords.Length; i++)
            {
                Console.Write($"Password #{i + 1}: ");
                passwords[i] = Console.ReadLine();
            }

            Console.WriteLine("\nValidation Results:");
            for (int i = 0; i < passwords.Length; i++)
            {
                string pwd = passwords[i];
                bool hasUppercase = false;

                // Check for uppercase
                foreach (char c in pwd)
                {
                    if (char.IsUpper(c))
                    {
                        hasUppercase = true;
                        break;
                    }
                }

                if (pwd.Length >= 6 && hasUppercase)
                {
                    Console.WriteLine($"Password #{i + 1}: Valid");
                }
                else
                {
                    Console.WriteLine($"Password #{i + 1}: Invalid");
                }
            }
        }
    }
}

