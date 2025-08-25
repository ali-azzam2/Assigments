namespace OOPQuiz
{
    internal abstract class Question
    {
        //string header;
        string body;
        public readonly int Mark;
        public readonly Answer[] Answers;
        Answer rightAnswer;
        Answer? userAnswer;

        public Question(string body, int mark, Answer[] answers, Answer rightAnswer)
        {
            //this.header = header;
            this.body = body;
            Mark = mark;
            Answers = answers;
            this.rightAnswer = rightAnswer;
        }

        public void AnswerQuestion(Answer answer) =>  userAnswer = answer;
        public string GetRightAnswer() => $"Right Answer => {rightAnswer}";

        public string GetUserAnswer() => $"Your Answer => {userAnswer}";
        public int Score() => rightAnswer.Equals(userAnswer) ? Mark : 0;
        public override string ToString() => body;

        

        
    }
}
