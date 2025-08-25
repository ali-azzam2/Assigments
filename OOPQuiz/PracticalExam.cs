namespace OOPQuiz
{
    internal class PracticalExam : Exam
    {
        

        public override void MakeExam()
        {
            SetTimeAndNumberOfQuestions();
            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.WriteLine($"\nQuestion Number {i + 1}");

                int mark = Helper.GetValidatedInput("Enter Question Grade", 1, int.MaxValue);

                Console.WriteLine("Enter The Question Body");
                string body = Console.ReadLine()!;
                AddQuestion(CreateMCQQuestion(body, mark));
            }
        }

        public override void ShowAnswers()
        {
            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.WriteLine($"\n Question {i + 1}");
                Console.WriteLine($"{questions![i]}");
                Console.WriteLine(questions[i].GetRightAnswer());
            }
        }
    }
}
