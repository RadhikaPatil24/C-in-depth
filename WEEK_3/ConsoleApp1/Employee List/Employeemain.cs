using ConsoleApp1.Employee_List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ConsoleApp1.Employee_List;


namespace ConsoleApp1.Employee_List
{
    internal class Employeemain
    {
       public  static void EmpMain()
        { 
            List<Employee> employees = new List<Employee>();

        Console.Write("Enter number of employees: ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Invalid number.");
                return;
            }

            for (int i = 0; i<count; i++)
            {
                Console.WriteLine($"\nEnter details for Employee {i + 1}:");

                Console.Write("Name: ");
                string name = Console.ReadLine();

               Console.Write("Department: ");
                string dept = Console.ReadLine();

                 Console.Write("Salary: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal salary))
                {
                    Console.WriteLine("Invalid salary. Skipping this employee.");
                    continue;
                }

           employees.Add(new Employee { Name = name, Dept = dept, Salary = salary });
            }

            // Delegate all operations to EmployeeService
            EmployeeService service = new EmployeeService();
          service.ShowHighEarners(employees, 50000);
          service.ShowGroupedByDepartment(employees);
          service.ShowMaxSalary(employees);
        }
    }
    }

