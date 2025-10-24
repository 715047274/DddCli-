using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using DddCli.Core;
using Spectre.Console;

namespace DddCli.Commands
{
    public class InstallDependenciesCommand : ICommand
    {
        public string Name => "install-deps";
        public string Description => "Installs dependencies from a recipe (e.g. web, actor, event).";

        public void Execute(string[] args)
        {
            if (args.Length < 1)
            {
                AnsiConsole.MarkupLine("[red]❌ Missing project name.[/]");
                return;
            }

            var appName = args[0];
            var recipeName = args.Length > 1 ? args[1] : "web";
            var ctx = new ProjectContext(appName, OverwriteBehavior.Skip);

            string recipePath = Path.Combine(AppContext.BaseDirectory, "Recipes", $"dependencies.{recipeName}.json");
            if (!File.Exists(recipePath))
            {
                AnsiConsole.MarkupLine($"[red]❌ Recipe file not found:[/] {recipePath}");
                return;
            }

            var json = File.ReadAllText(recipePath);
            var recipe = JsonSerializer.Deserialize<DependencyRecipe>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (recipe == null || recipe.Packages.Count == 0)
            {
                AnsiConsole.MarkupLine($"[yellow]⚠️ No packages found in recipe.[/]");
                return;
            }

            AnsiConsole.MarkupLine($"[aqua]📦 Installing dependencies for [bold]{ctx.AppName}[/] using recipe [bold]{recipe.Name}[/]...[/]");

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
                    var task = progress.AddTask("Installing NuGet packages", maxValue: recipe.Packages.Count);

                    int installed = 0;
                    foreach (var pkg in recipe.Packages)
                    {
                        string projectDir = Path.Combine(ctx.SrcPath, $"{ctx.AppName}.{pkg.Project}");
                        if (!Directory.Exists(projectDir))
                        {
                            AnsiConsole.MarkupLine($"[yellow]⚠️ Skipped missing project:[/] {pkg.Project}");
                            task.Increment(1);
                            continue;
                        }

                        string csproj = Directory.GetFiles(projectDir, "*.csproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
                        if (csproj == null)
                        {
                            AnsiConsole.MarkupLine($"[red]❌ No .csproj found in {pkg.Project}[/]");
                            task.Increment(1);
                            continue;
                        }

                        string versionArg = string.IsNullOrWhiteSpace(pkg.Version) ? "" : $"-v {pkg.Version}";
                        CommandRunner.Run("dotnet", $"add \"{csproj}\" package {pkg.Name} {versionArg}", ctx.RootPath);
                        installed++;
                        task.Increment(1);
                    }

                    task.Value = task.MaxValue;
                    AnsiConsole.MarkupLine($"[green]✅ Installed {installed} dependencies successfully![/]");
                });
        }

        private record DependencyRecipe(string Name, string Description, List<PackageRef> Packages)
        {
            public DependencyRecipe() : this("", "", new List<PackageRef>()) { }
        }

        private record PackageRef(string Project, string Name, string? Version = null);
    }
}
