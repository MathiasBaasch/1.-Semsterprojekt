using System.Diagnostics.Contracts;

// Questions calss
class Questions
{

    // All atributes out questions have
    public int Order;
    public string Text;
    public string[] Answers;
    public int CorrectAnswerIndex;

    public int QuestionNumber;
// Constructor for the question object
    public Questions(string text, string[] answers, int correctAnswerIndex, int questionNumber)
    {
        Text = text;
        Answers = answers;
        CorrectAnswerIndex = correctAnswerIndex;
        QuestionNumber = questionNumber;

    }
    // Method so we can get on which index number the correct answer is
    public bool CheckAnswers(int index)
    {
        return index == CorrectAnswerIndex;
    }
}


