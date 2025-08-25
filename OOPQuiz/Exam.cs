using System.Diagnostics;
namespace OOPQuiz
{
    internal abstract class Exam
    {
        protected int numberOfQuestions;
        int currentQuestion;
        protected Question[]? questions;
        protected Stopwatch stopwatch;
        protected int examTime;

        protected Exam() { 
            stopwatch = new Stopwatch();
        }
        protected void SetTimeAndNumberOfQuestions()
        {
            numberOfQuestions = Helper.GetValidatedInput("Enter The number of questions", 1, 100);
            examTime = Helper.GetValidatedInput("Enter The time of exam from 30 to 180 min", 30, 180);
            questions = new Question[numberOfQuestions];
        }

        protected Answer[] CreateMCQAnswers()
        {
            Answer[] answers = new Answer[4];
            for (int j = 0; j < 4; j++)
            {
                Console.WriteLine($"Enter answer number {j + 1}");
                string choice = Console.ReadLine()!;
                answers[j] = new(j + 1, choice);
            }
            return answers;
        }
        protected MCQQuestion CreateMCQQuestion(string body, int mark)
        {
            var answers = CreateMCQAnswers();
            int rightAnswerIndex = Helper.GetValidatedInput("Enter the correct answer (1-4):", 1, 4);
            return new MCQQuestion(body, mark, answers, answers[rightAnswerIndex - 1]);
        }


        public void AddQuestion(Question question)
        {
            if (currentQuestion == numberOfQuestions)
            {
                throw new Exception("You reached the maximum number of questions");
            }
            questions![currentQuestion++] = question;
        }



        public void StartExam()
        {
            
            stopwatch.Start();

            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.WriteLine($"\n\nQuestion {i + 1} : {questions![i]} \t {questions[i].Mark}");

                int len = questions[i].Answers.Length;
                for (int j = 0; j < len; j++)
                    Console.WriteLine($"{j + 1} : {questions[i].Answers[j]}");

                int userIdAnswer = Helper.GetValidatedInput("Enter the number of answer", 1 , len);
                
                questions[i].AnswerQuestion(questions[i].Answers[userIdAnswer - 1]);

            }
            stopwatch.Stop();
        }

        public abstract void MakeExam();
        public abstract void ShowAnswers();
    }
}
