using System;

namespace StringReferenceDemo
{
    class Memorycheck
    {
        public static void StringMemoryMain()
        {
            Console.Write("Enter a string value: ");
            string userInput = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine("Invalid input! Please enter a non-empty string.");
                userInput = Console.ReadLine();
            }

            // User input string
            string a = userInput;

            // New runtime string with same value
            string b = new string(userInput.ToCharArray());

            Console.WriteLine($"Reference equals before intern: {object.ReferenceEquals(a, b)}");

            // Intern both so they point to same reference
            a = string.Intern(a);
            b = string.Intern(b);

            Console.WriteLine($"After Intern: {object.ReferenceEquals(a, b)}");
        }
       
    }
   }
