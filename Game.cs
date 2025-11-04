/* Main class for launching the game
 */

class Game {
  static World    world    = new World();
  static Context  context  = new Context(world.GetEntry());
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
  /// Separat titel screen with icons and a information. 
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

    Du er netop ankommet til en lille landsby hvor ressourcerne er få. 
    Der er ikke meget mad og mange kæmper hver dag for at overleve.
    De lokale udnævner dig som deres leder, og det er nu dit ansvar at redde landsbyen.
    Træf dine beslutninger varsomt. Når ressourcerne er få, er det alt afgørende at du træffer den rigtige beslutning. 

    Dit mål er at bekæmpe fattigdom og sult ved at træffe de rigtige beslutninger.
    ");

    Console.ForegroundColor = ConsoleColor.Green;

    /// Welcome introduction to player 
    Console.ForegroundColor = ConsoleColor.Blue;
    /// Here we can implementation of sturcture of learing game.

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Skriv dit navn:");
    Player.playername = Console.ReadLine();
    Console.WriteLine("Goddag " + Player.playername + ", Tryk [Enter] for at begynde");
    Console.ReadLine();
    Console.Clear();
    
  }

  
  static void Main (string[] args) {
    /// Linked to Showtitelscreen.
    Showtitelscreen();
    
    InitRegistry();
    context.GetCurrent().Welcome();
    
    while (context.IsDone()==false) {
      Console.Write("> ");
      string? line = Console.ReadLine();
      if (line!=null) registry.Dispatch(line);
    }
    Console.WriteLine("Game Over 😥");
    Console.WriteLine("Dit land endte med en fattigdom på " + Levels.poverty + "% og en sult på " + Levels.hunger + "%");
  }
}
