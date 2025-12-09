//text class is used to store methods used for writing to the console
public class Text
{
    public static void CenterText(string text) //CenterText is used for printing text in the middel of the screen
    {
        int windowWidth = Console.WindowWidth;
        int leftPadding = Math.Max(0, (windowWidth - text.Length) / 2);
        Console.SetCursorPosition(leftPadding, Console.CursorTop);
        Console.Write(text);
    }
    public static void RightAlignText(string text) //RightAlignText is used for printing text in the right of the screen
    {
        int windowWidth = Console.WindowWidth;
        int leftPadding = Math.Max(0, windowWidth - text.Length);
        Console.SetCursorPosition(leftPadding, Console.CursorTop);
        Console.Write(text);
    }
    public static string CenteredReadLine() //CenteredReadLine is used for printing Console.ReadLine method in the middel of the screen
    {
        int windowWidth = Console.WindowWidth;

        int inputx = windowWidth / 2;

        Console.SetCursorPosition(inputx, Console.CursorTop);

        return Console.ReadLine() ?? "";
    }

}
