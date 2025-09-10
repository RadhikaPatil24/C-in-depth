using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Studentsort
{
    class StudentOperations
    {
        public List<Student> SortByMarksDescending(List<Student> students)
        {
            return students
                .OrderByDescending(s => s.Marks)
                .ToList();
        }
    }
}
