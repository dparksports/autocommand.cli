using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.ServiceProcess;
using System.Threading.Tasks;
using Spectre.Console;
using AutoCommand.Helpers;
using AutoCommand.Models;
using AutoCommand.Services;

namespace AutoCommand.Cli
{
    class Program
    {
        static async Task Main(string[] args)
        {
            if (!IsRunningAsAdmin())
            {
                AnsiConsole.Write(new Panel(new Markup("[bold red]ERROR: Administrative Privileges Required[/]\nPlease relaunch this console as an Administrator to execute hardware and network changes."))
                {
                    Border = BoxBorder.Rounded,
                    BorderStyle = new Style(Color.Red)
                });
                return;
            }

            bool running = true;
            while (running)
            {
                await DrawDashboardAsync();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("\n[bold yellow]Select a security/assistant action:[/]")
                        .PageSize(10)
                        .AddChoices(new[] {
                            "Toggle SSTP VPN Service & Miniports",
                            "Toggle WiFi Direct Ghost Hotspots",
                            "Uninstall WiFi Direct Adapter",
                            "Toggle Kernel Debug Mode (KDNET)",
                            "Run Complete WAN Miniport Cleanup",
                            "Gemini AI Command Assistant",
                            "Refresh Statuses",
                            "Exit"
                        }));

                switch (choice)
                {
                    case "Toggle SSTP VPN Service & Miniports":
                        await ToggleSstpAsync();
                        break;
                    case "Toggle WiFi Direct Ghost Hotspots":
                        await ToggleWifiDirectAsync();
                        break;
                    case "Uninstall WiFi Direct Adapter":
                        await RemoveWifiDirectAdapterAsync();
                        break;
                    case "Toggle Kernel Debug Mode (KDNET)":
                        await ToggleKdnetAsync();
                        break;
                    case "Run Complete WAN Miniport Cleanup":
                        await CleanupAllMiniportsAsync();
                        break;
                    case "Gemini AI Command Assistant":
                        await RunGeminiChatAsync();
                        break;
                    case "Refresh Statuses":
                        break;
                    case "Exit":
                        running = false;
                        break;
                }
            }
        }

        private static bool IsRunningAsAdmin()
        {
            using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
            var principal = new System.Security.Principal.WindowsPrincipal(identity);
            return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
        }

        private static async Task DrawDashboardAsync()
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(
                new FigletText("AutoCommand")
                    .Color(Color.DeepSkyBlue1));

            AnsiConsole.MarkupLine("[bold grey]v3.4 CLI Security Panel[/]\n");

            string sstpStatus = GetSstpStatus();
            string wifiDirectStatus = await GetWifiDirectStatusAsync();
            string kdnetStatus = GetKdnetStatus();

            var sstpAdapters = QueryAdapters("%WAN Miniport%");
            var wifiAdapters = QueryAdapters("%Wi-Fi Direct%", "%Microsoft Wi-Fi Direct Virtual Adapter%");
            var kdnetAdapters = QueryAdapters("%Kernel Debug%", "%KDNIC%");

            var grid = new Grid().AddColumn().AddColumn();
            
            grid.AddRow(
                new Panel($"[bold cyan]SSTP VPN BACKDOORS[/]\n[grey]Service:[/] {sstpStatus}\n[grey]Adapters Count:[/] [bold]{sstpAdapters.Count}[/]") 
                { 
                    Border = BoxBorder.Rounded, 
                    BorderStyle = new Style(Color.Cyan1) 
                },
                new Panel($"[bold yellow]GHOST HOTSPOTS (WIFI DIRECT)[/]\n[grey]Hosted Net:[/] {wifiDirectStatus}\n[grey]Adapters Count:[/] [bold]{wifiAdapters.Count}[/]") 
                { 
                    Border = BoxBorder.Rounded, 
                    BorderStyle = new Style(Color.Yellow) 
                }
            );

