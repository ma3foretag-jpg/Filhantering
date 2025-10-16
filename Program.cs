using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
namespace Filhantering
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var options = new List<string> { "1995", "2000", "2002", "2005" };
            var question1 = new Questions("När skapades C#", options, 2);
            Console.WriteLine(question1.QuestionText);

            for (int i = 0; i<question1.AnswerOptions.Count; i++)
            {
                Console.WriteLine($"[{i+1}]- {question1.AnswerOptions[i]}");
            }

            Console.WriteLine("välje rätt svar>");
            int userAnswer = int.Parse(Console.ReadLine())-1;

            if (question1.IsCorrect(userAnswer))
            {
                Console.WriteLine("Rätt svar!");
            }
            else
            {
               Console.WriteLine("Fel svar!");
            }

            string content = $"{question1.QuestionText} \n" + 
                 string.Join("\n",question1.AnswerOptions) +
                             $"\n Rätt svar: {question1.CorrectAnswerIndex + 1}";

            string filePath = "Quiz.txt";
            File.WriteAllText(filePath, content);
            Console.WriteLine($"Frågan har sparats i filen: {filePath}");

            string[] readContent = File.ReadAllLines(filePath);
            string readQuestion = readContent[0];

            Console.WriteLine("Innehållet i filen:\n Frågan: " + readQuestion);

            for (int i = 1; i<=4; i++)
            {
                Console.WriteLine($"[{i}]- " + readContent[i]);
            }

            string correctAnswer = readContent[5];
            Console.WriteLine("\nCorrect answer is: " + correctAnswer);
        }
    }
}
