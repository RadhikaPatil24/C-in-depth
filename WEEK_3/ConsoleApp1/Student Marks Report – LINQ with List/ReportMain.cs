using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1.Student_Marks_Report___LINQ_with_List
{
    internal class ReportMain
    {
        public static void StudentReport() 
        { 
        List<Student> students = new List<Student>();

        Console.Write("Enter number of students: ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Invalid number.");
                return;
            }

            for (int i = 0; i<count; i++)
            {
                Console.Write($"\nEnter name of student {i + 1}: ");
                string name = Console.ReadLine();

    Console.Write($"Enter marks for {name}: ");
                if (!double.TryParse(Console.ReadLine(), out double marks) || marks< 0 || marks> 100)
                {
                    Console.WriteLine("Invalid marks. Please enter a number between 0 and 100.");
                    i--;
                    continue;
                }

         students.Add(new Student(name, marks));
            }

            StudentReportGenerator reportGenerator = new StudentReportGenerator();
         reportGenerator.GenerateReport(students);
        }
    }
   }

