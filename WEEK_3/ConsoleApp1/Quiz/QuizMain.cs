using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Quiz
{
    internal class QuizMain
    {
        public static void quizmain()
         {
            List<Question> quiz = new List<Question>
            {
                new Question("What is C#?",
                    new List<string> { "Language", "Fruit", "Car", "None" }, 'a'),

                new Question("Which company developed C#?",
                    new List<string> { "Google", "Microsoft", "Apple", "IBM" }, 'b'),

                new Question("What does OOP stand for?",
                    new List<string> { "Object Oriented Programming", "Open Online Platform", "Order Of Priority", "Overloaded Operator Processing" }, 'a'),

                new Question(".NET is primarily used for?",
                    new List<string> { "Web & App Development", "Cooking", "Gaming Console", "None" }, 'a'),

                new Question("Which symbol is used for single-line comments in C#?",
                    new List<string> { "//", "#", "--", "/* */" }, 'a')
            };

        int score = 0;

            for (int i = 0; i<quiz.Count; i++)
            {
                Console.WriteLine($"Q{i + 1}: {quiz[i].Text}");
                char optionChar = 'a';
                foreach (var option in quiz[i].Options)
                {
                    Console.WriteLine($"{optionChar}. {option}");
                    optionChar++;
                }

    Console.Write("Your Answer: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || input.Length != 1 || !"abcd".Contains(char.ToLower(input[0])))
                {
                    Console.WriteLine("Invalid choice! Moving to next question.\n");
                    continue;
                }

         if (char.ToLower(input[0]) == quiz[i].CorrectAnswer)
        {
                score++;
        }
              Console.WriteLine();
            }

            Console.WriteLine($"Final Score: {score}/{quiz.Count}");
        }
    }
    }

