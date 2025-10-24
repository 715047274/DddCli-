using System.Diagnostics;
using Spectre.Console;

namespace DddCli.Core
{
    public static class CommandRunner
    {
        public static void Run(string file, string args, string workingDir)
        {
            var psi = new ProcessStartInfo
            {
                FileName = file,
                Arguments = args,
                WorkingDirectory = workingDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            using var proc = Process.Start(psi)!;
            proc.WaitForExit();

            if (proc.ExitCode != 0)
                AnsiConsole.MarkupLine($"[red]❌ Command failed:[/] {file} {args}\n{proc.StandardError.ReadToEnd()}");
        }
    }
}