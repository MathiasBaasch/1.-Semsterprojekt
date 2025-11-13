

static class ConsoleUI
{
    public static void init()
    {
        ConsoleUI.OutputEncoding = Encoding.UTF8;
    }

    private static string Center(string s, int width)
    {
        if (width <= 0) return string.Empty;
        if (s.Length > width) s = s.Substring(0, width);
        int padLeft = (width - s.Length) / 2;
        int padRight = width - s.Length - padLeft;
        return new string (' ', padLeft) + s + new string(' ', padRight);
    }

 
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="width"></param>
    /// <param name="title"></param>

    public static void DrawHeaderBox(int x, int y, int width, string title)
    {
        width = Math.Max(12, width);
        string top = "[" + new string ('-', width -2) + "┐";
        string mid = "[" + Center(title, width -2) + " | ";
        string bot = "[" + new string ('-', width -2) + "┘";

        Console.SetCursorPosition(x, y);  Console.Write(top);
        Console.SetCursorPosition(x, y, 1); Console.Write(mid);
        Console.SetCursorPosition(x, y, 2); Console.Write(bot);
    }


/// <param name="x"></param>
/// <param name="y"></param>
/// <param name="width"></param>
/// <param name="percent"></param>
/// <param name="label"></param>
/// <param name="color"></param>
    public static void DrawBar(int x, int y, int width, int percent, string label, ConsoleColor color)
    {
        percent = Math.Max(0, Math.Min(100, percent));
        width = Math.Max(20, width);

        string prefix = $"{label} {percent,3}%";
        int barWidth = Math.Max(10, width - prefix - 2); // this for the box []
        int filled = (int)Math.Round(barWidth * (percent /100.0));

        var prevFg = Console.ForegroundColor;
        Console.SetCursorPosition(x, y);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write(prefix);
        Console.Write('[');
        Console.Write(new string(' ', barWidth));
        Console.Write(']');

        Console.SetCursorPosition(x + prefix.Length + 1, y);
        Console.ForegroundColor = color;
        Console.Write(new string('█', filled));
        Console.ForegroundColor = prevFg;

    }
    
    /// <summary>
    /// The "HUD" that have the param hunger and poverty
    /// </summary>
    /// <param name="location"></param>
    /// <param name="hunger"></param>
    /// <param name="poverty"></param>
    /// <returns></returns>
    public static int DrawHud(string location, int hunger, int poverty)
    {
        int width = Console.WindowWidth;
        DrawHeaderBox(0, 0, width, location);
        DrawBar(0, 3, width, hunger,  "Sult:",      ConsoleColor.Yellow);
        DrawBar(0, 4, width, poverty, "Fattigdom:", ConsoleColor.Cyan);

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.SetCursorPosition(0, 5);
        Console.Write(new string('─', Math.Max(1, width)));
        Console.ResetColor();
        return 6;
    }
}