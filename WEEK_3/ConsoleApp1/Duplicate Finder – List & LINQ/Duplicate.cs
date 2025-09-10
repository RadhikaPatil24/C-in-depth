using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Duplicate_Finder___List___LINQ
{
    internal class Duplicate
    {
        public static void Duplicatemain()
        {
            Console.WriteLine("Enter integers separated by spaces:");
            string input = Console.ReadLine();

            List<int> numbers = input
                .Split(' ', (char)StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();

            DuplicateFinder finder = new DuplicateFinder();
            finder.FindAndDisplayDuplicates(numbers);
        }
    }
}
