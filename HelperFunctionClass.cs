using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ved
{
    public static class HelperFunctionClass
    {
        public static void SetToMidLine()
        {
            int ConsoleH = Console.WindowHeight;
            if (ConsoleH % 2 != 0)
            {
                ConsoleH = (ConsoleH - 1) / 2 + 1;
            }
            else
            {
                ConsoleH = ConsoleH / 2;
            }
            Console.SetCursorPosition(Console.CursorLeft, ConsoleH);
        }
        public static void EventTiper(String[] TiperText,ConsoleColor Color)
        {
            Console.ForegroundColor = Color;
            Console.SetCursorPosition(0,0);
            foreach (String str in TiperText)
            {
                Console.WriteLine(str);
            }
            Console.ResetColor();
            SetToMidLine();
        }
        public static bool IfCmd=false;
        public static void Command(object? sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            Console.SetCursorPosition(0, Console.WindowHeight - 1);
            Console.Write("ved&:");
            var cmd = Console.ReadLine();
            Commnder.Execute(cmd ?? "");
            SetToMidLine();  // 执行完回到编辑器位置
        }
        public static string TabText = "    ";
        public static List<string> TabList= new List<string>();
        public static void TextComplete(string Text)
        {

        }
    }
}
