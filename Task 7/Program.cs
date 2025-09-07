namespace ExaminationSystem_oop
{
    internal abstract class Question
    {
        public string Body { get; set; }
        public string Answer { get; set; }
        public int Degree { get; set; }

        protected Question(string body, string answer, int degree)
        {
            Body = body;
            Answer = answer;
            Degree = degree;
        }

        public abstract bool AnswerQuestion(string answer);
    }

    internal class TrueOrFalseQuestion : Question
    {
        public TrueOrFalseQuestion(string body, string answer, int degree) : base(body, answer, degree) { }

        public override bool AnswerQuestion(string answer)
        {
            return answer.ToLower() == Answer.ToLower();
        }
    }

    internal class ChooseOneQuestion : Question
    {
        public string Choice1 { get; set; }
        public string Choice2 { get; set; }
        public string Choice3 { get; set; }
        public string Choice4 { get; set; }

        public ChooseOneQuestion(string body, string choice1, string choice2, string choice3, string choice4, string answer, int degree)
            : base(body, answer, degree)
        {
            Choice1 = choice1;
            Choice2 = choice2;
            Choice3 = choice3;
            Choice4 = choice4;
        }

        public override bool AnswerQuestion(string answer)
        {
            return answer.ToLower() == Answer.ToLower();
        }
    }

    internal class MultipleChoiceQuestion : Question
    {
        public string Choice1 { get; set; }
        public string Choice2 { get; set; }
        public string Choice3 { get; set; }
        public string Choice4 { get; set; }

        public MultipleChoiceQuestion(string body, string choice1, string choice2, string choice3, string choice4, string answer, int degree)
            : base(body, answer, degree)
        {
            Choice1 = choice1;
            Choice2 = choice2;
            Choice3 = choice3;
            Choice4 = choice4;
        }

        public override bool AnswerQuestion(string answer)
        {
            return answer.ToLower() == Answer.ToLower();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Question> exam = new List<Question>();

            Console.WriteLine("How many questions?");
            int x = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < x; i++)
            {
                Console.WriteLine("What type you need?\n1: True/False\n2: Choose One\n3: Multiple Choice");
                int j = Convert.ToInt32(Console.ReadLine());

                switch (j)
                {
                    case 1:
                        Console.WriteLine("Enter question:");
                        string question = Console.ReadLine();
                        Console.WriteLine("Select correct answer (true/false):");
                        string answer = Console.ReadLine();
                        Console.WriteLine("Degree:");
                        int degree = Convert.ToInt32(Console.ReadLine());
                        var q1 = new TrueOrFalseQuestion(question, answer, degree);
                        exam.Add(q1);
                        break;

                    case 2:
                        Console.WriteLine("Enter question:");
                        string q = Console.ReadLine();

                        Console.Write("Enter choice 1: ");
                        string ch1 = Console.ReadLine();
                        Console.Write("Enter choice 2: ");
                        string ch2 = Console.ReadLine();
                        Console.Write("Enter choice 3: ");
                        string ch3 = Console.ReadLine();
                        Console.Write("Enter choice 4: ");
                        string ch4 = Console.ReadLine();

                        Console.WriteLine("Enter correct answer:");
                        string ans = Console.ReadLine();
                        Console.WriteLine("Degree:");
                        int de = Convert.ToInt32(Console.ReadLine());

                        var q2 = new ChooseOneQuestion(q, ch1, ch2, ch3, ch4, ans, de);
                        exam.Add(q2);
                        break;

                    case 3:
                        Console.WriteLine("Enter question:");
                        string quuest = Console.ReadLine();

                        Console.Write("Enter choice 1: ");
                        string cho1 = Console.ReadLine();
                        Console.Write("Enter choice 2: ");
                        string cho2 = Console.ReadLine();
                        Console.Write("Enter choice 3: ");
                        string cho3 = Console.ReadLine();
                        Console.Write("Enter choice 4: ");
                        string cho4 = Console.ReadLine();

                        Console.WriteLine("Enter correct answer (you can separate multiple answers with commas):");
                        string anss = Console.ReadLine();
                        Console.WriteLine("Degree:");
                        int dde = Convert.ToInt32(Console.ReadLine());

                        var q3 = new MultipleChoiceQuestion(quuest, cho1, cho2, cho3, cho4, anss, dde);
                        exam.Add(q3);
                        break;

                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        i--;
                        break;
                }
            }

            Console.WriteLine("      START EXAM      ");
            int grade = 0;
            string incorrect = "";
            int count = 0;

            foreach (var q in exam)
            {
                count++;
                Console.WriteLine($"Question {count}: {q.Body}");

                if (q is MultipleChoiceQuestion mc)
                {
                    Console.WriteLine("Choose more than one answer (separate them with commas):");
                    Console.WriteLine($"1: {mc.Choice1}");
                    Console.WriteLine($"2: {mc.Choice2}");
                    Console.WriteLine($"3: {mc.Choice3}");
                    Console.WriteLine($"4: {mc.Choice4}");
                }
                else if (q is ChooseOneQuestion ch)
                {
                    Console.WriteLine("Choose one:");
                    Console.WriteLine($"1: {ch.Choice1}");
                    Console.WriteLine($"2: {ch.Choice2}");
                    Console.WriteLine($"3: {ch.Choice3}");
                    Console.WriteLine($"4: {ch.Choice4}");
                }
                else if (q is TrueOrFalseQuestion)
                {
                    Console.WriteLine("Choose: true / false");
                }

                Console.WriteLine("Enter your answer:");
                string youranswer = Console.ReadLine();

                if (q.AnswerQuestion(youranswer))
                {
                    grade += q.Degree;
                }
                else
                {
                    incorrect += q.Body;
                }
            }

            Console.WriteLine($"Your grade is : {grade}");
            if (incorrect != "")
            {
                Console.WriteLine($"Your  answers incorrect were in  {incorrect}");
            }
        }
    }

}