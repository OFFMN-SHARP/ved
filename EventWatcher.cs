using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ved
{
    public static class EventWatcher
    {
        public static class Editor
        {
            public static class Cursor
            {
                public static List<Action<string[]>>
                    MoveLeft = new List<Action<string[]>>(),
                    MoveRight = new List<Action<string[]>>(),
                    GoToEnd = new List<Action<string[]>>(),
                    GoToHome = new List<Action<string[]>>();
            }
            public static class Key
            {
                public static List<Action<string[]>>
                    A = new(),B = new(),D = new(),E = new(),F = new(),
                    G = new(),H = new(),I = new(),J = new(),K = new(),
                    L = new(),M = new(),N = new(),O = new(),P = new(),
                    Q = new(),R = new(),S = new(),T = new(),U = new(),
                    V = new(),W = new(),X = new(),Y = new(),Z = new();
            }
            public static class Error
            {
                public static List<Action<string[]>>
                    FilePermissions = new(),
                    FileType = new(),
                    FileBroken = new(),
                    FileNotFound = new(),
                    FileError = new(),
                    FileInUse = new(),
                    DiskProblem = new(),
                    Other = new();
            }
            public static class Check
            {
                public static List<Action<string[]>>
                    NewLine = new(),
                    EditLine = new(),
                    LineClear = new(),
                    AppendLine = new(),
                    DeleteLine = new();
            }
            public static List<Action<string[]>>
                EscClear = new(),
                BkspDelete = new(),
                BkspEol = new(),
                Undo = new(),
                Redo = new(),
                ASCIIEscape = new(),
                Tab = new(),
                CtrlSpaceComplete = new(),
                InitSyntaxHighlighting = new(),
                StartSyntaxHighlighting = new(),
                SmartSuggestionStart = new(),
                SmartSuggestionSelect = new(),
                SmartSuggestionEnter = new(),
                NewLine = new(),
                OpenFile = new(),
                SaveFileAs = new(),
                SaveFile = new(),
                NewFile = new();
        }
        public static class Commander
        {
            public static class Error
            {
                public static List<Action<string[]>>
                    REPLError = new(),
                    REPLPermissions = new(),
                    CommandPermissions = new(),
                    CommandNotFound = new(),
                    CommandExecutionFailed = new(),
                    Other = new();
            }
            public static List<Action<string[]>>
                StartReceiveCommand = new(),
                Execute = new(),
                BackToEditor = new(),
                ExecuteNotBuiltinCommand = new(),
                ExecuteBuiltinCommand = new(),
                StartREPL = new();
        }
        public class ActionsArg
        {
            public int ActionsIndex { get; set; }
            public string[] Actions { get; set; } = new string[0];
        }
        public static int NoTaskActionsCountMax = Environment.ProcessorCount * 2;
        public static async Task ExecuteActions(List<Action<string[]>> Actions, List<ActionsArg> Args)
        {
            var actionArgsMap = new Dictionary<int, string[]>();
            for (int i = 0; i < Actions.Count; i++)
            {
                var mergedArgs = Args.Where(arg => arg.ActionsIndex == i)
                                     .SelectMany(arg => arg.Actions ?? Array.Empty<string>())
                                     .ToArray();
                actionArgsMap[i] = mergedArgs; // 用索引，不用委托
            }
            if (actionArgsMap.Count> NoTaskActionsCountMax)
                await Task.Run(() =>
            {
                var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));
                List<string> ExMessage = new();
                foreach (var pair in actionArgsMap)
                {
                    try
                    {
                        if (cts.Token.IsCancellationRequested)
                        {
                            throw new TimeoutException($"[TIMEOUT]TooLargeAction.InEvent");
                        }
                        Actions[pair.Key](pair.Value);
                    }
                    catch (Exception ex)
                    {
                        ExMessage.Add(ex.Message);
                    }
                }
                int OrgConsoleLet = Console.CursorLeft;
                int OrgConsoleTop = Console.CursorTop;
                Console.SetCursorPosition(0, 0);
                for (int i = 0; i < ExMessage.Count; i++)
                {
                    Console.SetCursorPosition(0, i);
                    Console.Write(ExMessage[i]);
                }
                Console.SetCursorPosition(OrgConsoleLet, OrgConsoleTop);
            });
            else
            {
                List<string> ExMessage = new();
                foreach (var pair in actionArgsMap)
                {
                    try
                    {
                        Actions[pair.Key](pair.Value);
                    }
                    catch (Exception ex)
                    {
                        ExMessage.Add(ex.Message);
                    }
                }
                int OrgConsoleLet = Console.CursorLeft;
                int OrgConsoleTop = Console.CursorTop;
                Console.SetCursorPosition(0, 0);
                for (int i = 0; i < ExMessage.Count; i++)
                {
                    Console.SetCursorPosition(0, i);
                    Console.Write(ExMessage[i]);
                }
                Console.SetCursorPosition(OrgConsoleLet, OrgConsoleTop);
            }
        }
    }
}
