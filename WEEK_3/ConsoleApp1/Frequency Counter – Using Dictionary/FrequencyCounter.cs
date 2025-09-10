using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Frequency_Counter___Using_Dictionary
{
    internal class FrequencyCounter
    {
        public Dictionary<char, int> GetCharacterFrequency(string input)
        {
            Dictionary<char, int> frequency = new Dictionary<char, int>();

            foreach (char c in input.ToLower())
            {
                if (c == ' ') // Ignore spaces
                    continue;

                if (frequency.ContainsKey(c))
                    frequency[c]++;
                else
                    frequency[c] = 1;
            }

            return frequency;
        }
    }
}
