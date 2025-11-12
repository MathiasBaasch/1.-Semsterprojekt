// using System.Runtime.CompilerServices;

// static class ConsoleBars
// {
//     public static void Writebar(string label, double value, int width = 30, ConsoleColor color = 4)
//     {
//         value = Math.Clamp(value, 0.0, 1.0);
//         int filled = (int)Math.Round(value * width);
//         string bar = new string('█', filled) + new string('-', width - filled);

//         var oldcolour = Console.ForegroundColor;
//         if (colour.HasValue) Console.ForegroundColor = colour.Value;

//         Console.WriteLine($"{label,-10} [{bar}] {(value * 100),5:0}%");

//         if (color.HasValue) Console.ForegroundColor = oldcolour;

//     }
// }


