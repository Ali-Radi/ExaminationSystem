using System;

namespace ExaminationSystem
{
    internal class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Exam Exam { get; set; }

        public Subject(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void CreateExam()
        {
            Console.Write("Exam type (1 = Final, 2 = Practical): ");
            int type = int.Parse(Console.ReadLine()!);

            Console.Write("Time (minutes): ");
            int time = int.Parse(Console.ReadLine()!);

            Console.Write("Number of questions: ");
            int count = int.Parse(Console.ReadLine()!);

            Exam = type == 1
                ? new FinalExam(time, count, this)
                : new PracticalExam(time, count, this);

            for (int i = 0; i < count; i++)
            {
                int qType = 2; // 1 = T/F, 2 = MCQ
                if (type == 1)
                {
                    Console.Write("Question type (1 = True/False, 2 = MCQ): ");
                    qType = int.Parse(Console.ReadLine()!);
                }

                Console.Write("Header: ");
                string header = Console.ReadLine()!;

                Console.Write("Body: ");
                string body = Console.ReadLine()!;

                Console.Write("Mark: ");
                int mark = int.Parse(Console.ReadLine()!);

                if (type == 1 && qType == 1)
                {
                    Console.Write("Right answer (1 = True, 2 = False): ");
                    int rightId = int.Parse(Console.ReadLine()!);
                    Exam.Questions[i] = new TrueFalseQuestion(header, body, mark, rightId);
                }
                else
                {
                    Console.Write("Number of answers: ");
                    int ansCount = int.Parse(Console.ReadLine()!);
                    Answer[] answers = new Answer[ansCount];

                    for (int j = 0; j < ansCount; j++)
                    {
                        Console.Write($"Answer {j + 1} text: ");
                        answers[j] = new Answer(j + 1, Console.ReadLine()!);
                    }

                    Console.Write("Right answer ID: ");
                    int rightId = int.Parse(Console.ReadLine()!);
                    Exam.Questions[i] = new McqQuestion(header, body, mark, answers, answers[rightId - 1]);
                }
            }
        }
    }
}