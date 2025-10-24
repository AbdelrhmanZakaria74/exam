using System;
using System.Collections.Generic;
using System.Linq;

namespace ExaminationSystem
{
    // Answer class
    public class Answer : ICloneable
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }
        public object Clone()
        {
            return new Answer(AnswerId, string.Copy(AnswerText));
        }

        public override string ToString() => $"{AnswerId}. {AnswerText}";
    }

    
    // Base Question class
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public double Mark { get; set; }
        public List<Answer> Answers { get; set; } = new List<Answer>();

        
        public int CorrectAnswerId { get; set; }

        protected Question(string header, string body, double mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        
        protected Question(string header, double mark) : this(header, string.Empty, mark) { }

        public abstract bool IsAnswerCorrect(int chosenAnswerId);

        public virtual object Clone()
        {
            var copy = (Question)MemberwiseClone();
            copy.Answers = this.Answers.Select(a => (Answer)a.Clone()).ToList();
            
            return copy;
        }

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return other.Mark.CompareTo(this.Mark);
        }

        public override string ToString()
        {
            return $"{Header} - {Body} (Mark: {Mark})";
        }
    }
    
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, double mark, bool correctIsTrue)
            : base(header, body, mark)
        {
            Answers.Add(new Answer(1, "True"));
            Answers.Add(new Answer(2, "False"));
            CorrectAnswerId = correctIsTrue ? 1 : 2;
        }

        public override bool IsAnswerCorrect(int chosenAnswerId)
        {
            return chosenAnswerId == CorrectAnswerId;
        }

        public override string ToString()
        {
            return base.ToString() + " [True/False]";
        }

        public override object Clone()
        {
            return base.Clone();
        }
    }
    
    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, double mark, IEnumerable<Answer> choices, int correctAnswerId)
            : base(header, body, mark)
        {
            if (choices != null)
                Answers.AddRange(choices.Select(c => new Answer(c.AnswerId, c.AnswerText)));
            CorrectAnswerId = correctAnswerId;
        }

        public override bool IsAnswerCorrect(int chosenAnswerId)
        {
            return chosenAnswerId == CorrectAnswerId;
        }

        public override string ToString()
        {
            return base.ToString() + " [MCQ]";
        }

        public override object Clone()
        {
            return base.Clone();
        }
    }

    // Base Exam
    
    public abstract class Exam
    {
        public TimeSpan TimeOfExam { get; set; }
        public int NumberOfQuestions => Questions?.Count ?? 0;
        public List<Question> Questions { get; set; } = new List<Question>();
        public Subject Subject { get; set; }

        protected Exam(TimeSpan timeOfExam)
        {
            TimeOfExam = timeOfExam;
        }
        public void AddQuestion(Question q)
        {
            if (q == null) throw new ArgumentNullException(nameof(q));
            Questions.Add((Question)q.Clone()); 
        }

        public abstract void ShowExam();
    }

    public class FinalExam : Exam
    {
        public FinalExam(TimeSpan timeOfExam) : base(timeOfExam) { }

        public override void ShowExam()
        {
            Console.WriteLine($"--- Final Exam for Subject: {Subject?.Name ?? "Unknown"} ---");
            Console.WriteLine($"Time allowed: {TimeOfExam}");
            Console.WriteLine($"Number of questions: {NumberOfQuestions}\n");

            double totalMarks = Questions.Sum(q => q.Mark);
            double gainedMarks = 0.0;

            for (int i = 0; i < Questions.Count; i++)
            {
                var q = Questions[i];
                Console.WriteLine($"Q{i + 1}: {q.Header}");
                Console.WriteLine(q.Body);
                foreach (var a in q.Answers)
                {
                    Console.WriteLine($"   {a}");
                }

                int chosen = ReadAnswerFromUser(q);
                bool correct = q.IsAnswerCorrect(chosen);
                if (correct) gainedMarks += q.Mark;

                Console.WriteLine(correct ? "Correct." : $"Wrong. (Correct Ans ID: {q.CorrectAnswerId})");
                Console.WriteLine();
            }

            double percentage = totalMarks > 0 ? (gainedMarks / totalMarks) * 100.0 : 0.0;
            Console.WriteLine("----- Final Results -----");
            Console.WriteLine($"Total Marks: {gainedMarks} / {totalMarks}");
            Console.WriteLine($"Grade: {percentage:0.##}%");
            Console.WriteLine("\nDetailed Questions & Correct Answers:");
            for (int i = 0; i < Questions.Count; i++)
            {
                var q = Questions[i];
                Console.WriteLine($"Q{i + 1}: {q.Header}");
                Console.WriteLine($"  Correct Answer: {q.CorrectAnswerId}");
            }
        }

        private int ReadAnswerFromUser(Question q)
        {
            Console.Write("Your answer (enter AnswerId): ");
            while (true)
            {
                var input = Console.ReadLine();
                if (int.TryParse(input, out int id) && q.Answers.Any(a => a.AnswerId == id))
                    return id;
                Console.Write("Invalid entry. Enter one of the displayed AnswerId values: ");
            }
        }
    }
    public class PracticalExam : Exam
    {
        public PracticalExam(TimeSpan timeOfExam) : base(timeOfExam) { }

        public override void ShowExam()
        {
            Console.WriteLine($"--- Practical Exam for Subject: {Subject?.Name ?? "Unknown"} ---");
            Console.WriteLine($"Time allowed: {TimeOfExam}");
            Console.WriteLine($"Number of questions: {NumberOfQuestions}\n");

            for (int i = 0; i < Questions.Count; i++)
            {
                var q = Questions[i];
                Console.WriteLine($"Q{i + 1}: {q.Header}");
                Console.WriteLine(q.Body);
                foreach (var a in q.Answers)
                {
                    Console.WriteLine($"   {a}");
                }

                int chosen = ReadAnswerFromUser(q);
                bool correct = q.IsAnswerCorrect(chosen);

                Console.WriteLine(correct ? "Correct." : "Wrong.");
                var right = q.Answers.FirstOrDefault(a => a.AnswerId == q.CorrectAnswerId);
                Console.WriteLine($"Right Answer: {(right != null ? right.ToString() : q.CorrectAnswerId.ToString())}");
                Console.WriteLine();
            }

            Console.WriteLine("Practical exam finished. Right answers were shown after each question.");
        }

        private int ReadAnswerFromUser(Question q)
        {
            Console.Write("Your answer (enter AnswerId): ");
            while (true)
            {
                var input = Console.ReadLine();
                if (int.TryParse(input, out int id) && q.Answers.Any(a => a.AnswerId == id))
                    return id;
                Console.Write("Invalid entry. Enter one of the displayed AnswerId values: ");
            }
        }
    }

    
    // Subject class 
    
    public class Subject
    {
        public int SubjectId { get; set; }
        public string Name { get; set; }
        public Exam Exam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            Name = name;
        }

        
        public void CreateExam(string examType, TimeSpan timeOfExam)
        {
            switch (examType?.ToLower())
            {
                case "final":
                    Exam = new FinalExam(timeOfExam) { Subject = this };
                    break;
                case "practical":
                    Exam = new PracticalExam(timeOfExam) { Subject = this };
                    break;
                default:
                    throw new ArgumentException("Unknown exam type. Use 'final' or 'practical'.");
            }
        }

        public override string ToString() => $"Subject {SubjectId}: {Name}";
    }
    class Program
    {
        static void Main(string[] args)
        {
            
            var subject = new Subject(1, "Software Engineering");
            subject.CreateExam("final", TimeSpan.FromHours(2));

            // add questions
            // 1) True/False
            var q1 = new TrueFalseQuestion(
                header: "Q1: OOP supports encapsulation?",
                body: "Is encapsulation one of the core OOP principles?",
                mark: 2,
                correctIsTrue: true
            );
            subject.Exam.AddQuestion(q1);

            // 2) MCQ for Final (choose one)
            var mcqChoices = new List<Answer>
            {
                new Answer(1, "Use interface when you want multiple inheritance of behavior"),
                new Answer(2, "Use sealed classes to allow inheritance"),
                new Answer(3, "Use abstract classes when you need instances"),
                new Answer(4, "Use private constructors to extend class externally")
            };
            var q2 = new MCQQuestion(
                header: "Q2: When to use abstract class?",
                body: "Which statement best describes an abstract class?",
                mark: 3,
                choices: mcqChoices,
                correctAnswerId: 1
            );
            subject.Exam.AddQuestion(q2);

            // 3) Another MCQ
            var mcq2Choices = new List<Answer>
            {
                new Answer(1, "O(1)"),
                new Answer(2, "O(n)"),
                new Answer(3, "O(n^2)"),
                new Answer(4, "O(log n)")
            };
            var q3 = new MCQQuestion(
                header: "Q3: Complexity of linear search",
                body: "What is the worst-case time complexity of linear search?",
                mark: 5,
                choices: mcq2Choices,
                correctAnswerId: 2
            );
            subject.Exam.AddQuestion(q3);

            
            subject.Exam.ShowExam();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
