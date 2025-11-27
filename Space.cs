/* Space class for modeling spaces (rooms, caves, ...)
 */


class Space : Path
{
           // Must be static so its the same across all obejcts
        static int anwseredquestions = 0;
        static int questionsleft = 17;
        int rumIalt = 17;
    private readonly List<Questions> _questions = new();
    private bool _asked = false;
    public Space(String name) : base(name)
    {
    }

    public void Welcome()
    {
        if (Path.invalidGo == false)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Text.CenterText(Player.playername + ", du er nu ved " + name);
            
            if (Levels.hunger <= 30)
            {
                Console.Write("\nSult: ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Levels.hunger +"%");
                Console.ForegroundColor = ConsoleColor.White;

<<<<<<< HEAD
            }
            else if (Levels.hunger >= 70)
            {
                Console.Write("\nSult: ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(Levels.hunger + "%");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.Write("\nSult: " + Levels.hunger + "%");
=======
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
>>>>>>> 615d657d8c9aa4e3593e70c392c0863fbc77dec0
            }
                

            Text.RightAlignText("Mulige veje:");

            if (Levels.poverty <= 30)
            {
                Console.Write("\nFattigdom: ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Levels.poverty + "%");
                Console.ForegroundColor = ConsoleColor.White;

            }
            else if (Levels.poverty >= 70)
            {
                Console.Write("\nFattigdom: ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(Levels.poverty + "%");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.Write("\nFattigdom: " + Levels.poverty + "%");
            }

            HashSet<string> exits = edges.Keys.ToHashSet();
            foreach (string exit in exits)
            {
                string text = " - " + exit;
                int left = Console.WindowWidth - text.Length;

                if(left < 0) left = 0;
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine(text);
            }

            //fordeler mellem status og spørgsmål
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            int width = Console.WindowWidth;
            string line = new string('-', width);
            Console.WriteLine(line);

            Console.ForegroundColor = ConsoleColor.White;
            AskQuestionsIfAny();
        }
    }    

public override Space FollowEdge(string direction)
{
    return (Space)(base.FollowEdge(direction));
}

    public void AddQuestion(Questions q) => _questions.Add(q);

private void AskQuestionsIfAny(){
if(_asked || _questions.Count == 0)
        {   
         HashSet<string> exits = edges.Keys.ToHashSet();

         if (exits.Count == 1 && exits.Contains("tilbage"))
            {
                Console.WriteLine("Her ser meget bekendt ud, måske du har være her før?");
            }
            if (exits.Contains("hjørnet"))
            {
                Console.WriteLine("Ekstrem fattigdom er faldet gennem generationer, i dag er der mere end 1,5 milliarder færre mennesker der bor under den internationale fattigdomslinje $ 3 pr. COVID-19 pandemi havde en dødelige indflydelse på verdens fattigste. \nIfølge Verdensbanken steg antallet af mennesker i ekstrem fattigdom med ca. 50 millioner mellem 2019 og 2020 og markerede den første betydelige stigning i en generation. \nSiden 2020 er fremskridt med at reducere ekstrem fattigdom genoptaget, men i et langsommere tempo end før");
            }
            if (exits.Contains("kassen"))
            {
                Console.WriteLine("Du er nu på markedspladsen. Her prøver familier at købe mad, men priserne skifter hele tiden, og mange har ikke råd til nok.");
                Console.WriteLine("");
                Console.WriteLine("Når FN måler, om folk får den energi, man har brug for at leve et normalt og aktivt liv. \nDen mængde mad man har brug for, afhænger af alder, køn, vægt og hvor meget aktiv man er. \nsNår børn ikke får nok mad, kan de have svært ved at vokse og blive stærke, og lettere blive syge.");
            }
            if (exits.Contains("tavle"))
            {
                Console.WriteLine("Du står nu ved skolen. Mange børn vil gerne lære, men fattigdommen gør, at nogle må arbejde i stedet.");
                Console.WriteLine("");
                Console.WriteLine("Verden over går 124 millioner børn og unge ikke i skole. Enten fordi de er for fattige, bor for langt fra en skole, er handicappede eller slet og ret fordi de er piger. \nMed de nye 2030-mål for verdens udvikling har verdens lande igen sat sig for at få alle børn og unge i skole. \nPersoner, som fuldfører grundskolen og tager en kompetencegivende uddannelse, har langt bedre muligheder for at få en tilværelse med et arbejde, hvor de kan forsørge sig selv og deres familie");
            }

        }
        else
        {
            RunQuestions();
            _asked = true;
        }

}

public void checkIfDone()
{
    Console.WriteLine("Du har nu været igennem " + anwseredquestions + " spørgsmål ud af " + rumIalt);

    if (anwseredquestions == 17)
    {
        Console.WriteLine("Spillet er nu færdigt, din landsby endte med en sult på " + Levels.hunger + "% og en fattig dom på " + Levels.poverty + "%");
        Environment.Exit(0);
    }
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
                Console.WriteLine("Dit land har det godt, fortsæt det gode arbejde!" + " du mangler stadig " + questionsleft + " spørgsmål");
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Forkert svar!. Det korrekte svar var {q.CorrectAnswerIndex + 1}");
            Levels.IncreaseHunger(1);
            Levels.IncreasePoverty(1);
            FejlBesked(q.QuestionNumber);


            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("fattigdom og sult er steget!!!");
            Console.ResetColor();

            if (Levels.hunger >= 80)
                Console.WriteLine("Dit folk er sultne! Find mad snart!");
            else if (Levels.hunger <= 20)
                Console.WriteLine("Dit folk er mæt og sunde!");

            if (Levels.poverty >= 80)
                Console.WriteLine("Landet er ved at kollapse af fattigdom!");
            else if (Levels.poverty <= 20)
                Console.WriteLine("Landet har det godt!");
            if (Levels.hunger > 99 && Levels.poverty > 99)
            {
                Console.WriteLine("Fattigdommen er så høj at ingen har råd til mad, alle i landsbyen sulter og ender med at dø. Du tabte!");
                Environment.Exit(0);
            }
        }
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Sulten er nu: " + Levels.hunger + "% og fattigdommen er nu på: " + Levels.poverty + "%");
        questionsleft--;
        anwseredquestions++;
        checkIfDone();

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

private void FejlBesked(int questionNumber)
{

    if (questionNumber == 1)
    {
        Console.WriteLine("Den internationale fattigdomsgrænse er 2.15 dollars om dagen, hvilket er 15 kroner om dagen");
    }
    else if (questionNumber == 2)
    {
        Console.WriteLine("Hvis man giver bedre adgang til uddanelse giver de bedre jobmuligheder som fører til højere lønninger");
    }
    else if (questionNumber == 3)
    {
        Console.WriteLine("Der er nok mad i verden, hvis man fordeler det rigtigt. F.eks smider vi ofte god mad ud i Danmark mens andre slet ikke har mad");
    }
    else if (questionNumber == 4)
    {
        Console.WriteLine("Hvis madpriserne stiger, har fattig familier endnu sværre ved at få råd til \nnok mad. Det betyder ofte, at de må springe måltider over, undlade skolegang eller spare på sundhed.");
    }
    else if (questionNumber == 5)
    {
        Console.WriteLine("Danmark har et omfattende velfærdssystem med kontanthjælp, boligstøtte, \ngratis sundhedsvæsen og gratis uddannelse, som beskytter borgere mod ekstrem fattigdom.");
    }
    else if (questionNumber == 6)
    {
        Console.WriteLine("Børnearbejde holder børn væk fra skole, skader deres helbred og\n fastholder familier i fattigdom, fordi børnene ikke får uddannelse til bedre job som voksne.");
    }
    else if (questionNumber == 7)
    {
        Console.WriteLine("TESTER, DETTE ER FEJL BESKED TIL SPG 7");
    }
    else if (questionNumber == 8)
    {
        Console.WriteLine("TESTER, DETTE ER FEJL BESKED TIL SPG 8");
    }
    else if (questionNumber == 9)
    {
        Console.WriteLine("TESTER, DETTE ER FEJL BESKED TIL SPG 9");
    }
    else if (questionNumber == 10)
    {
        Console.WriteLine("Børnearbejde holder børn væk fra skole, skader deres helbred og fastholder familier i fattigdom, fordi børnene ikke får uddannelse til bedre job som voksne.");
    }
    else if (questionNumber == 11)
    {
        Console.WriteLine("Uden rent vand bliver folk ofte syge, kan ikke arbejde eller gå i skole, og familier bruger mange penge på behandling. Rent vand giver sundhed og tid til arbejde og uddannelse.");
    }
    else if (questionNumber == 12)
    {
        Console.WriteLine("Når kvinder ikke kan arbejde, mister familier en vigtig indkomst. Det gør samfundet fattigere, fordi halvdelen af befolkningens talent og arbejdskraft ikke bliver brugt.");
    }
    else if (questionNumber == 13)
    {
        Console.WriteLine("Mikrolån skal hjælpe fattige mennesker med at starte små virksomheder, købe dyr, frø eller værktøj, så det kan tjene penge og forbedre deres livsvilkår.");
    }
    else if (questionNumber == 14)
    {
        Console.WriteLine("Når kvinder ikke er repræsenteret i politik, bliver lovgivningen mindre retfærdig. Samfundet går glip af vigtig viden og erfaring, og beslutningerne bliver mindre effektive.");
    }
    else if (questionNumber == 15)
    {
        Console.WriteLine("Når kvinder bliver underbetalt, tjener familierne samlet mindre. Det gør det sværere at betale for mad, skolegang og sundhed, og det fastholder både kvinder og deres børn i fattigdom.");
    }else if (questionNumber == 16)
    {
        Console.WriteLine("TESTER, DETTE ER FEJL BESKED TIL SPG 16");
    }else if (questionNumber == 17)
    {
        Console.WriteLine("TESTER, DETTE ER FEJL BESKED TIL SPG 17");
    }
}
}
