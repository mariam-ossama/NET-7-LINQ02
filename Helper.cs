using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_LINQ01
{
    internal static class Helper
    {
        public static void Separator()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            var line = string.Concat(Enumerable.Repeat("=", 60));
            Console.WriteLine(line);
            Console.ResetColor();
        }
        public static void Header(string text)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"------------- | {text} | -------------");
            Console.ResetColor();
        }
    }
}
