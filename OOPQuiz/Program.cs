namespace OOPQuiz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new(1, "CS");
            subject.CreateExam();
        }
    }
}
