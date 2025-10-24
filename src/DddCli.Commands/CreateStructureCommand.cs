using System;
using System.IO;
using DddCli.Core;
using Spectre.Console;

namespace DddCli.Commands
{
    public class CreateStructureCommand : ICommand
    {
        public string Name => "create-structure";
        public string Description => "Creates a clean DDD-style folder structure for a new project.";

        public void Execute(string[] args)
        {
            if (args.Length == 0)
            {
                AnsiConsole.MarkupLine("[red]❌ Missing project name.[/]");
                return;
            }

            var appName = args[0];
            var overwrite = OverwriteBehavior.Ask;

            if (args.Length > 1 && Enum.TryParse<OverwriteBehavior>(args[1], true, out var parsed))
                overwrite = parsed;

            var ctx = new ProjectContext(appName, overwrite);

            AnsiConsole.MarkupLine($"[bold aqua]🚀 Creating project structure for {ctx.AppName}...[/]");

            var steps = new (string Title, Action Action)[]
            {
                ("Create folders", () => CreateFolders(ctx)),
                ("Create solution", () => CreateSolution(ctx)),
                ("Add projects", () => CreateProjects(ctx)),
                ("Add projects to solution", () => AddToSolution(ctx)),
            };

            AnsiConsole.Progress()
                .AutoClear(true)
                .HideCompleted(false)
                .Columns(new ProgressColumn[]
                {
                    new TaskDescriptionColumn(),
                    new ProgressBarColumn(),
                    new PercentageColumn(),
                    new SpinnerColumn()
                })
                .Start(progress =>
                {
                    foreach (var (title, action) in steps)
                    {
                        var task = progress.AddTask(title);
                        try
                        {
                            action();
                            task.Value = 100;
                        }
                        catch (Exception ex)
                        {
                            AnsiConsole.MarkupLine($"[red]❌ {title} failed:[/] {ex.Message}");
                        }
                    }
                });

            AnsiConsole.MarkupLine("[green]✅ Structure created successfully![/]");
        }

        private void CreateFolders(ProjectContext ctx)
        {
            FileHelper.EnsureDirectory(ctx.RootPath, ctx.Overwrite);
            FileHelper.EnsureDirectory(ctx.SrcPath, ctx.Overwrite);
        }

        private void CreateSolution(ProjectContext ctx)
        {
            string slnPath = Path.Combine(ctx.RootPath, $"{ctx.AppName}.sln");
            if (File.Exists(slnPath))
            {
                if (!FileHelper.HandleExistingFile(slnPath, ctx.Overwrite))
                    return;
            }

            CommandRunner.Run("dotnet", $"new sln -n {ctx.AppName}", ctx.RootPath);
        }

        private void CreateProjects(ProjectContext ctx)
        {
            var projectPaths = new[]
            {
                Path.Combine(ctx.SrcPath, $"{ctx.AppName}.Core"),
                Path.Combine(ctx.SrcPath, $"{ctx.AppName}.Api")
            };

            foreach (var path in projectPaths)
            {
                FileHelper.EnsureDirectory(path, ctx.Overwrite);

                if (path.Contains(".Core"))
                    CommandRunner.Run("dotnet", "new classlib -f netstandard2.1", path);
                else
                    CommandRunner.Run("dotnet", "new webapi -f net8.0", path);
            }
        }

        private void AddToSolution(ProjectContext ctx)
        {
            string slnPath = Path.Combine(ctx.RootPath, $"{ctx.AppName}.sln");
            if (!File.Exists(slnPath))
            {
                AnsiConsole.MarkupLine("[yellow]⚠️ No solution found to add projects to.[/]");
                return;
            }

            var projects = Directory.GetFiles(ctx.SrcPath, "*.csproj", SearchOption.AllDirectories);
            foreach (var project in projects)
            {
                CommandRunner.Run("dotnet", $"sln add \"{project}\"", ctx.RootPath);
            }
        }
    }
}
