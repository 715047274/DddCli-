using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using DddCli.Core;
using Spectre.Console;

namespace DddCli
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            AnsiConsole.MarkupLine("[bold blue]🧩 DDD CLI Tool[/]");
            AnsiConsole.WriteLine();
         /*
            if (args.Length == 0)
            {
                ShowHelp();
                return;
            }

            var commandName = args[0];
            var commandArgs = args.Skip(1).ToArray();

            // Discover all ICommand implementations dynamically
            var commands = LoadCommands();

            var command = commands.FirstOrDefault(c =>
                string.Equals(c.Name, commandName, StringComparison.OrdinalIgnoreCase));

            if (command == null)
            {
                AnsiConsole.MarkupLine($"[red]❌ Unknown command:[/] {commandName}");
                AnsiConsole.MarkupLine("\n[bold yellow]Available commands:[/]");
                foreach (var cmd in commands)
                    AnsiConsole.MarkupLine($"  [green]{cmd.Name}[/] - {cmd.Description}");
                return;
            }

            try
            {
                command.Execute(commandArgs);
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]⚠️ Command failed:[/] {ex.Message}");
            }
            */
        }

        private static void ShowHelp()
        {
            AnsiConsole.MarkupLine("[bold yellow]Usage:[/]");
            AnsiConsole.MarkupLine("  dotnet run -- <command> [arguments]");
            AnsiConsole.MarkupLine("\n[bold yellow]Examples:[/]");
            AnsiConsole.MarkupLine("  dotnet run -- create Travel");
            AnsiConsole.MarkupLine("  dotnet run -- install-deps Travel web");
            AnsiConsole.MarkupLine("  dotnet run -- add-template Travel");
            AnsiConsole.WriteLine();

            var commands = LoadCommands();
            AnsiConsole.MarkupLine("[bold yellow]Available Commands:[/]");
            foreach (var cmd in commands)
                AnsiConsole.MarkupLine($"  [green]{cmd.Name}[/] - {cmd.Description}");
        }

        private static List<ICommand> LoadCommands()
        {
            // Discover all ICommand implementations in this assembly
            var commandTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .ToList();

            var commands = new List<ICommand>();
            foreach (var type in commandTypes)
            {
                if (Activator.CreateInstance(type) is ICommand cmd)
                    commands.Add(cmd);
            }

            // Also look into DddCli.Commands assembly if separated
            var commandsAssembly = Assembly.Load("DddCli.Commands");
            if (commandsAssembly != null)
            {
                var externalCommandTypes = commandsAssembly.GetTypes()
                    .Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
                foreach (var type in externalCommandTypes)
                {
                    if (Activator.CreateInstance(type) is ICommand cmd)
                        commands.Add(cmd);
                }
            }

            return commands.OrderBy(c => c.Name).ToList();
        }
    }
}
