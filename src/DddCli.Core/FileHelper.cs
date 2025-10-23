using System;
using System.IO;
using Spectre.Console;

namespace DddCli.Core
{
    public static class FileHelper
    {
        public static bool EnsureDirectory(string path, OverwriteBehavior behavior)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                return true;
            }

            switch (behavior)
            {
                case OverwriteBehavior.Skip:
                    AnsiConsole.MarkupLine($"[yellow]Skipped existing folder:[/] {path}");
                    return false;

                case OverwriteBehavior.Ask:
                    if (!AnsiConsole.Confirm($"[yellow]Folder {path} already exists. Overwrite?[/]"))
                        return false;
                    Directory.Delete(path, true);
                    Directory.CreateDirectory(path);
                    return true;

                case OverwriteBehavior.Overwrite:
                    Directory.Delete(path, true);
                    Directory.CreateDirectory(path);
                    return true;
            }

            return false;
        }

        public static bool EnsureFile(string path, OverwriteBehavior behavior, Func<string>? contentGenerator = null)
        {
            if (!File.Exists(path))
            {
                if (contentGenerator != null)
                    File.WriteAllText(path, contentGenerator());
                return true;
            }

            switch (behavior)
            {
                case OverwriteBehavior.Skip:
                    AnsiConsole.MarkupLine($"[yellow]Skipped existing file:[/] {path}");
                    return false;

                case OverwriteBehavior.Ask:
                    if (!AnsiConsole.Confirm($"[yellow]File {path} already exists. Overwrite?[/]"))
                        return false;
                    break;

                case OverwriteBehavior.Overwrite:
                    break;
            }

            if (contentGenerator != null)
                File.WriteAllText(path, contentGenerator());
            return true;
        }
    }
}