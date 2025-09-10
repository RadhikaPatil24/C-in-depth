using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Frequency_Counter___Using_Dictionary
{
    internal class Frequency
    {
        public static void Frequencymain() { 
        Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty!");
                return;
            }

            FrequencyCounter counter = new FrequencyCounter();
        var frequency = counter.GetCharacterFrequency(input);

            Console.WriteLine("\nCharacter Frequency:");
            foreach (var item in frequency.OrderBy(k => k.Key))
            {
                Console.WriteLine($"{item.Key} - {item.Value}");
            }
        }
    }
    }

