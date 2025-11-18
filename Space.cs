/* Space class for modeling spaces (rooms, caves, ...)
 */


class Space : Path
{

    private readonly List<Questions> _questions = new();
    private bool _asked = false;
    public Space(String name) : base(name)
    {
    }

    public void Welcome()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.White;
        Text.CenterText(Player.playername + ", du er nu ved " + name);
        Console.Write("\nSult: " + Levels.hunger + "%");
        
        Text.RightAlignText("Mulige veje:");
        Console.Write("\nfattigdom: " + Levels.poverty + "%");

        HashSet<string> exits = edges.Keys.ToHashSet();
        foreach (string exit in exits)
        {
            Text.RightAlignText(" - " + exit);
        }

        //fordeler mellem status og spørgsmål
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("------------------------------------------------------------------------------------------------------------------------");
        int width = Console.WindowWidth;
        string line = new string('-', width);
        Console.WriteLine(line);

        Console.ForegroundColor = ConsoleColor.White;
        AskQuestionsIfAny();
    }



    public void Goodbye()
    {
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
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Korrekt svar!");
                Levels.DecreaseHunger(1);
                Levels.DecreasePoverty(1);

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("fattigdom og sult er faldet!!!");
                Console.ResetColor();

                if (Levels.hunger < 10 && Levels.poverty < 10)
                {
                    Console.WriteLine("Du har reddet landet! Du vandt");
                    Environment.Exit(0);
                }


                if (Levels.hunger >= 80)
                    Console.WriteLine("Dit folk er ramt af alvorlig sult. Øjnene er matte, kræfterne svinder, og du kan mærke panikken brede sig i landsbyen. Hvis du ikke handler snart, vil flere begynde at falde om. Find mad, før det er for sent!");
                else if (Levels.hunger <= 20)
                    Console.WriteLine("Dit folk er mætte og fulde af energi. Du kan høre latter mellem hytterne, og du ser børn løbe rundt og lege. Landsbyen begynder endelig at føle en form for tryghed igen.");

                if (Levels.poverty >= 80)
                    Console.WriteLine("Fattigdommen er ved at rive landet fra hinanden. Husene forfalder, markerne ligger øde, og folk begynder at miste håbet. Nød og desperation ses i alles øjne. Hvis du ikke ændrer kurs hurtigt, vil samfundet styrte helt sammen.");
                else if (Levels.poverty <= 20)
                    Console.WriteLine("Velstanden spirer i landet igen. Folk har råd til mad, enkle fornødenheder og et trygt sted at sove. Der begynder at komme liv og glæde tilbage i gaderne, og landsbyen blomstrer stille og roligt.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Forkert svar!. Det korrekte svar var {q.CorrectAnswerIndex + 1}");
                Levels.IncreaseHunger(1);
                Levels.IncreasePoverty(1);

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("fattigdom og sult er steget!!!");
                Console.ResetColor();

                if (Levels.hunger >= 80)
                    Console.WriteLine("Dit folk er ramt af alvorlig sult. Øjnene er matte, kræfterne svinder, og du kan mærke panikken brede sig i landsbyen. Hvis du ikke handler snart, vil flere begynde at falde om. Find mad, før det er for sent!");
                else if (Levels.hunger <= 20)
                    Console.WriteLine("Dit folk er mætte og fulde af energi. Du kan høre latter mellem hytterne, og du ser børn løbe rundt og lege. Landsbyen begynder endelig at føle en form for tryghed igen."");

                if (Levels.poverty >= 80)
                    Console.WriteLine("Fattigdommen er ved at rive landet fra hinanden. Husene forfalder, markerne ligger øde, og folk begynder at miste håbet. Nød og desperation ses i alles øjne. Hvis du ikke ændrer kurs hurtigt, vil samfundet styrte helt sammen.");
                else if (Levels.poverty <= 20)
                    Console.WriteLine("Velstanden spirer i landet igen. Folk har råd til mad, enkle fornødenheder og et trygt sted at sove. Der begynder at komme liv og glæde tilbage i gaderne, og landsbyen blomstrer stille og roligt.");
                if (Levels.hunger > 99 && Levels.poverty > 99)
                {
                    Console.WriteLine("Fattigdommen er så høj at ingen har råd til mad, alle i landsbyen sulter og ender med at dø. Du tabte!");
                    Environment.Exit(0);
                }
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Sulten er nu: " + Levels.hunger + "% og fattigdommen er nu på: " + Levels.poverty + "%");

        }
    }

    private int ReadChoice(int min, int max)
    {
        while (true)
        {
            Console.Write($"Vælg mellem svarmulighed {min} - {max}:");
            var input = Console.ReadLine();
            if (int.TryParse(input, out int n) && n >= min && n <= max) return n;
            Console.WriteLine("Ugyldigt valg, prøv igen.");
        }
    }
}
