using System.Diagnostics.Contracts;

public enum Kontinent { Afrika, Asien }
public enum GameLevel { Niveau1, Niveau2, Niveau3, Niveau4, Niveau5, Niveau6, Niveau7, Niveau8, Niveau9, Niveau10 }
public enum ContextType { Viden, Spørgsmål }



class Questions
{
    public int Order { get; set; }
    public string Text { get; set; }
    public string[] Answers { get; set; }
    public int CorrectAnswerIndex { get; set; }
    public Kontinent Space { get; set; }
    public ContextType Context { get; set; }

    public int QuestionNumber {get ; set;}

    /// <summary>
    /// Implatation of parameter.
    /// </summary>
    /// <param name="text"></param>
    /// <param name="answers"></param>
    /// <param name="correctAnswerIndex"></param>
    public Questions(int order, string text, string[] answers, int correctAnswerIndex, Kontinent space, GameLevel Level, ContextType context, int questionNumber)
    {
        Text = text;
        Answers = answers;
        CorrectAnswerIndex = correctAnswerIndex;
        Space = space;
        Level = Level;
        Context = context;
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


