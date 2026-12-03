using System;
using System.Collections.Generic;
using System.Text;


namespace TreasureHunt
{
    public class Clue
    {
        public string Question { get; set; }
        public string Hint { get; set; }

        private string answer;

        public Clue(string question, string hint, string answer)
        {
            Question = question;
            Hint = hint;
            this.answer = answer;
        }

        public bool TryAnswer(string userAnswer)
        {
            return userAnswer.Trim().ToLower() == answer.ToLower();
        }
    }
}