/* Main class for launching the game
 */

class Game
{
    static World world = new World();
    static Context context = new Context(world.GetEntry());
    static ICommand fallback = new CommandUnknown();
    static Registry registry = new Registry(context, fallback);

    private static void InitRegistry()
    {
        ICommand cmdExit = new CommandExit();
        registry.Register("exit", cmdExit);
        registry.Register("quit", cmdExit);
        registry.Register("bye", cmdExit);
        registry.Register("go", new CommandGo());
        registry.Register("help", new CommandHelp(registry));
    }

    /// <summary>
    /// Separat titel screen til velkomst af til spilet.   
    /// </summary>
    private static void Showtitelscreen()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(@"
    ==========================================
                   VELKOMMEN TIL 
        læringsspillet om sult fattigdom
    ==========================================
    ");

        string inputKontinent;

        while (true)
        {
            Console.WriteLine("Vælg et kontinent:" + "\n" + "- Afrika" + "\n" + "- Asien");
            inputKontinent = Console.ReadLine().Trim().ToLower(); //Trim sletter mellemrum, toLower ændre alle karakterer til småt
            if (inputKontinent == "afrika" || inputKontinent == "asien")
            {
                break;
            }
            else
            {
                Console.WriteLine("Du skal Vælge mellem Afrika eller Asien");
            }

        }
        string valgtKontinent = char.ToUpper(inputKontinent[0]) + inputKontinent.Substring(1); //ændre første bogstav til stort

        Console.WriteLine("\nDu er netop ankommet til en lille landsby i " + valgtKontinent + " hvor ressourcerne er få. \r\n    Der er ikke meget mad og mange kæmper hver dag for at overleve.\r\n    De lokale udnævner dig som deres leder, og det er nu dit ansvar at redde landsbyen.\r\n    Træf dine beslutninger varsomt. Når ressourcerne er få, er det alt afgørende at du træffer den rigtige beslutning. \r\n\r\n    Dit mål er at bekæmpe fattigdom og sult ved at træffe de rigtige beslutninger.");
        /// Welcome introduction to player 
        /// Here we can implementation of sturcture of learing game.

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("\nSkriv dit navn: ");
        Player.playername = Console.ReadLine();
        Console.WriteLine("\nGoddag " + Player.playername + "\nFor at bevæge dig rundt i landsbyen skal du skrive \"go\" efterfulgt af det sted du gerne vil hen." + "\nFor eksempel: \"go door\" " + "\nFor at afslutte spillet kan du skrive \"exit\"" + "\nTryk [Enter] for at begynde");

        Console.ReadLine();
        Console.Clear();
    }




    static void Main(string[] args)
    {

        if (OperatingSystem.IsWindows())
        {
            try
            {
                Console.SetWindowSize(120, 35);
                Console.SetBufferSize(120, 35);
            }
            catch (PlatformNotSupportedException)
            {
                // Ignored: not supported on this platform/terminal
            }
            catch (IOException)
            {
                // Ignored: terminal may not allow resizing
            }
        }
        try
        {
            Console.Title = "Spil om sult";
        }
        catch
        {
            // Title may not be supported in some terminals
        }

        /// Nedenstårende kode er de tidligere kode ift terminal vinduet,
        /// interruptede med compile så har lavet en ny kode overstående, som måske er univerisel. 
        // Console.SetWindowSize(120, 35);
        // Console.SetBufferSize(120, 35);
        // Console.Title = "Spil om sult";





        /// Linked to Showtitelscreen.
        Showtitelscreen();
        InitRegistry();
        context.GetCurrent().Welcome();

        while (context.IsDone() == false)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line != null)
            {
                registry.Dispatch(line);
            }
        }
        Console.WriteLine("\nSpillet er slut...\nDit land endte med en fattigdom på " + Levels.poverty + "% og en sult på " + Levels.hunger + "%");
    }
}
