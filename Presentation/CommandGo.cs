/* Command for transitioning between spaces
 */
class CommandGo : BaseCommand, ICommand
{
    public CommandGo()
    {
        description = "Følg en vej";
    }

    public void Execute(Context context, string command, string[] parameters)
    {
        if (GuardEq(parameters, 1))
        {
            Console.WriteLine("Ugyldigt input");
            return;
        }
        context.Transition(parameters[0]);
    }
}


