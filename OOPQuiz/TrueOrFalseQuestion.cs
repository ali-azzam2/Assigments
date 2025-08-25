namespace OOPQuiz
{
    internal class TrueOrFalseQuestion : Question
    {
        public TrueOrFalseQuestion(string body, int mark, Answer rightAnswer) : base(body, mark, CreateTrueFalseAnswers(), rightAnswer)
        {

        }
        public static Answer[] CreateTrueFalseAnswers()
        {
            return [new Answer(1, "True"), new Answer(2, "False")];
        }

    }
}
