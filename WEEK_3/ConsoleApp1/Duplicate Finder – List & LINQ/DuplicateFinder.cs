using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Duplicate_Finder___List___LINQ
{
    internal class DuplicateFinder
    {
        public void FindAndDisplayDuplicates(List<int> numbers)
        {
            var duplicates = numbers
                .GroupBy(n => n)                // Group by number
                .Where(g => g.Count() > 1)       // Keep only numbers with count > 1
                .Select(g => g.Key)              // Select the number
                .ToList();

            if (duplicates.Count > 0)
            {
                Console.WriteLine("Duplicates: " + string.Join(", ", duplicates));
            }
            else
            {
                Console.WriteLine("No duplicates found.");
            }
        }
    }
}
