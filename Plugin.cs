using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ved
{
    public static class Plugin
    {
        public static Dictionary<string ,Action> InitActions=new Dictionary<string, Action>();
        public static Dictionary<string, Action> UpdateActions = new Dictionary<string, Action>();
        public static Dictionary<string, Action<string[]>> MainActions = new Dictionary<string, Action<string[]>>();
        public static Dictionary<string, Dictionary<string, Uri>> AllDependes = new Dictionary<string, Dictionary<string, Uri>>();
        public static List<string> ArgsmentsLand= new List<string>();//Not For MAINACTIONS
        public static void MainActionDispatcher(Dictionary<string, Action<string[]>> MActions)
        {
            Dictionary<string, Action<string[]>> MainActions = new Dictionary<string, Action<string[]>>(MActions);
            foreach (var action in MainActions)
            {
                switch (action.Key)
                {
                    /*
                     分发器分发：
                        主动触发：
                            指向Commander的命令行参数
                            指向Ctrl+字母快捷键
                        被动触发：
                            
                     */
                    /*
                     分发器参数——指向Commander的命令行参数：
                    cmd/commander/command/cmdr/call/run
                     */
                    case string isKey_cmd when isKey_cmd == "ved&cmd":
                    case string isKey_commander when isKey_commander == "ved&commander":
                    case string isKey_command when isKey_command == "ved&command":
                    case string isKey_cmdr when isKey_cmdr == "ved&cmdr":
                    case string isKey_call when isKey_call == "ved&call":
                    case string isKey_run when isKey_run == "ved&run":
                        Commnder.Commanders.Add(new StringBuilder().Append(action.Key).ToString(), new Action<string[]>(action.Value));
                        break;
                }
            }
        }
    }
    public interface IPlugin
    {
        string Name { get; }
        string Description { get; }
        string Author { get; }
        double Version { get; }
        Uri Website { get; }
        Uri Repository { get; }
        Dictionary<string, Action> InitAction();
        Dictionary<string, Action> UpdateAction();
        Dictionary<string, Action<string[]>> MainActions();
        Dictionary<string, Uri> Dependes();
    }
}
