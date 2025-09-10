using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Studentsort
{
    internal class Studentmain
    {
        public static void sortmain()
        {
          
                List<Student> students = new List<Student>();

                Console.Write("Enter number of students: ");
                if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
                {
                    Console.WriteLine("Invalid number!");
                    return;
                }

                for (int i = 0; i < count; i++)
                {
                    Console.Write($"Enter name of student {i + 1}: ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Name cannot be empty!");
                        i--;
                        continue;
                    }

                    Console.Write($"Enter marks for {name}: ");
                    if (!int.TryParse(Console.ReadLine(), out int marks) || marks < 0 || marks > 100)
                    {
                        Console.WriteLine("Invalid marks! Enter a number between 0 and 100.");
                        i--;
                        continue;
                    }

                    students.Add(new Student { Name = name, Marks = marks });
                }

                StudentOperations ops = new StudentOperations();
                var sortedStudents = ops.SortByMarksDescending(students);

                Console.WriteLine("\nSorted Students by Marks (High to Low):");
                foreach (var student in sortedStudents)
                {
                    Console.WriteLine($"{student.Name} - {student.Marks}");
                }
            }
        }
    }

