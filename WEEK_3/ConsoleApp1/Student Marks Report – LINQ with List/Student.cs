using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Student_Marks_Report___LINQ_with_List
{
    internal class Student
    {
        public string Name { get; set; }
        public double Marks { get; set; }

        public Student(string name, double marks)
        {
            Name = name;
            Marks = marks;
        }
    }
}
