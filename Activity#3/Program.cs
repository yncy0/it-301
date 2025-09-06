using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            string course;

            int grade;

            Console.Write("Enter your name: ");
            name = Console.ReadLine();

            Console.Write("Enter your course: ");
            course = Console.ReadLine();

            Console.Write("Enter your grade: ");
            grade = int.Parse(Console.ReadLine());

            Console.WriteLine("\nName: " + name);
            Console.WriteLine("Course: " + course);
            Console.WriteLine("Grade: " + grade + "\n");

            if (grade >= 98 && grade <= 100)
            {
                Console.WriteLine("Remarks: 1.0");
            }
            else if (grade >= 95 && grade <= 97)
            {
                Console.WriteLine("Remarks: 1.25");
            }
            else if (grade >= 92 && grade <= 94)
            {
                Console.WriteLine("Remarks: 1.50");
            }
            else if (grade >= 89 && grade <= 91)
            {
                Console.WriteLine("Remarks: 1.75");
            }
            else if (grade >= 86 && grade <= 88)
            {
                Console.WriteLine("Remarks: 2.0");
            }
            else if (grade >= 75 && grade <= 85)
            {
                Console.WriteLine("Remarks: Pass");
            }
            else 
            {
                Console.WriteLine("Remarks: Failed");
            }

        }
    }
}
