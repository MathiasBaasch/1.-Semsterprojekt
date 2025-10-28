
class Questions
{
    public string Text { get; set; }
    public string[] Answers { get; set; }
    public int CorrectAnswerIndex { get; set; }

    public Questions(string text, string[] answers, int correctAnswerIndex)
    {
        Text = text;
        Answers = answers;
        CorrectAnswerIndex = correctAnswerIndex;

    }

    public bool CheckAnswers(int index)
    {
        return index == CorrectAnswerIndex;
    }

}
