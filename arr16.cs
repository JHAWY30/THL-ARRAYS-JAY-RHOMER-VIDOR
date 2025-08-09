using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace THL_ACT_16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] symptoms = new string[5];

            Console.WriteLine("Enter Symptoms for 5 patients:");

            for (int i = 0; i < symptoms.Length; i++)
            {
                Console.Write($"Patient #{i + 1} symptom: ");
                symptoms[i] = Console.ReadLine().ToLower(); 
            }

            Console.WriteLine("\nDepartment Assignments:");
            for (int i = 0; i < symptoms.Length; i++)
            {
                string symptom = symptoms[i];
                string department;

                
                if (symptom.Contains("fever") || symptom.Contains("cough"))
                {
                    department = "General Medicine";
                }
                else if (symptom.Contains("injury") || symptom.Contains("burn"))
                {
                    department = "Emergency";
                }
                else
                {
                    department = "Refer to Specialist";
                }

                Console.WriteLine($"Patient #{i + 1}: Symptom - {symptom} → Department: {department}");
            }
        }
    }
}
