namespace OOPQuiz
{
    internal class FinalExam : Exam
    {
        int grade;
        private TrueOrFalseQuestion CreateTrueFalseQuestion(string body, int mark)
        {
            int rightAnswerChoice = Helper.GetValidatedInput("Enter correct answer:\n1. True\n2. False", 1, 2);
            var rightAnswer = new Answer(rightAnswerChoice, rightAnswerChoice == 1 ? "True" : "False");
            return new TrueOrFalseQuestion(body, mark, rightAnswer);
        }

        public override void MakeExam()
        {
            SetTimeAndNumberOfQuestions();

            for (int i = 0; i < numberOfQuestions; i++)
            {
                CreateFinalExamQuestion(i + 1);
            }
        }
        private void CreateFinalExamQuestion(int i)
        {
            Console.WriteLine($"\nQuestion Number {i}");
            int type = Helper.GetValidatedInput("Enter 1 for Mcq Question or 2 for true and False Question", 1, 2);

            int mark = Helper.GetValidatedInput("Enter Question Grade from 1 to 100", 1, 100);

            Console.WriteLine("Enter The Question Body");
            string body = Console.ReadLine()!;

            
            if (type == 1)
            { 
                AddQuestion(CreateMCQQuestion(body, mark));
            }
            else
            {
                AddQuestion(CreateTrueFalseQuestion(body, mark));
            }       
        }
  
        
        public override void ShowAnswers()
        {
            
            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.WriteLine($"Question {i + 1} : {questions![i]}");

                Console.WriteLine(questions[i].GetUserAnswer());
                Console.WriteLine(questions[i].GetRightAnswer());

                grade += questions[i].Score();
            }
            Console.WriteLine($"You had take {stopwatch.Elapsed}");
            Console.WriteLine($"Your Score is {grade}");
            
        }
    }
}
