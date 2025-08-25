namespace OOPQuiz
{
    internal class Subject
    {
        int subjectID;
        string subjectName;
        Exam? exam;

        public Subject(int subjectID, string subjectName)
        {
            this.subjectID = subjectID;
            this.subjectName = subjectName;
        }

        public void CreateExam()
        {
            Console.WriteLine($"Exam for subject {subjectName}");
            int type = Helper.GetValidatedInput("Enter 1 for practical Exam and 2 for Final Exam", 1, 2);
            if (type == 1)
                exam = new PracticalExam();
            else if (type == 2)
                exam = new FinalExam();

            exam!.MakeExam();

            char choice;
            Console.WriteLine("Do you want to start the exam? [y / n]");
            choice = char.Parse(Console.ReadLine()!);
            if(choice == 'y')
            {
                exam.StartExam();
                exam.ShowAnswers();
            }
          
        }
    }
}
