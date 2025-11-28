using System.Diagnostics.Contracts;


class Questions
{
    public int Order;
    public string Text;
    public string[] Answers;
    public int CorrectAnswerIndex;

    public int QuestionNumber;

    public Questions(string text, string[] answers, int correctAnswerIndex, int questionNumber)
    {
        Text = text;
        Answers = answers;
        CorrectAnswerIndex = correctAnswerIndex;
        QuestionNumber = questionNumber;

    }
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public bool CheckAnswers(int index)
    {
        return index == CorrectAnswerIndex;
    }
}


