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
    ╔══════════════════════════════════════════════════════════╗
    ║                                                          ║
    ║              🏰 WORLD OF ZUUL 🏰                        ║
    ║                                                          ║
    ║              A Text-Based learing game                   ║
    ║                                                          ║
    ╚══════════════════════════════════════════════════════════╝
    ");

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(@" icons   ");

    /// Welcome introduction to player 
    Console.ForegroundColor = ConsoleColor.Blue;
    /// Here we can implementation of sturcture of learing game.
    Console.WriteLine(@"Welcome brave adventure!");
    Console.WriteLine(@"Commands information");

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Please enter your name");
    Player.playername = Console.ReadLine();
    Console.WriteLine("Hello " + Player.playername + ", Press Enter to start the game");
    Console.ReadLine();
    Console.Clear();
    
  }

  
  static void Main (string[] args) {
    /// Linked to Showtitelscreen.
    Showtitelscreen();
    Console.WriteLine("Welcome to the World of Zuul!");
    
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
