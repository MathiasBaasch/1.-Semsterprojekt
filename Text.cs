public class Text
{
    public static void CenterText(string text)
    {
        int windowWidth = Console.WindowWidth;
        int leftPadding = Math.Max(0, (windowWidth - text.Length) / 2);
        Console.SetCursorPosition(leftPadding, Console.CursorTop);
        Console.Write(text);
    }
    public static void RightAlignText(string text)
    {
        int windowWidth = Console.WindowWidth;
        int leftPadding = Math.Max(0, windowWidth - text.Length);
        Console.SetCursorPosition(leftPadding, Console.CursorTop);
        Console.Write(text);
    }
}