using System;

namespace ExaminationSystem
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }

        protected Question(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
            AnswerList = answers;
            RightAnswer = rightAnswer;
        }

        public void Display()
        {
            Console.WriteLine($"\n{Header} ({Mark}m): {Body}");
            foreach (var a in AnswerList)
                Console.WriteLine($"{a.Id}. {a.Id}");
        }
    }

    internal class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark, int rightId)
            : base(header, body, mark, new[] { new Answer(1, "True"), new Answer(2, "False") }, null!)
        {
            RightAnswer = rightId == 1 ? AnswerList[0] : AnswerList[1];
        }
    }

    internal class McqQuestion : Question
    {
        public McqQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
            : base(header, body, mark, answers, rightAnswer)
        {
        }
    }
}