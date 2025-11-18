using System.Diagnostics.Contracts;


class Questions
{
    public int Order { get; set; }
    public string Text { get; set; }
    public string[] Answers { get; set; }
    public int CorrectAnswerIndex { get; set; }

    public int QuestionNumber {get ; set;}

    public Questions(int order, string text, string[] answers, int correctAnswerIndex, int questionNumber)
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


