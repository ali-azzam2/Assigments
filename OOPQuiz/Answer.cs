namespace OOPQuiz
{
    internal class Answer
    {
        public readonly int AnswerID;
        readonly string answerText;

        public Answer(int answerId, string answerText)
        {
            AnswerID = answerId;
            this.answerText = answerText;
        }

        public override string ToString() => answerText;
        
        public override bool Equals(object? obj)
        {
            Answer? other = obj as Answer;
            if (other == null) return false;
            return AnswerID == other.AnswerID;
        }

        public override int GetHashCode() => HashCode.Combine(answerText, AnswerID);
        
    }
}
