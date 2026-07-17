using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ved
{
    public static class Editor
    {
        public static StringBuilder EditorEnterText=new StringBuilder();
        public static List<StringBuilder> AllEnterText=new List<StringBuilder>();
        public static async Task EditorWhile()
        {
            while (true)
            {
                HelperFunctionClass.SetToMidLine();
                ConsoleKeyInfo KeyChar = Console.ReadKey();
                if ((KeyChar.Modifiers & ConsoleModifiers.Control) != 0)
                {
                    var GetActInfo=SpecialControlEventBuilder(KeyChar.Key);
                    await EventWatcher.ExecuteActions(GetActInfo.Item1, GetActInfo.Item2);
                }
                else
                {
                    switch (KeyChar.Key)
                    {
                        case ConsoleKey.Tab:
                            EditorEnterText.Append(HelperFunctionClass.TabText);
                            FlushLine();
                            break;
                        case ConsoleKey.Backspace:
                            if (EditorEnterText.Length > 0)
                            {
                                EditorEnterText.Length--;
                                FlushLine();
                            }
                            break;
                        default:
                            EditorEnterText.Append(KeyChar.KeyChar);
                            FlushLine();
                            break;
                    }
                }
            }
        }
        public static void FlushLine()
        {
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(EditorEnterText.ToString());
        }
        public static (List<Action<string[]>>,List<EventWatcher.ActionsArg>) SpecialControlEventBuilder(ConsoleKey KeyChar)
        {
            var BuiltAction=new List<Action<string[]>>();
            var BuiltArgs=new List<EventWatcher.ActionsArg>();
            switch (KeyChar)
            {
                case ConsoleKey.A:
                    BuiltAction=EventWatcher.Editor.Key.A;
                    break;
                case ConsoleKey.B:
                    BuiltAction = EventWatcher.Editor.Key.B;
                    break;
                case ConsoleKey.D:
                    BuiltAction = EventWatcher.Editor.Key.D;
                    break;
                case ConsoleKey.E:
                    BuiltAction = EventWatcher.Editor.Key.E;
                    break;
                case ConsoleKey.F:
                    BuiltAction = EventWatcher.Editor.Key.F;
                    break;
                case ConsoleKey.G:
                    BuiltAction = EventWatcher.Editor.Key.G;
                    break;
                case ConsoleKey.H:
                    BuiltAction = EventWatcher.Editor.Key.H;
                    break;
                case ConsoleKey.I:
                    BuiltAction = EventWatcher.Editor.Key.I;
                    break;
                case ConsoleKey.J:
                    BuiltAction = EventWatcher.Editor.Key.J;
                    break;
                case ConsoleKey.K:
                    BuiltAction = EventWatcher.Editor.Key.K;
                    break;
                case ConsoleKey.L:
                    BuiltAction = EventWatcher.Editor.Key.L;
                    break;
                case ConsoleKey.M:
                    BuiltAction = EventWatcher.Editor.Key.M;
                    break;
                case ConsoleKey.N:
                    BuiltAction = EventWatcher.Editor.Key.N;
                    break;
                case ConsoleKey.O:
                    BuiltAction = EventWatcher.Editor.Key.O;
                    break;
                case ConsoleKey.P:
                    BuiltAction = EventWatcher.Editor.Key.P;
                    break;
                case ConsoleKey.Q:
                    BuiltAction = EventWatcher.Editor.Key.Q;
                    break;
                case ConsoleKey.R:
                    BuiltAction = EventWatcher.Editor.Key.R;
                    break;
                case ConsoleKey.S:
                    BuiltAction = EventWatcher.Editor.Key.S;
                    break;
                case ConsoleKey.T:
                    BuiltAction = EventWatcher.Editor.Key.T;
                    break;
                case ConsoleKey.U:
                    BuiltAction = EventWatcher.Editor.Key.U;
                    break;
                case ConsoleKey.V:
                    BuiltAction = EventWatcher.Editor.Key.V;
                    break;
                case ConsoleKey.W:
                    BuiltAction = EventWatcher.Editor.Key.W;
                    break;
                case ConsoleKey.X:
                    BuiltAction = EventWatcher.Editor.Key.X;
                    break;
                case ConsoleKey.Y:
                    BuiltAction = EventWatcher.Editor.Key.Y;
                    break;
                case ConsoleKey.Z:
                    BuiltAction = EventWatcher.Editor.Key.Z;
                    break;
                default:
                    break;
            }
            return (BuiltAction, BuiltArgs);
        }
    }
}
