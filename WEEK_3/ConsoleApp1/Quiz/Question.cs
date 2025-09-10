using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Question
    {

        public string Text { get; set; }
        public List<string> Options { get; set; }
        public char CorrectAnswer { get; set; }

        public Question(string text, List<string> options, char correctAnswer)
        {
            Text = text;
            Options = options;
            CorrectAnswer = char.ToLower(correctAnswer);
        }
    }
}

