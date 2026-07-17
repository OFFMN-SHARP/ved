using Flurl.Http;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ved
{
    public static class Commnder
    {
        public static List<string> Args = new List<string>();
        public static Dictionary<string, Action<string[]>> Commanders = new Dictionary<string, Action<string[]>>();
        public static void AddCmds(string name, Action<string[]> cmd)
        {
            Commanders[name] = cmd;
        }
        public static void Execute(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return;

            var parts = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var cmdName = parts[0].ToLower();
            var args = parts.Length > 1 ? parts[1..] : Array.Empty<string>();
            if (Commanders.TryGetValue(cmdName, out var cmd))
            {
                cmd(args);
            }
            else
            {
                Console.WriteLine($"未知命令: {cmdName}");
            }
        }
        public static void Builtin()
        {
            Commnder.AddCmds("goto", EditorCommands.GoToLine);
            Commnder.AddCmds("w", EditorCommands.WriteLine);
            Commnder.AddCmds("i", EditorCommands.InsertLine);
            Commnder.AddCmds("d", EditorCommands.DeleteLine);
            Commnder.AddCmds("name", EditorCommands.SetFileName);
            Commnder.AddCmds("save", EditorCommands.Save);
            Commnder.AddCmds("sa", EditorCommands.SaveAs);
            Commnder.AddCmds("echo", EditorCommands.Echo);

            // 📁 文件命令
            Commnder.AddCmds("ls", FileCommands.List);
            Commnder.AddCmds("rm", FileCommands.Remove);
            Commnder.AddCmds("touch", FileCommands.Touch);
            Commnder.AddCmds("cp", FileCommands.Copy);
            Commnder.AddCmds("mv", FileCommands.Move);

            // 🌐 网络命令
            Commnder.AddCmds("ping", NetCommands.Ping);
            Commnder.AddCmds("curl", NetCommands.Download);
            Commnder.AddCmds("clone", NetCommands.Clone);

            // 🖥️ 服务器命令
            Commnder.AddCmds("server", ServerCommands.Server);
            Commnder.AddCmds("hfs", ServerCommands.HFS);
            Commnder.AddCmds("page", ServerCommands.Page);

            // ⚡ 系统命令
            Commnder.AddCmds("run", SystemCommands.Run);

            // 📧 邮件命令
            Commnder.AddCmds("mail", MailCommands.Mail);

            //其它命令
            Commnder.AddCmds("lua", LuaREPL.REPL);
        }
    }

    public static class EditorCommands
    {
        public static Action<string[]> GoToLine = new Action<string[]>(_GoToLine);
        static void _GoToLine(string[] args) { }

        public static Action<string[]> WriteLine = new Action<string[]>(_WriteLine);
        static void _WriteLine(string[] args) { }

        public static Action<string[]> InsertLine = new Action<string[]>(_InsertLine);
        static void _InsertLine(string[] args) { }

        public static Action<string[]> DeleteLine = new Action<string[]>(_DeleteLine);
        static void _DeleteLine(string[] args) { }

        public static Action<string[]> SetFileName = new Action<string[]>(_SetFileName);
        static void _SetFileName(string[] args) { }

        public static Action<string[]> Save = new Action<string[]>(_Save);
        static void _Save(string[] args) { }

        public static Action<string[]> SaveAs = new Action<string[]>(_SaveAs);
        static void _SaveAs(string[] args) { }

        public static Action<string[]> Echo = new Action<string[]>(_Echo);
        static void _Echo(string[] args) { }
    }

    public static class FileCommands
    {
        public static Action<string[]> List = new Action<string[]>(_List);
        static void _List(string[] args)
        {
            string path = args.Length > 0 ? args[0] : ".";
            try
            {
                if (!Directory.Exists(path)) { Console.WriteLine($"目录不存在: {path}"); return; }

                var dirs = Directory.GetDirectories(path);
                var files = Directory.GetFiles(path);

                foreach (var d in dirs)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"  📁 {Path.GetFileName(d)}");
                }
                foreach (var f in files)
                {
                    var info = new FileInfo(f);
                    Console.ResetColor();
                    Console.Write($"  📄 {Path.GetFileName(f)}");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"  ({info.Length} bytes)");
                }
                Console.ResetColor();
                Console.WriteLine($"\n{dirs.Length} 个目录, {files.Length} 个文件");
            }
            catch (Exception ex) { Console.WriteLine($"ls 失败: {ex.Message}"); }
        }



        public static Action<string[]> Remove = new Action<string[]>(_Remove);
        static void _Remove(string[] args)
        {
            if (args.Length == 0) { Console.WriteLine("用法: rm <path>"); return; }
            string path = args[0];

            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, recursive: true);
                    Console.WriteLine($"已删除目录: {path}");
                }
                else if (File.Exists(path))
                {
                    File.Delete(path);
                    Console.WriteLine($"已删除: {path}");
                }
                else { Console.WriteLine($"路径不存在: {path}"); }
            }
            catch (Exception ex) { Console.WriteLine($"rm 失败: {ex.Message}"); }
        }


        public static Action<string[]> Touch = new Action<string[]>(_Touch);
        static void _Touch(string[] args)
        {
            if (args.Length == 0) { Console.WriteLine("用法: touch <filename>"); return; }
            string path = args[0];

            try
            {
                if (!File.Exists(path))
                {
                    // 确保目录存在
                    var dir = Path.GetDirectoryName(Path.GetFullPath(path));
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    File.Create(path).Dispose();
                    Console.WriteLine($"已创建: {path}");
                }
                else
                {
                    File.SetLastWriteTime(path, DateTime.Now);
                    Console.WriteLine($"已更新时间戳: {path}");
                }
            }
            catch (Exception ex) { Console.WriteLine($"touch 失败: {ex.Message}"); }
        }


        public static Action<string[]> Copy = new Action<string[]>(_Copy);
        static void _Copy(string[] args)
        {
            if (args.Length < 2) { Console.WriteLine("用法: cp <源> <目标>"); return; }

            try
            {
                if (Directory.Exists(args[0]))
                {
                    // 递归复制目录
                    CopyDirectory(args[0], args[1]);
                    Console.WriteLine($"已复制目录: {args[0]} -> {args[1]}");
                }
                else if (File.Exists(args[0]))
                {
                    var destDir = Path.GetDirectoryName(Path.GetFullPath(args[1]));
                    if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
                        Directory.CreateDirectory(destDir);

                    File.Copy(args[0], args[1], overwrite: true);
                    Console.WriteLine($"已复制: {args[0]} -> {args[1]}");
                }
                else { Console.WriteLine($"源路径不存在: {args[0]}"); }
            }
            catch (Exception ex) { Console.WriteLine($"cp 失败: {ex.Message}"); }
        }

        // 辅助方法：递归复制目录
        private static void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (var file in Directory.GetFiles(sourceDir))
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), overwrite: true);
            foreach (var dir in Directory.GetDirectories(sourceDir))
                CopyDirectory(dir, Path.Combine(destDir, Path.GetFileName(dir)));
        }


        public static Action<string[]> Move = new Action<string[]>(_Move);
        static void _Move(string[] args)
        {
            if (args.Length < 2) { Console.WriteLine("用法: mv <源> <目标>"); return; }

            try
            {
                if (!File.Exists(args[0]) && !Directory.Exists(args[0]))
                { Console.WriteLine($"源路径不存在: {args[0]}"); return; }

                if (Directory.Exists(args[0]))
                    Directory.Move(args[0], args[1]);
                else
                {
                    // 如果目标是目录，文件移动进去
                    string dest = Directory.Exists(args[1])
                        ? Path.Combine(args[1], Path.GetFileName(args[0]))
                        : args[1];
                    File.Move(args[0], dest, overwrite: true);
                }
                Console.WriteLine($"已移动: {args[0]} -> {args[1]}");
            }
            catch (Exception ex) { Console.WriteLine($"mv 失败: {ex.Message}"); }
        }

    }

    public static class NetCommands
    {
        public static Action<string[]> Ping = new Action<string[]>(_Ping);
        static void _Ping(string[] args)
        {
            Console.SetCursorPosition(0, 0);
            if (args.Length == 0) { Console.WriteLine("用法: ping <host>"); return; }
            using var p = new System.Net.NetworkInformation.Ping();
            var reply = p.Send(args[0]);
            Console.WriteLine(reply.Status == IPStatus.Success
                ? $"来自 {reply.Address} 的回复: 时间={reply.RoundtripTime}ms"
                : $"ping 失败: {reply.Status}");
        }

        public static Action<string[]> Download = new Action<string[]>(_Download);
        static async void _Download(string[] args)
        {
            if (args.Length == 0) { Console.WriteLine("用法: curl <url>"); return; }

            var url = args[0];
            var method = "GET";
            var headers = new Dictionary<string, string>();
            string? outputFile = null;
            string? data = null;

            // 解析 curl 风格参数
            for (int i = 1; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "-X": method = args[++i].ToUpper(); break;
                    case "-H": var h = args[++i].Split(':', 2); if (h.Length == 2) headers[h[0].Trim()] = h[1].Trim(); break;
                    case "-d": data = args[++i]; method = "POST"; break;
                    case "-o": outputFile = args[++i]; break;
                }
            }

            try
            {
                var request = url.WithHeaders(headers);

                string result = method switch
                {
                    "GET" => await request.GetStringAsync(),
                    "POST" => await request.PostStringAsync(data ?? "").ReceiveString(),
                    "PUT" => await request.PutStringAsync(data ?? "").ReceiveString(),
                    "DELETE" => await request.DeleteAsync().ReceiveString(),
                    _ => await request.GetStringAsync()
                };

                if (outputFile != null)
                {
                    await File.WriteAllTextAsync(outputFile, result);
                    Console.WriteLine($"已保存到 {outputFile} ({result.Length} 字节)");
                }
                else
                {
                    Console.WriteLine(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"curl 失败: {ex.Message}");
            }
        }


        public static Action<string[]> Clone = new Action<string[]>(_Clone);
        static void _Clone(string[] args)
        {
            if (args.Length == 0) { Console.WriteLine("用法: clone <url> [目录]"); return; }

            var url = args[0];
            var path = args.Length > 1 ? args[1] : Path.GetFileNameWithoutExtension(url);

            try
            {
                Console.WriteLine($"克隆 {url} 到 {path}...");
                LibGit2Sharp.Repository.Clone(url, path);
                Console.WriteLine("完成");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"克隆失败: {ex.Message}");
            }
        }

    }

    public static class ServerCommands
    {
        public static Action<string[]> Server = new Action<string[]>(_Server);
        static void _Server(string[] args)
        {
            int port = 8080;
            string root = ".";

            if (args.Length > 0) int.TryParse(args[0], out port);
            if (args.Length > 1) root = args[1];

            root = Path.GetFullPath(root);
            if (!Directory.Exists(root)) { Console.WriteLine($"目录不存在: {root}"); return; }

            Console.WriteLine($"HTTP 文件服务器");
            Console.WriteLine($"地址: http://localhost:{port}/");
            Console.WriteLine($"根目录: {root}");
            Console.WriteLine("按 Ctrl+C 或输入任意键停止...");

            var listener = new System.Net.HttpListener();
            try
            {
                listener.Prefixes.Add($"http://+:{port}/");
                listener.Start();

                var cts = new CancellationTokenSource();
                _ = Task.Run(async () =>
                {
                    while (!cts.Token.IsCancellationRequested)
                    {
                        var ctx = await listener.GetContextAsync();
                        _ = Task.Run(() => HandleRequest(ctx, root));
                    }
                });

                Console.ReadKey();
                cts.Cancel();
                listener.Stop();
                Console.WriteLine("\n服务器已停止");
            }
            catch (System.Net.HttpListenerException)
            {
                Console.WriteLine($"端口 {port} 需要管理员权限。试试: server {port + 8000}");
            }
            catch (Exception ex) { Console.WriteLine($"server 失败: {ex.Message}"); }
        }

        private static void HandleRequest(System.Net.HttpListenerContext ctx, string root)
        {
            try
            {
                var path = ctx.Request.Url!.AbsolutePath.TrimStart('/');
                if (string.IsNullOrEmpty(path)) path = ".";
                var fullPath = Path.GetFullPath(Path.Combine(root, path));

                // 安全检查：不能越出根目录
                if (!fullPath.StartsWith(root))
                { ctx.Response.StatusCode = 403; ctx.Response.Close(); return; }

                if (Directory.Exists(fullPath))
                {
                    // 找 index.html
                    var indexFile = Path.Combine(fullPath, "index.html");
                    if (File.Exists(indexFile))
                    {
                        ServeFile(ctx, indexFile);
                    }
                    else
                    {
                        // 简单目录列表
                        var html = "<html><body><h2>Directory Listing</h2><ul>";
                        foreach (var entry in Directory.GetFileSystemEntries(fullPath))
                        {
                            var name = Path.GetFileName(entry);
                            var relPath = Path.GetRelativePath(root, entry).Replace('\\', '/');
                            var icon = Directory.Exists(entry) ? "📁" : "📄";
                            html += $"<li>{icon} <a href='/{relPath}'>{name}</a></li>";
                        }
                        html += "</ul></body></html>";
                        var data = Encoding.UTF8.GetBytes(html);
                        ctx.Response.ContentType = "text/html; charset=utf-8";
                        ctx.Response.OutputStream.Write(data, 0, data.Length);
                    }
                }
                else if (File.Exists(fullPath))
                {
                    ServeFile(ctx, fullPath);
                }
                else
                {
                    ctx.Response.StatusCode = 404;
                    var msg = Encoding.UTF8.GetBytes("<h1>404 Not Found</h1>");
                    ctx.Response.OutputStream.Write(msg, 0, msg.Length);
                }
                ctx.Response.Close();
            }
            catch { ctx.Response.StatusCode = 500; ctx.Response.Close(); }
        }

        private static void ServeFile(System.Net.HttpListenerContext ctx, string filePath)
        {
            string contentType = Path.GetExtension(filePath).ToLower() switch
            {
                ".html" => "text/html; charset=utf-8",
                ".css" => "text/css",
                ".js" => "application/javascript",
                ".json" => "application/json",
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".svg" => "image/svg+xml",
                _ => "application/octet-stream"
            };
            ctx.Response.ContentType = contentType;
            var data = File.ReadAllBytes(filePath);
            ctx.Response.OutputStream.Write(data, 0, data.Length);
        }


        public static Action<string[]> HFS = new Action<string[]>(_HFS);
        static void _HFS(string[] args)
        {
            // 和 server 一样，只是不要 index.html 优先逻辑
            // 统一显示文件列表
            int port = 8080;
            string root = ".";
            if (args.Length > 0) int.TryParse(args[0], out port);
            if (args.Length > 1) root = args[1];

            root = Path.GetFullPath(root);
            if (!Directory.Exists(root)) { Console.WriteLine($"目录不存在: {root}"); return; }

            Console.WriteLine($"HFS 模式");
            Console.WriteLine($"地址: http://localhost:{port}/");
            Console.WriteLine($"根目录: {root}");
            Console.WriteLine("按任意键停止...");

            var listener = new System.Net.HttpListener();
            try
            {
                listener.Prefixes.Add($"http://+:{port}/");
                listener.Start();

                var cts = new CancellationTokenSource();
                _ = Task.Run(async () =>
                {
                    while (!cts.Token.IsCancellationRequested)
                    {
                        var ctx = await listener.GetContextAsync();
                        _ = Task.Run(() => HandleHFSRequest(ctx, root));
                    }
                });

                Console.ReadKey();
                cts.Cancel();
                listener.Stop();
                Console.WriteLine("\nHFS 已停止");
            }
            catch (System.Net.HttpListenerException)
            {
                Console.WriteLine($"端口 {port} 需要管理员权限（Windows）。试试高端口号");
            }
            catch (Exception ex) { Console.WriteLine($"hfs 失败: {ex.Message}"); }
        }

        private static void HandleHFSRequest(System.Net.HttpListenerContext ctx, string root)
        {
            try
            {
                var path = ctx.Request.Url!.AbsolutePath.TrimStart('/');
                if (string.IsNullOrEmpty(path)) path = ".";
                var fullPath = Path.GetFullPath(Path.Combine(root, path));

                if (!fullPath.StartsWith(root)) { ctx.Response.StatusCode = 403; ctx.Response.Close(); return; }

                if (Directory.Exists(fullPath))
                {
                    // 永远显示目录列表，不找 index.html
                    var html = "<html><head><meta charset='utf-8'><title>HFS</title></head>"
                             + "<body><h2>📂 文件列表</h2><ul>";
                    if (path != ".")
                        html += $"<li>📁 <a href='/{Path.GetRelativePath(root, Path.GetDirectoryName(fullPath) ?? root).Replace('\\', '/')}'>..</a></li>";

                    foreach (var entry in Directory.GetFileSystemEntries(fullPath))
                    {
                        var name = Path.GetFileName(entry);
                        var relPath = Path.GetRelativePath(root, entry).Replace('\\', '/');
                        var icon = Directory.Exists(entry) ? "📁" : "📄";
                        var size = File.Exists(entry) ? $" ({new FileInfo(entry).Length} bytes)" : "";
                        html += $"<li>{icon} <a href='/{relPath}'>{name}</a>{size}</li>";
                    }
                    html += "</ul></body></html>";
                    var data = Encoding.UTF8.GetBytes(html);
                    ctx.Response.ContentType = "text/html; charset=utf-8";
                    ctx.Response.OutputStream.Write(data, 0, data.Length);
                }
                else if (File.Exists(fullPath))
                {
                    ServeFile(ctx, fullPath);
                }
                else
                {
                    ctx.Response.StatusCode = 404;
                    var msg = Encoding.UTF8.GetBytes("<h1>404 Not Found</h1>");
                    ctx.Response.OutputStream.Write(msg, 0, msg.Length);
                }
                ctx.Response.Close();
            }
            catch { ctx.Response.StatusCode = 500; ctx.Response.Close(); }
        }


        public static Action<string[]> Page = new Action<string[]>(_Page);
        static void _Page(string[] args)
        {
            if (args.Length == 0) { Console.WriteLine("用法: page <html文件> [端口]"); return; }

            string filePath = args[0];
            int port = args.Length > 1 && int.TryParse(args[1], out var p) ? p : 8080;

            if (!File.Exists(filePath)) { Console.WriteLine($"文件不存在: {filePath}"); return; }

            var html = File.ReadAllText(filePath);
            Console.WriteLine($"服务页面: {filePath}");
            Console.WriteLine($"地址: http://localhost:{port}/");
            Console.WriteLine("按任意键停止...");

            var listener = new System.Net.HttpListener();
            try
            {
                listener.Prefixes.Add($"http://+:{port}/");
                listener.Start();

                var cts = new CancellationTokenSource();
                _ = Task.Run(async () =>
                {
                    while (!cts.Token.IsCancellationRequested)
                    {
                        var ctx = await listener.GetContextAsync();
                        var data = Encoding.UTF8.GetBytes(html);
                        ctx.Response.ContentType = "text/html; charset=utf-8";
                        ctx.Response.OutputStream.Write(data, 0, data.Length);
                        ctx.Response.Close();
                    }
                });

                Console.ReadKey();
                cts.Cancel();
                listener.Stop();
                Console.WriteLine("\n已停止");
            }
            catch (System.Net.HttpListenerException)
            {
                Console.WriteLine($"端口 {port} 需要管理员权限（Windows）");
            }
            catch (Exception ex) { Console.WriteLine($"page 失败: {ex.Message}"); }
        }

    }

    public static class SystemCommands
    {
        public static Action<string[]> Run = new Action<string[]>(_Run);
        static void _Run(string[] args)
        {
            if (args.Length == 0) { Console.WriteLine("用法: run <命令>"); return; }

            var proc = new Process();
            proc.StartInfo.FileName = args[0];
            proc.StartInfo.Arguments = string.Join(" ", args.Skip(1));
            proc.StartInfo.UseShellExecute = true;  // 系统自己找关联程序
            proc.Start();
        }
    }

    public static class MailCommands
    {
        public static Action<string[]> Mail = new Action<string[]>(_Mail);
        static void _Mail(string[] args)
        {
            // 解析参数: mail -to xxx@yy.com -subject "标题" -body "内容" -smtp smtp.qq.com -from xxx@qq.com -pass 授权码
            string? to = null, subject = null, body = null, smtp = null, from = null, pass = null;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "-to": to = args[++i]; break;
                    case "-subject": subject = args[++i]; break;
                    case "-body": body = args[++i]; break;
                    case "-smtp": smtp = args[++i]; break;
                    case "-from": from = args[++i]; break;
                    case "-pass": pass = args[++i]; break;
                }
            }

            if (to == null || from == null || smtp == null)
            {
                Console.WriteLine("用法: mail -to <收件人> -from <发件人> -smtp <服务器> [-subject 标题] [-body 内容] [-pass 密码]");
                return;
            }

            try
            {
                using var mail = new System.Net.Mail.MailMessage(from, to);
                mail.Subject = subject ?? "(无标题)";
                mail.Body = body ?? "";

                using var client = new System.Net.Mail.SmtpClient(smtp, 587);
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                if (pass != null)
                    client.Credentials = new System.Net.NetworkCredential(from, pass);

                client.Send(mail);
                Console.WriteLine($"邮件已发送: {from} -> {to}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"邮件发送失败: {ex.Message}");
            }
        }

    }
}
