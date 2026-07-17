using NLua;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ved
{
    public static class LuaREPL
    {
        private static int _cursorPos = 0;
        private static Lua _lua;
        private static List<StringBuilder> EnterCmd = new();
        private static List<string> History = new();
        private static int HistoryIndex = -1;
        private static StringBuilder EnterLine = new();
        private static string Prompt = "Lua:> ";
        private static int PromptWidth = Prompt.Length;
        private static void RedrawCurrentLine()
        {
            int top = Console.CursorTop;
            Console.SetCursorPosition(0, top);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, top);
            Console.Write(Prompt);
            //Console.Write(EnterLine.ToString());
            EasyHightLight(EnterLine.ToString());
            Console.SetCursorPosition(PromptWidth + _cursorPos, top);
        }
        public static Action<string[]> REPL = new Action<string[]>(_REPL);
        public static void _REPL(string[] args)
        {
            InitLua();
            EnterLine.Clear();
            EnterCmd.Clear();
            while (true)
            {
                Console.SetCursorPosition(0, 0);
                Console.Write(new string(' ', Console.WindowWidth));
                Console.Write(Prompt);
                while (true)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    if (keyInfo.Key == ConsoleKey.Enter)
                    {
                        bool isCtrl = (keyInfo.Modifiers & ConsoleModifiers.Control) != 0;
                        bool isShift = (keyInfo.Modifiers & ConsoleModifiers.Shift) != 0;
                        if (isShift || isCtrl)
                        {
                            History.Add(EnterLine.ToString());
                            if (EnterLine.ToString().Trim() == "!e" || EnterLine.ToString().Trim() == "!exit" || EnterLine.ToString().Trim() == "!q")
                                return;
                            EnterCmd.Add(new StringBuilder(EnterLine.ToString()));
                            Console.SetCursorPosition(0, Console.CursorTop + 1);
                            Console.Write(Prompt);
                            EnterLine.Clear();
                        }
                        else
                        {
                            string trimmed = EnterLine.ToString().Trim();
                            if (trimmed == "!e" || trimmed == "!exit" || trimmed == "!q")
                                return; // 退出 REPL
                            var allLines = new List<StringBuilder>(EnterCmd);
                            allLines.Add(EnterLine);
                            ExcuteLuaCode(allLines);
                            EnterCmd.Clear();
                            EnterLine.Clear();
                            _cursorPos = 0;
                            break;
                        }
                    }
                    else
                    {
                        switch (keyInfo.Key)
                        {
                            case ConsoleKey.Backspace:
                                if (_cursorPos > 0 && EnterLine.Length > 0)
                                {
                                    EnterLine.Remove(_cursorPos - 1, 1);
                                    _cursorPos--;
                                    RedrawCurrentLine();
                                }
                                break;

                            case ConsoleKey.Escape:
                                EnterLine.Clear();
                                _cursorPos = 0;
                                RedrawCurrentLine();
                                break;

                            case ConsoleKey.Tab:
                                EnterLine.Insert(_cursorPos, "    ");
                                _cursorPos += 4;
                                RedrawCurrentLine();
                                break;

                            case ConsoleKey.LeftArrow:
                                if (_cursorPos > 0)
                                {
                                    _cursorPos--;
                                    Console.SetCursorPosition(PromptWidth + _cursorPos, Console.CursorTop);
                                }
                                break;

                            case ConsoleKey.RightArrow:
                                if (_cursorPos < EnterLine.Length)
                                {
                                    _cursorPos++;
                                    Console.SetCursorPosition(PromptWidth + _cursorPos, Console.CursorTop);
                                }
                                break;

                            case ConsoleKey.UpArrow:
                                if (History.Count > 0)
                                {
                                    if (HistoryIndex < History.Count - 1)
                                    {
                                        HistoryIndex++;
                                        EnterLine.Clear();
                                        EnterLine.Append(History[History.Count - 1 - HistoryIndex]);
                                        _cursorPos = EnterLine.Length;
                                        RedrawCurrentLine();
                                    }
                                }
                                break;
                            case ConsoleKey.DownArrow: 
                                if (HistoryIndex > 0)
                                {
                                    HistoryIndex--;
                                    EnterLine.Clear();
                                    EnterLine.Append(History[History.Count - 1 - HistoryIndex]);
                                    _cursorPos = EnterLine.Length;
                                    RedrawCurrentLine();
                                }
                                else if (HistoryIndex == 0)
                                {
                                    HistoryIndex--;
                                    EnterLine.Clear();
                                    _cursorPos = 0;
                                    RedrawCurrentLine();
                                }
                                break;

                            case ConsoleKey.Home:
                                _cursorPos = 0;
                                Console.SetCursorPosition(PromptWidth, Console.CursorTop);
                                break;

                            case ConsoleKey.End:
                                _cursorPos = EnterLine.Length;
                                Console.SetCursorPosition(PromptWidth + _cursorPos, Console.CursorTop);
                                break;

                            default:
                                char c = keyInfo.KeyChar;
                                if (!char.IsControl(c))
                                {
                                    EnterLine.Insert(_cursorPos, c);
                                    _cursorPos++;
                                    RedrawCurrentLine();
                                }
                                break;
                        }
                    }
                }
            }
        }
        public static void InitLua()
        {
            if(_lua != null)
            {
                _lua.Dispose();
            }
            _lua = new Lua();
            _lua.RegisterFunction("editor_insert", null, typeof(EditorAPI).GetMethod("Insert"));
        }
        public static void ExcuteLuaCode(List<StringBuilder> codeLines)
        {
            var fullCode = string.Join("\n", codeLines.Select(sb => sb.ToString()));
            try
            {
                var results = _lua.DoString(fullCode);
                if (results != null && results.Length > 0)
                {
                    foreach (var res in results)
                        Console.WriteLine($"=> {res}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lua 错误: {ex.Message}");
            }
        }
        private static readonly HashSet<string> LuaKeywords = new()
{
    "and", "break", "do", "else", "elseif", "end",
    "false", "for", "function", "if", "in", "local",
    "nil", "not", "or", "repeat", "return", "then",
    "true", "until", "while", "goto"
};

        public static void EasyHightLight(string code)
        {
            StringBuilder word = new();
            for (int i = 0; i < code.Length; i++)
            {
                char c = code[i];
                if (char.IsLetter(c))
                {
                    word.Append(c);
                }
                else
                {
                    if (word.Length > 0)
                    {
                        string w = word.ToString();
                        if (LuaKeywords.Contains(w))
                            Console.ForegroundColor = ConsoleColor.Blue;
                        else
                            Console.ForegroundColor = ConsoleColor.Cyan;     // 标识符青色
                        Console.Write(w);
                        Console.ResetColor();
                        word.Clear();
                    }
                    switch (c)
                    {
                        case '"':
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write(c);
                            Console.ResetColor();
                            break;
                        case '+':
                        case '-':
                        case '*':
                        case '/':
                        case '=':
                        case '<':
                        case '>':
                        case '~':
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.Write(c);
                            Console.ResetColor();
                            break;
                        case '(':
                        case ')':
                        case '{':
                        case '}':
                        case '[':
                        case ']':
                        case ';':
                        case ',':
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write(c);
                            Console.ResetColor();
                            break;
                        default:
                            Console.Write(c);
                            break;
                    }
                }
            }
            if (word.Length > 0)
            {
                string w = word.ToString();
                if (LuaKeywords.Contains(w))
                    Console.ForegroundColor = ConsoleColor.Blue;
                else
                    Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(w);
                Console.ResetColor();
            }
        }
    }
    public static class EditorAPI
    {
        // 必须是一个公共的 (public) 静态 (static) 方法
        public static void Insert(string text)
        {
            Console.WriteLine($"[编辑器] 插入了: {text}");
        }
    }
}
