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
        registry.Register("go", new CommandGo());
        registry.Register("help", new CommandHelp(registry));
    }

    private static void Showtitelscreen() //Method used for showing the title screen where the game starts
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkCyan;

        //ascii art
        Text.CenterText("==========================================\n\n\n");
        Text.CenterText("VELKOMMEN TIL\n\n");
        Text.CenterText(@"░██                                      ░██ ░██                                                       ░██    ░██                          ░██
░██                                      ░██ ░██                                                       ░██    ░██                          ░██                           
░██          ░██████   ░████████   ░████████ ░████████  ░██    ░██  ░███████  ░████████   ░███████     ░██    ░██  ░███████   ░████████ ░████████  ░███████  ░██░████
░██               ░██  ░██    ░██ ░██    ░██ ░██    ░██ ░██    ░██ ░██    ░██ ░██    ░██ ░██           ░██    ░██ ░██    ░██ ░██    ░██    ░██    ░██    ░██ ░███
░██          ░███████  ░██    ░██ ░██    ░██ ░██    ░██ ░██    ░██ ░█████████ ░██    ░██  ░███████      ░██  ░██  ░██    ░██ ░██    ░██    ░██    ░█████████ ░██
░██         ░██   ░██  ░██    ░██ ░██   ░███ ░███   ░██ ░██   ░███ ░██        ░██    ░██        ░██      ░██░██   ░██    ░██ ░██   ░███    ░██    ░██        ░██ 
░██████████  ░█████░██ ░██    ░██  ░█████░██ ░██░█████   ░█████░██  ░███████  ░██    ░██  ░███████        ░███     ░███████   ░█████░██     ░████  ░███████  ░██
                                                               ░██                                                                  ░██                            
                                                         ░███████                                                             ░███████");
        Text.CenterText("\n\n=========================================================================================================================================================================================================\n\n\n");
        Console.ResetColor();
        Text.CenterText("   \\_/      .:'    .:'    .:'    .:'    .:'    .:'    .:'    .:'    .:'    .:'    .:'    .:'\n");
        Text.CenterText("-=(_)=-  /\\||   /\\||   /\\||   /\\||   /\\||   /\\||   /\\||   /\\||   /\\||   /\\||   /\\||   /\\||\n");
        Text.CenterText("  / \\   //\\\\|  //\\\\|  //\\\\|  //\\\\|  //\\\\|  //\\\\|  //\\\\|  //\\\\|  //\\\\|  //\\\\|  //\\\\|  //\\\\|\n");
        Text.CenterText("       //  \\\\ //  \\\\ //  \\\\ //  \\\\ //  \\\\ //  \\\\ //  \\\\ //  \\\\ //  \\\\ //  \\\\ //  \\\\ //  \\\\\n");
        Text.CenterText("      //    \\^/    \\^/    \\^/    \\^/    \\^/    \\^/    \\^/    \\^/    \\^/    \\^/    \\^/    \\\\\n");
        Text.CenterText("      |[]  []|[]  []|[]  []|[]  []|[]  []|[]  []|[]  []|[]  []|[]  []|[]  []|[]  []|[]  []|\n");
        Text.CenterText("      &|  ||  %  ||  |  ||  |  ||  %  ||  |  ||  |  ||  %  ||  |  ||  |  ||  %  ||  |  ||  |&\n");
        Text.CenterText("     &%&--==-&%-==--%&-==-%&%--==-%-==--%&-==--%&%&--==-&%-==--%&-==-%&%--==-%-==--%&-==--%&\n\n\n");

        string inputKontinent;

        Text.CenterText("Vælg et kontinent:\n");
        Text.CenterText("- Afrika\n");
        Text.CenterText("- Asien \n");

        while (true)
        {
            inputKontinent = Text.CenteredReadLine().Trim().ToLower(); //Trim deletes spaces, ToLower changes all characters to small. This is done so the input is not case sensitive 
            if (inputKontinent == "afrika" || inputKontinent == "asien") //Checks which continent the player has picked 
            {
                break;
            }
            else
            {
                Text.CenterText("Du skal Vælge mellem Afrika eller Asien\n");
            }
        }
        string valgtKontinent = char.ToUpper(inputKontinent[0]) + inputKontinent.Substring(1); //Changes the first letter to capital

        Console.Clear();

        //ascii art 
        if (inputKontinent == "afrika")
        {
            Console.WriteLine(@"
    ..::-== -.
   .=######*=:.:-:....                        
 .. =################*-                        
.-###################-.                   ,---.          _,---.               .=-.-.,--.-.,-.    ,---.         
.=###################*-.                .--.'  \      .-`.' ,  \  .-.,.---.  /==/_ /==/- |\  \ .--.'  \           
.+####################*=.               \==\-/\ \    /==/_  _.-' /==/  `   \|==|, ||==|_ `/_ / \==\-/\ \          
.:+#####################+==:.           /==/-|_\ |  /==/-  '..-.|==|-, .=., |==|  ||==| ,   /  /==/-|_\ | 
 ..-++==-= +*##############+.           \==\,   - \ |==|_ ,    /|==|   '='  /==|- ||==|-  .|   \==\,   - \ 
          .-############+:.             /==/ -   ,| |==|   .--' |==|- ,   .'|==| ,||==| _ , \  /==/ -   ,| 
          .:+#########*-.              /==/-  /\ - \|==|-  |    |==|_  . ,'.|==|- |/==/  '\  |/==/-  /\ - \
           -*########*-                \==\ _.\=\.-'/==/   \    /==/  /\ ,  )==/. /\==\ /\=\.'\==\ _.\=\.-' 
           -*#########=..-:             `--`        `--`---'    `--`-`--`--'`--`-`  `--`       `--`         
          .-########*-.:+*:
           .=#######-. -*-.
           .-######=.  ...
            .-###*=.
             .--:.");
        }
        else if (inputKontinent == "asien")
        {
            Console.WriteLine(@"
                %%%###%                  #
           #%##%%#########  #% %%%#     ####
          %#################################%##
            #################################%   #
  %#%###%#%# ################################   #%
  %#%######% %###########################%##%  ###               __        ________  __     _______  _____  ___
     ###################################%  ##%%#%               /""""\      /""       )|"" \   /""     ""|(\""   \|""  \
     %###################################%                     /    \    (:   \___/ ||  | (: ______)|.\\   \    |
      %#####% ##########################%  %                  /' /\  \    \___  \   |:  |  \/    |  |: \.   \\  |
       ########%   ##%#####%########%#% %                    //  __'  \    __/  \\  |.  |  // ___)_ |.  \    \. |
        %#####%      ####%    ####%%%   %%                  /   /  \\  \  /"" \   :) /\  |\(:      ""||    \    \ |
         %%%         ####    # ######   %%%                (___/    \___)(_______/ (__\_|_)\_______) \___|\____\)
                      ##%      %% #    % %%%
                              ##%# # %%#
                               %### ###%#% #%###
                                 %##  # %#    ###%
                                      %%%%%");
        }

        //Text that introduces the player to the game  
        Console.WriteLine("\n\nDu er netop ankommet til en lille landsby i " + valgtKontinent + " hvor ressourcerne er få.\nDer er ikke meget mad og mange kæmper hver dag for at overleve.\nDe lokale udnævner dig som deres leder, og det er nu dit ansvar at redde landsbyen.\nTræf dine beslutninger varsomt. Når ressourcerne er få, er det alt afgørende at du træffer den rigtige beslutning.\nDit mål er at bekæmpe fattigdom og sult ved at træffe de rigtige beslutninger.");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write("\nSkriv dit navn: ");
        Console.ForegroundColor = ConsoleColor.White;
        Player.playername = Console.ReadLine();
        Console.WriteLine("\nGoddag " + Player.playername + "\nFor at bevæge dig rundt i landsbyen skal du skrive \"go\" efterfulgt af det sted du gerne vil hen." + "\nFor eksempel: \"go hjørnet\"" + "\nHvis du får brug for hjælp kan du skrive \"help\"" + "\nFor at afslutte spillet kan du skrive \"exit\"" + "\nTryk [Enter] for at begynde");
        Console.ReadLine();
        Console.Clear();
    }

    static void Main(string[] args)
    {

        if (OperatingSystem.IsWindows()) //Sets the window size to a fixed size
        {
            Console.SetWindowSize(120, 35);
            Console.SetBufferSize(120, 35);
        }

        Console.Title = "Landsbyens vogter";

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
    }
}
