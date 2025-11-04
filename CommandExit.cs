/* Command for exiting program
 */

class CommandExit : BaseCommand, ICommand {
  public void Execute(Context context, string command, string[] parameters)
  {
        Console.WriteLine("Programmet afsluttes...");
        Environment.Exit(0);
    }

  public CommandExit () {
    description = "Stop and exit the game";
  }
}
