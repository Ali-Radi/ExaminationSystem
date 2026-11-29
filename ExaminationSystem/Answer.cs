using System;
using System.Collections.Generic;
using System.Text;

namespace ExaminationSystem
{
    internal class Answer : ICloneable
    {
        public int Id { get; set; }
        public string Text { get; set; }
     
        public Answer(int id, string text)
        {
            Id = id;
            Text = text;
        }
        public object Clone()
        {
            return new Answer(Id ,Text);
        }

        public override string ToString()
        {
            return $"[{Id}] {Text}";
        }
    }
}
