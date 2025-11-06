/* Space class for modeling spaces (rooms, caves, ...)
 */

 ///test 

class Space : Path {

  private readonly List<Questions> _questions = new();
  private bool _asked = false;
  public Space (String name) : base(name)
  {
  }
  
  public void Welcome () 
  {
    
    Console.WriteLine( "\n" + Player.playername + ", du er nu ved " + name);
    // Metode til at kalde et spørgsmål
    Console.WriteLine("Sulten er nu på " + Levels.hunger + "% og fattigdommen er nu på " + Levels.poverty + "%");
    HashSet<string> exits = edges.Keys.ToHashSet();
    
    

    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine("Mulige veje:");
    foreach (String exit in exits)
    {
      Console.WriteLine(" - " + exit);
    }
        Console.ForegroundColor = ConsoleColor.Green;
        AskQuestionsIfAny();

    if (Levels.hunger > 99)
    {
        Console.WriteLine("Fattigdommen er så høj at ingen har råd til mad, alle sulter og ender i landsbyen ender med at dø. Du har tabte!");
        Environment.Exit(0);
    }
  }
  
  public void Goodbye () {
  }

  public override Space FollowEdge(string direction)
  {
    return (Space)(base.FollowEdge(direction));
  }

  public void AddQuestion(Questions q) => _questions.Add(q);

  private void AskQuestionsIfAny()
  {
    if (_asked || _questions.Count == 0) return;
    RunQuestions();
    _asked = true;
  }

  private void RunQuestions()
  {
    var ordered = _questions.OrderBy(q => q.Order).ToList();
    var levels = new Levels();
    for (int i = 0; i < ordered.Count; i++)
     {
      var q = ordered[i];
      Console.WriteLine();
      Console.WriteLine($"Spørgsmål {i + 1}/{ordered.Count}: {q.Text}");
      for (int j = 0; j < q.Answers.Length; j++)
      {
        Console.WriteLine($" {j + 1}. {q.Answers[j]}");
      }

      int choice = ReadChoice(1, q.Answers.Length);
      bool correct = q.CheckAnswers(choice - 1);
      if (correct)
      {
        Console.WriteLine("Korrekt svar!");
        Levels.DecreaseHunger(1);
        Levels.DecreasePoverty(1);
      }
      else
      {
        Console.WriteLine($"Forkert svar!. Det korrekte svar var {q.CorrectAnswerIndex + 1}");
        Levels.IncreaseHunger(1);
        Levels.IncreasePoverty(1);
      }
      Console.WriteLine("Sulten er nu: " + Levels.hunger + "% og fattigdommen er nu på: " + Levels.poverty +"%");

    }
  }
  
  private int ReadChoice (int min, int max)
    {
        while (true)
        {
      Console.Write($"Vælg {min}--{max}:");
      var input = Console.ReadLine();
      if (int.TryParse(input, out int n) &&  n >= min && n <= max) return n;
      Console.WriteLine("Ugyldigt valg, prøv igen.");
        }
    }
  
}
