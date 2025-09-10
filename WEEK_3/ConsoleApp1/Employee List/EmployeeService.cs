using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Employee_List
{
    internal class EmployeeService
    {
        public void ShowHighEarners(List<Employee> employees, decimal minSalary)
        {
            var highEarners = employees
                              .Where(e => e.Salary > minSalary)
                              .Select(e => e.Name)
                              .ToList();

            Console.WriteLine("\nHigh Earners: " + string.Join(", ", highEarners));
        }

        public void ShowGroupedByDepartment(List<Employee> employees)
        {
            var grouped = employees.GroupBy(e => e.Dept);

            Console.WriteLine("\nGrouped:");
            foreach (var group in grouped)
            {
                Console.WriteLine($"{group.Key}: {string.Join(", ", group.Select(e => e.Name))}");
            }
        }

        public void ShowMaxSalary(List<Employee> employees)
        {
            var maxSalaryEmp = employees
                               .OrderByDescending(e => e.Salary)
                               .FirstOrDefault();

            if (maxSalaryEmp != null)
                Console.WriteLine($"\nMax Salary: {maxSalaryEmp.Name} - {maxSalaryEmp.Salary}");
        }
    }
}
