using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1.Student_Marks_Report___LINQ_with_List
{
    internal class StudentReportGenerator
    {
        public void GenerateReport(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students in the list.");
                return;
            }

            // Calculate average
            double average = students.Average(s => s.Marks);

            // Get top marks
            double topMarks = students.Max(s => s.Marks);

            // Find top scorers
            var topScorers = students.Where(s => s.Marks == topMarks);

            // Above average students
            var aboveAverage = students.Where(s => s.Marks > average);

            Console.WriteLine("\n--- Report ---");
            Console.WriteLine("Top Scorer(s):");
            foreach (var ts in topScorers)
                Console.WriteLine($"{ts.Name} - {ts.Marks}");

            Console.WriteLine($"\nAverage Marks: {average:F2}");

            Console.WriteLine("\nStudents Above Average:");
            foreach (var student in aboveAverage)
                Console.WriteLine($"{student.Name} - {student.Marks}");
        }
    }

}