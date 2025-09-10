using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__in_depth
{
    struct Customer
    {
        public int Age { get; private set; }

        public Customer(int age) : this()
        {
            Age = age;
        }

        public int IncrementAge()
        {
            Age++;
            return Age;
        }
    }
     class Program
    {
        static void Main(string[] args)
        {
            var list = new List<Customer> { new Customer(age: 5) };
            Console.WriteLine("Initial Age: {0}", list[0].Age);
            list[0].IncrementAge();
            Console.WriteLine("Modified Age: {0}", list[0].Age);


            var array = new[] { new Customer(age: 5) };
            Console.WriteLine("Initial Age: {0}", array[0].Age);
            array[0].IncrementAge();
            Console.WriteLine("Modified Age: {0}", array[0].Age);
        }
    }
}
