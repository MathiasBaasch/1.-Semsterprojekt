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

    public void Welcome() //Methods that is called everytime the player enters a room
    {
        if (Path.invalidGo == false) //Checks if the input the player has entered is valid 
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Text.CenterText(Player.playername + ", du er nu ved " + name);
//Block that printes hunger stat in color if the condition is met
            if (Levels.hunger <= 30)
            {
                Console.Write("\nSult: ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Levels.hunger + "%");
                Console.ForegroundColor = ConsoleColor.White;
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
            }

            Text.RightAlignText("Mulige veje:");
 //Block that printes poverty stat in color if the condition is met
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

                if (left < 0) left = 0;
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine(text);
            }

              //Divider between the stats and where the questions are asked 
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

    private void AskQuestionsIfAny() //Method used for checking if the is a question to be asked or infomation text to be printed
    {
        if (_asked || _questions.Count == 0)
        {
            HashSet<string> exits = edges.Keys.ToHashSet();

            if (exits.Count == 1 && exits.Contains("tilbage"))
            {
                Console.WriteLine("Her ser meget bekendt ud, måske du har være her før?");
            }
            if (exits.Contains("sidevejen"))
            {
                Console.WriteLine("Udforsk landsbyen gennem de mulige veje");
            }

            if (exits.Contains("hjørnet"))
            {
                Console.WriteLine("Ekstrem fattigdom er faldet gennem generationer, i dag er der mere end 1,5 milliarder færre mennesker der bor under den internationale fattigdomslinje $ 2 pr. dag. \nCOVID-19 pandemi havde en dødelige indflydelse på verdens fattigste. \nIfølge Verdensbanken steg antallet af mennesker i ekstrem fattigdom med ca. 50 millioner mellem 2019 og 2020 og \nmarkerede den første betydelige stigning i en generation. \nSiden 2020 er fremskridt med at reducere ekstrem fattigdom genoptaget, men i et langsommere tempo end før");
                Console.WriteLine("");
                Console.WriteLine("Udforsk Sidevejen gennem de mulige vej");
            }
            if (exits.Contains("kassen"))
            {
                Console.WriteLine("Du er nu på markedspladsen. Her prøver familier at købe mad, men priserne skifter hele tiden, \nog mange har ikke råd til nok mad til at få en sund og nærende kost.");
                Console.WriteLine("");
                Console.WriteLine("Når FN måler, om folk får den energi, man har brug for at leve et normalt og aktivt liv. \nDen mængde mad man har brug for, afhænger af alder, køn, vægt og hvor meget aktiv man er. \nNår børn ikke får nok mad, kan de have svært ved at vokse og blive stærke, og lettere blive syge.");
                Console.WriteLine("");
                Console.WriteLine("Udforsk markedspladsen gennem de mulige veje");
            }
            if (exits.Contains("tavle"))
            {
                Console.WriteLine("Du står nu ved skolen. Mange børn vil gerne lære, men fattigdommen gør, at nogle må arbejde i stedet.");
                Console.WriteLine("");
                Console.WriteLine("Verden over går 124 millioner børn og unge ikke i skole. Enten fordi de er for fattige, bor for langt fra en skole, \ner handicappede eller slet og ret fordi de er piger. Med de nye 2030-mål for verdens udvikling har verdens lande igen \nsat sig for at få alle børn og unge i skole. \nPersoner, som fuldfører grundskolen og tager en kompetencegivende uddannelse, har langt bedre muligheder for at \nfå en tilværelse med et arbejde, hvor de kan forsørge sig selv og deres familie");
                Console.WriteLine("");
                Console.WriteLine("Udforsk Skolen gennem de mulige veje");
            }
            if (exits.Contains("depot"))
            {
                Console.WriteLine("Du er nu på hospitalet. Her kæmper lægerne med sygdomme, der bliver værre, når folk ikke får nok mad eller rent vand.");
                Console.WriteLine("");
                Console.WriteLine("Målet indebærer at sikre, at alle mænd og kvinder, især fattige og sårbare, har adgang til basale tjenester, \nuniversel adgang til det basale inden for husholdninger. FN definerer basale tjenester som leveringssystemer til \noffentlig service som imødekommer menneskelige hygiejnefaciliteter, rene brændstoffer og teknologi, sundhedsvæsen, \nuddannelse og informationstjenester");
                Console.WriteLine("");
                Console.WriteLine("Udforsk Hospitalet gennem de mulige veje");
            }
            if (exits.Contains("mødelokale"))
            {
                Console.WriteLine("Du er nu i landsbyens bank. Her forsøger folk at låne penge til at starte små butikker eller købe mad, men renterne kan være høje, og mange bliver afvist. ");
                Console.WriteLine("");
                Console.WriteLine("Mikrolån er en type af forbrugslån, som ofte har en mindre størrelse. Mikrokredit blev sat på dagsordenen i \nMexico af Ela Bhatt fra SEWA i Indien, og andre fremtrædende kvinder rundt omkring i verden. \nI dag har de fleste ikke-statslige organisationer mikrokredit på deres program med støtte fra bilaterale og \nmultilaterale donorer fra den vestlige verden. ");
                Console.WriteLine("Udforsk Banken gennem de mulige veje");
            }
            if (exits.Contains("kontor"))
            {
                Console.WriteLine("Du er nu på rådhuset. Her træffer de beslutninger, der påvirker hele landsbyen.");
                Console.WriteLine("");
                Console.WriteLine("Kønsdiskrimination har store konsekvenser for et lands sociale og økonomiske udvikling. Når kvinder bliver diskrimineret\npå arbejdsmarkedet, mister samfundet en del ting, såsom, innovation, arbejdskraft, indkomst og vigtige kvindelige \nrollemodeller. I et samfund hvor kvinder bliver diskrimineret bliver der lyttet mindre til kvinders perspektiver \nnår det kommer til at træffe politiske beslutninger. ");
                Console.WriteLine("");
                Console.WriteLine("Udforsk Rådhuset gennem de mulige veje");
            }
            if (exits.Contains("cellen"))
            {
                Console.WriteLine("Du er nu på politistationen. Politiet prøver at skabe sikkerhed, men manglende ressourcer og uretfærdighed kan gøre det svært. ");
                Console.WriteLine("");
                Console.WriteLine("Befolkning dækket af sociale beskyttelsessystemer. SDG indikatoren er en indikator hvor stor del af befolkning der er \ndækket af sociale beskyttelsessystemer, herunder efter køn, kendetegn børn, arbejdsløse, ældre, personer med handicap, \ngravide kvinder, nyfødte, osv. Indikatoren måler andelen af befolkningen, der effektivt er omfattet af et \nsocialt beskyttelsessystem. Delmål inden under verdens målet:SDG-målet er at implementere nationalt passende \nsociale beskyttelsessystemer og foranstaltninger for alle, og i 2030 opnå en betydelig dækning af de fattige og \nde sårbare. ");
                Console.WriteLine("");
                Console.WriteLine("Udforsk Politistation gennem de mulige veje");
            }
        }
        else
        {
            RunQuestions(); //Calls the method that asks the questions 
            _asked = true;
        }
    }

    public void checkIfDone()
    {
        Console.WriteLine("\nDu har nu været igennem " + anwseredquestions + " spørgsmål ud af " + rumIalt);

        if (anwseredquestions == 17)
        {
            Console.WriteLine("Spillet er nu færdigt, din landsby endte med en sult på " + Levels.hunger + "% og en fattigdom på " + Levels.poverty + "%");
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
                Console.WriteLine("\nfattigdom og sult er faldet!!!");

                if (Levels.hunger <= 20)
                    Console.WriteLine("Dit folk er mætte og fulde af energi. Du kan høre latter mellem hytterne, og du ser børn løbe rundt og lege.\nLandsbyen begynder endelig at føle en form for tryghed igen.\n");
                if (Levels.poverty <= 20)
                    Console.WriteLine("Velstanden spirer i landet igen. Folk har råd til mad, enkle fornødenheder og et trygt sted at sove. \nDer begynder at komme liv og glæde tilbage i gaderne, og landsbyen blomstrer stille og roligt.");

                if (Levels.hunger < 10 && Levels.poverty < 10)
                {
                    Console.WriteLine("Dit land har det godt, fortsæt det gode arbejde!" + " du mangler stadig " + questionsleft + " spørgsmål");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\nForkert svar!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($" Det korrekte svar var {q.CorrectAnswerIndex + 1}. ");
                Levels.IncreaseHunger(1);
                Levels.IncreasePoverty(1);
                FejlBesked(q.QuestionNumber);


                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nfattigdom og sult er steget!!!");

                if (Levels.hunger >= 80)
                    Console.WriteLine("Dit folk er ramt af alvorlig sult. Øjnene er matte, kræfterne svinder, og du kan mærke panikken brede sig i landsbyen.\nHvis du ikke handler snart, vil flere begynde at falde om. Find mad, før det er for sent!");

                if (Levels.poverty >= 80)
                    Console.WriteLine("Fattigdommen er ved at rive landet fra hinanden. Husene forfalder, markerne ligger øde, og folk begynder at miste håbet.\nNød og desperation ses i alles øjne. Hvis du ikke ændrer kurs hurtigt, vil samfundet styrte helt sammen.");

                if (Levels.hunger > 99 && Levels.poverty > 99)
                {
                    Console.WriteLine("\nFattigdommen er så høj at ingen har råd til mad, alle i landsbyen sulter og er meget tæt på at dø! \nMen du er ikke færdig med spørgsmålene!" + " du mangler stadig " + questionsleft + " spørgsmål, du bliver nød til at svar rigtig på de sidste spørgsmål, \nhvis befolkning ikke skal dør."  );
                    
                }
                if (Levels.hunger > 110 && Levels.poverty > 110)
                {
                    Console.WriteLine("\nBREAKING Hungersnød rammer landsbyen hårdt, 3 mio. sultne børn dør. Nødshjælpskonvojer på vej med aid og fødevare");
                }
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nSulten er nu: " + Levels.hunger + "% og fattigdommen er nu på: " + Levels.poverty + "%");
            questionsleft--;
            anwseredquestions++;
            checkIfDone();
        }
    }

/// <summary>
/// Reads a suer input from the console and validates that it is an integer
/// whitin the specified range. 
/// </summary>
/// <param name="min"></param>
/// The minimum allowed value ofr the choice
/// <param name="max"></param>
/// The maximum allowed value for the choice.
/// <returns></returns>
/// The validated integer entered by the user within the given range.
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


/// <summary>
/// Displays an explanatory message based on the given questions number. 
/// The method writes a text to the console that provides additional information. 
/// </summary>
/// <param name="questionNumber"></param>
/// The number of the question (1 - 17) that determines which message is displayed.
    private void FejlBesked(int questionNumber) 
    {

        if (questionNumber == 1)
        {
            Console.WriteLine("\nDen internationale fattigdomsgrænse er 2 dollars om dagen \nhvilket er 15 kroner om dagen");
        }
        else if (questionNumber == 2)
        {
            Console.WriteLine("\nHvis man giver bedre adgang til uddanelse giver de bedre jobmuligheder som fører til højere lønninger");
        }
        else if (questionNumber == 3)
        {
            Console.WriteLine("\nDer er nok mad i verden, hvis man fordeler det rigtigt. F.eks smider vi ofte god mad ud i Danmark, \nmens andre slet ikke har mad");
        }
        else if (questionNumber == 4)
        {
            Console.WriteLine("\nHvis madpriserne stiger, har fattig familier endnu sværre ved at få råd til \nnok mad. Det betyder ofte, at de må springe måltider over, undlade skolegang eller spare på sundhed.");
        }
        else if (questionNumber == 5)
        {
            Console.WriteLine("\nDanmark har et omfattende velfærdssystem med kontanthjælp, boligstøtte, \ngratis sundhedsvæsen og gratis uddannelse, som beskytter borgere mod ekstrem fattigdom.");
        }
        else if (questionNumber == 6)
        {
            Console.WriteLine("\nPiger må ofte blive hjemme fra skole under menstruation, da de ikke har råd til hygiejneprodukter. Det giver dårligere uddannelse og fastholder dem i fattigdom.");
        }
        else if (questionNumber == 7)
        {
            Console.WriteLine("\nBedre opbevaring, transport og planlægning i hele fødevarekæden, især i fattige lande, hvor maden tit går til spilde \nfør den når frem til forbrugerne.");
        }
        else if (questionNumber == 8)
        {
            Console.WriteLine("\nForældre får ofte flere børn som en “sikkerhed”, fordi nogle risikerer at dø. \nDet gør familierne endnu fattigere, da ressourcerne skal deles mellem flere.");
        }
        else if (questionNumber == 9)
        {
            Console.WriteLine("\nDanmark har et omfattende velfærdssystem med kontanthjælp, boligstøtte, gratis sundhedsvæsen og gratis uddannelse, \nsom beskytter borgere mod ekstrem fattigdom.");
        }
        else if (questionNumber == 10)
        {
            Console.WriteLine("\nBørnearbejde holder børn væk fra skole, skader deres helbred og fastholder familier i fattigdom, \nfordi børnene ikke får uddannelse til bedre job som voksne.");
        }
        else if (questionNumber == 11)
        {
            Console.WriteLine("\nUden rent vand bliver folk ofte syge, kan ikke arbejde eller gå i skole, og familier bruger mange penge på behandling. \nRent vand giver sundhed og tid til arbejde og uddannelse.");
        }
        else if (questionNumber == 12)
        {
            Console.WriteLine("\nNår kvinder ikke kan arbejde, mister familier en vigtig indkomst. Det gør samfundet fattigere, \nfordi halvdelen af befolkningens talent og arbejdskraft ikke bliver brugt.");
        }
        else if (questionNumber == 13)
        {
            Console.WriteLine("\nMikrolån skal hjælpe fattige mennesker med at starte små virksomheder, købe dyr, frø eller værktøj, \nså det kan tjene penge og forbedre deres livsvilkår.");
        }
        else if (questionNumber == 14)
        {
            Console.WriteLine("\nNår kvinder ikke er repræsenteret i politik, bliver lovgivningen mindre retfærdig. \nSamfundet går glip af vigtig viden og erfaring, og beslutningerne bliver mindre effektive.");
        }
        else if (questionNumber == 15)
        {
            Console.WriteLine("\nNår kvinder bliver underbetalt, tjener familierne samlet mindre. Det gør det sværere at betale for mad, skolegang og \nsundhed, og det fastholder både kvinder og deres børn i fattigdom.");
        }
        else if (questionNumber == 16)
        {
            Console.WriteLine("\nNår folk er pressede økonomisk, kan det begå småtyverier af nødvendige varer som mad, medicin eller hygiejneprodukter.");
        }
        else if (questionNumber == 17)
        {
            Console.WriteLine("\nUnge i fattige områder kan mangle fritidsaktiviteter, støtte og muligheder. \nDerfor kan kriminalitet virke som en vej til fællesskab, spænding eller penge.");
        }
    }
}
