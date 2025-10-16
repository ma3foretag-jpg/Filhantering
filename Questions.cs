using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Filhantering
{
    internal class Questions
    {
        public string QuestionText { get; set; }
        public int CorrectAnswerIndex { get; set; }
        public List<string> AnswerOptions { get; set; }

        public Questions(string question, List<string> option, int answer)
        {
            QuestionText = question;
            AnswerOptions = option;
            CorrectAnswerIndex = answer;

        }

        public bool IsCorrect(int userAnswer)
        {
            return userAnswer == CorrectAnswerIndex;
        }
    }
}
