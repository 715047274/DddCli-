using System;
using System.IO;
using Spectre.Console;

namespace DddCli.Core
{
    public static class FileHelper
    {
        public static void EnsureDirectory(string path, OverwriteBehavior overwrite)
        {
            if (Directory.Exists(path))
            {
                if (overwrite == OverwriteBehavior.Skip)
                {
                    AnsiConsole.MarkupLine($"[yellow]Skipped existing folder:[/] {path}");
                    return;
                }

                if (overwrite == OverwriteBehavior.Ask &&
                    !AnsiConsole.Confirm($"Folder {path} exists. Overwrite?"))
                    return;

                Directory.Delete(path, true);
            }
            Directory.CreateDirectory(path);
        }

        public static bool HandleExistingFile(string path, OverwriteBehavior overwrite)
        {
            if (!File.Exists(path)) return true;

            if (overwrite == OverwriteBehavior.Skip)
            {
                AnsiConsole.MarkupLine($"[yellow]Skipped existing file:[/] {path}");
                return false;
            }

            if (overwrite == OverwriteBehavior.Ask &&
                !AnsiConsole.Confirm($"File {path} exists. Overwrite?"))
                return false;

            File.Delete(path);
            return true;
        }
    }
}