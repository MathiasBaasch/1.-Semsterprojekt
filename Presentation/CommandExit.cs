/* Command for exiting program
 */
class CommandExit : BaseCommand, ICommand
{
    public void Execute(Context context, string command, string[] parameters)
    {
        Console.WriteLine("Spillet afsluttes...");
        Environment.Exit(0);
    }

    public CommandExit()
    {
        description = "Stopper spillet";
    }
}


