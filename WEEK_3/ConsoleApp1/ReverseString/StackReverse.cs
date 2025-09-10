using System;
using System.Collections.Generic;

namespace ReverseStringUsingStack
{
    class StackReverse
    {
        public static void StackMain()
        {
            Console.Write("Enter a string to reverse: ");
            string input = Console.ReadLine();

            // Validate input
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid input! Please enter a non-empty string.");
                return;
            }

            string reversed = ReverseUsingStack(input);
            Console.WriteLine($"Reversed string: {reversed}");
        }

        static string ReverseUsingStack(string str)
        {
            Stack<char> stack = new Stack<char>();

            // Push each character onto the stack
            foreach (char c in str)
            {
                stack.Push(c);
            }

            // Pop all characters to build reversed string
            char[] reversedArray = new char[stack.Count];
            int index = 0;
            while (stack.Count > 0)
            {
                reversedArray[index++] = stack.Pop();
            }

            return new string(reversedArray);
        }
    }
}