            grid.AddRow(
                new Panel($"[bold magenta]KERNEL DEBUG (KDNET)[/]\n[grey]KDNET Status:[/] {kdnetStatus}\n[grey]Debug Adapters:[/] [bold]{kdnetAdapters.Count}[/]") 
                { 
                    Border = BoxBorder.Rounded, 
                    BorderStyle = new Style(Color.Magenta1) 
                },
                new Panel($"[bold green]SYSTEM PERIMETER SUMMARY[/]\n[grey]WAN Miniports:[/] {(sstpAdapters.Count > 0 ? "[red]VULNERABLE[/]" : "[green]SECURED[/]")}\n[grey]WiFi Hotspots:[/] {(wifiAdapters.Count > 0 ? "[red]VULNERABLE[/]" : "[green]SECURED[/]")}") 
                { 
                    Border = BoxBorder.Rounded, 
                    BorderStyle = new Style(Color.Green) 
                }
            );

            AnsiConsole.Write(grid);

            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey23);
            table.AddColumn("[bold]Adapter Name[/]");
            table.AddColumn("[bold]Type[/]");
            table.AddColumn("[bold]Status[/]");

            foreach (var item in sstpAdapters) table.AddRow(item.Name, "[cyan]WAN Miniport[/]", item.Status);
            foreach (var item in wifiAdapters) table.AddRow(item.Name, "[yellow]WiFi Direct[/]", item.Status);
            foreach (var item in kdnetAdapters) table.AddRow(item.Name, "[magenta]KDNET Adapter[/]", item.Status);

            if (table.Rows.Count > 0)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.Write(table);
            }
        }

        private static string GetSstpStatus()
        {
            try
            {
                using var sc = new ServiceController("SstpSvc");
                string startMode = ServiceHelper.GetStartMode("SstpSvc");
                return sc.Status == ServiceControllerStatus.Running
                    ? $"[red]Running | Startup: {startMode}[/]"
                    : $"[green]Stopped | Startup: {startMode}[/]";
            }
            catch { return "[grey]Not Found[/]"; }
        }

        private static async Task<string> GetWifiDirectStatusAsync()
        {
            string output = await ProcessRunner.RunAsync("netsh", "wlan show hostednetwork");
            if (output.Contains("Not available")) return "[green]Not Available[/]";
            if (output.Contains("Not started")) return "[green]Not Started[/]";
            if (output.Contains("Started")) return "[red]Started (ACTIVE!)[/]";
            return "[grey]Unknown[/]";
        }

        private static string GetKdnetStatus()
        {
            string output = ProcessRunner.Run("bcdedit", "/enum {current}");
            bool debugOn = output.Contains("debug") && output.Contains("Yes");
            return debugOn ? "[red]ENABLED (Risk)[/]" : "[green]Disabled[/]";
        }

        private static List<NetworkAdapterItem> QueryAdapters(params string[] likePatterns)
        {
            var adapters = new List<NetworkAdapterItem>();
            try
            {
                var clauses = new List<string>();
                foreach (var pattern in likePatterns)
                    clauses.Add($"Name LIKE '{pattern}'");

                string query = $"SELECT Name, NetConnectionStatus FROM Win32_NetworkAdapter WHERE {string.Join(" OR ", clauses)}";
                using var searcher = new ManagementObjectSearcher(query);
                foreach (ManagementObject obj in searcher.Get())
                {
                    adapters.Add(new NetworkAdapterItem
                    {
                        Name = obj["Name"]?.ToString() ?? "",
                        Status = DecodeNetStatus(obj["NetConnectionStatus"])
                    });
                }
            }
            catch { }
            return adapters;
        }

        private static string DecodeNetStatus(object status)
        {
            if (status == null) return "N/A";
            return ((int)(ushort)status) switch
            {
                0 => "[grey]Disconnected[/]",
                1 => "[yellow]Connecting[/]",
                2 => "[green]Connected[/]",
                3 => "[yellow]Disconnecting[/]",
                4 => "[grey]Hardware Not Present[/]",
                5 => "[red]Disabled[/]",
                6 => "[red]Hardware Malfunction[/]",
                7 => "[grey]Media Disconnected[/]",
                _ => $"[grey]{status}[/]"
            };
        }

        private static async Task ToggleSstpAsync()
        {
            bool isRunning = false;
            try
            {
                using var sc = new ServiceController("SstpSvc");
                isRunning = sc.Status == ServiceControllerStatus.Running || sc.Status == ServiceControllerStatus.StartPending;
            }
            catch { }

            if (isRunning)
            {
                if (!AnsiConsole.Confirm("[yellow]Stop SSTP service and disable all VPN miniport adapters (SSTP, IKEv2, L2TP, AgileVPN, etc.)?[/]"))
                    return;

                await AnsiConsole.Status()
                    .StartAsync("Disabling service & miniports...", async ctx =>
                    {
                        ServiceHelper.StopAndDisable("SstpSvc");
                        WanMiniportRemover.SetSstpMiniportsEnabled(false);
                    });
                AnsiConsole.MarkupLine("[green]✔ SSTP VPN Backdoor successfully stopped & neutered.[/]");
            }
            else
            {
                await AnsiConsole.Status()
                    .StartAsync("Enabling service & miniports...", async ctx =>
                    {
                        WanMiniportRemover.SetSstpMiniportsEnabled(true);
                        ServiceHelper.EnableAndStart("SstpSvc");
                    });
                AnsiConsole.MarkupLine("[green]✔ SSTP VPN Backdoor successfully re-enabled.[/]");
            }
            Console.ReadKey();
        }

        private static async Task ToggleWifiDirectAsync()
        {
            string output = await ProcessRunner.RunAsync("netsh", "wlan show hostednetwork");
            if (output.Contains("Started"))
            {
                await ProcessRunner.RunAsync("netsh", "wlan stop hostednetwork");
                await ProcessRunner.RunAsync("netsh", "wlan set hostednetwork mode=disallow");
                AnsiConsole.MarkupLine("[green]✔ WiFi Hosted Network set to disallowed (Disabled).[/]");
            }
            else
            {
                await ProcessRunner.RunAsync("netsh", "wlan set hostednetwork mode=allow");
                AnsiConsole.MarkupLine("[green]✔ WiFi Hosted Network set to allowed.[/]");
            }
            Console.ReadKey();
        }

        private static async Task RemoveWifiDirectAdapterAsync()
        {
            if (!AnsiConsole.Confirm("[red]Are you sure you want to uninstall the WiFi Direct Virtual Adapter?[/]"))
                return;

            List<string> results = null;
            await AnsiConsole.Status()
                .StartAsync("Uninstalling virtual hardware...", ctx =>
                {
                    results = WanMiniportRemover.RemoveWifiDirect();
                    return Task.CompletedTask;
                });

            foreach (var line in results) AnsiConsole.MarkupLine($"[grey]> {line}[/]");
            AnsiConsole.MarkupLine("[green]✔ Action complete.[/]");
            Console.ReadKey();
        }

        private static async Task ToggleKdnetAsync()
        {
            string output = ProcessRunner.Run("bcdedit", "/enum {current}");
            bool debugOn = output.Contains("debug") && output.Contains("Yes");

            if (debugOn)
            {
                await ProcessRunner.RunAsync("bcdedit", "/debug off");
                AnsiConsole.MarkupLine("[green]✔ Kernel debugging (KDNET) disabled.[/]");
            }
            else
            {
                if (!AnsiConsole.Confirm("[red]WARNING: Enabling kernel debugging exposes your kernel memory. Continue?[/]"))
                    return;

                await ProcessRunner.RunAsync("bcdedit", "/debug on");
                AnsiConsole.MarkupLine("[green]✔ Kernel debugging (KDNET) enabled. Reboot required.[/]");
            }
            Console.ReadKey();
        }

        private static async Task CleanupAllMiniportsAsync()
        {
            if (!AnsiConsole.Confirm("[red]DANGER: This will permanently remove all legacy and active WAN Miniports via SetupAPI. Continue?[/]"))
                return;

            List<string> results = null;
            await AnsiConsole.Status()
                .StartAsync("Removing all WAN Miniports...", ctx =>
                {
                    results = WanMiniportRemover.Execute();
                    return Task.CompletedTask;
                });

            if (results == null || results.Count == 0)
                AnsiConsole.MarkupLine("[green]✔ No WAN Miniport devices found to remove.[/]");
            else
                foreach (var line in results) AnsiConsole.MarkupLine($"[grey]> {line}[/]");

            AnsiConsole.MarkupLine("[green]✔ Clean completed.[/]");
            Console.ReadKey();
        }

        private static async Task RunGeminiChatAsync()
        {
            AnsiConsole.Clear();
            var rule = new Rule("[bold purple]✨ Gemini Command Assistant[/]");
            rule.Justification = Justify.Left;
            AnsiConsole.Write(rule);
            AnsiConsole.MarkupLine("[grey]Type 'exit' to return to Dashboard. Ask Gemini to generate system operations.[/]\n");

            bool useLocal = false;
            string targetModel = "gemini-2.5-flash";

            try
            {
                string prefsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gemini_model_prefs.txt");
                if (System.IO.File.Exists(prefsPath))
                {
                    var parts = System.IO.File.ReadAllText(prefsPath).Split('|');
                    if (parts.Length >= 2)
                    {
                        useLocal = bool.Parse(parts[0]);
                        targetModel = parts[1];
                    }
                }
            }
            catch { }

            var assistant = new GeminiAssistantService();

            while (true)
            {
                var prompt = AnsiConsole.Ask<string>("[bold cyan]Prompt>[/] ");
                if (string.IsNullOrWhiteSpace(prompt)) continue;
                if (prompt.Trim().ToLower() == "exit") break;

                string generatedCommand = null;

                try
                {
                    await AnsiConsole.Status()
                        .Spinner(Spinner.Known.Dots)
                        .SpinnerStyle(Style.Parse("purple bold"))
                        .StartAsync("Gemini is thinking...", async ctx =>
                        {
                            generatedCommand = await assistant.GenerateCommandAsync(prompt, useLocal, targetModel);
                        });
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[bold red]Error:[/] {ex.Message}");
                    continue;
                }

                AnsiConsole.WriteLine();
                AnsiConsole.Write(new Panel(new Markup($"[bold green]{Markup.Escape(generatedCommand)}[/]"))
                {
                    Header = new PanelHeader("Suggested PowerShell Command"),
                    Border = BoxBorder.Double,
                    BorderStyle = new Style(Color.Green)
                });

                var confirm = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Execute this generated script?")
                        .AddChoices(new[] { "🚀 Run Command", "❌ Cancel", "🔄 Ask Again" }));

                if (confirm == "🚀 Run Command")
                {
                    AnsiConsole.MarkupLine("[bold grey]Executing...[/]");
                    try
                    {
                        string result = await ProcessRunner.RunAsync("powershell", $"-NoProfile -Command \"{generatedCommand.Replace("\"", "\\\"")}\"");
                        
                        AnsiConsole.Write(new Panel(Markup.Escape(string.IsNullOrWhiteSpace(result) ? "Command executed successfully with no output." : result))
                        {
                            Header = new PanelHeader("PowerShell Output"),
                            Border = BoxBorder.Rounded,
                            BorderStyle = new Style(Color.White)
                        });
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine($"[bold red]Execution Error:[/] {ex.Message}");
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[bold red]Command cancelled.[/]\n");
                }
            }
        }
    }
}
