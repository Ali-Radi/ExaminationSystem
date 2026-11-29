using System;

namespace ExaminationSystem
{
    internal abstract class Exam
    {
        public int Time { get; set; } // duration in minutes
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        public Subject Subject { get; set; }

        protected Exam(int time, int numQuestions, Subject subject)
        {
            Time = time;
            NumberOfQuestions = numQuestions;
            Subject = subject;
            Questions = new Question[numQuestions];
        }

        public abstract void ShowExam();

        protected int[] TakeExam()
        {
            int[] userAnswers = new int[Questions.Length];
            for (int i = 0; i < Questions.Length; i++)
            {
                Questions[i].Display();
                Console.Write("Your answer ID: ");
                userAnswers[i] = int.Parse(Console.ReadLine()!);
            }
            return userAnswers;
        }
    }

    internal class FinalExam : Exam
    {
        public FinalExam(int time, int numQuestions, Subject subject) : base(time, numQuestions, subject) { }

        public override void ShowExam()
        {
            int[] userAnswers = TakeExam();
            int grade = 0;

            Console.WriteLine("\n--- Exam Result ---");
            for (int i = 0; i < Questions.Length; i++)
            {
                var q = Questions[i];
                Console.WriteLine($"{q.Body} | Your: {userAnswers[i]} | Right: {q.RightAnswer.Id} ({q.RightAnswer.Text})");
                if (userAnswers[i] == q.RightAnswer.Id)
                    grade += q.Mark;
            }
            Console.WriteLine($"Grade: {grade}");
        }
    }

    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int numQuestions, Subject subject) : base(time, numQuestions, subject) { }

        public override void ShowExam()
        {
            TakeExam();
            Console.WriteLine("\n--- Right Answers ---");
            foreach (var q in Questions)
                Console.WriteLine($"{q.Body} -> {q.RightAnswer.Text}");
        }
    }
}