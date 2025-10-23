using System.IO;

namespace DddCli.Core
{
    public class ProjectContext
    {
        public string AppName { get; set; } = default!;
        public string Framework { get; set; } = "net8.0";
        public bool IncludeWorker { get; set; }
        public bool IncludeBlazor { get; set; }
        public bool IncludeMigration { get; set; }

        public OverwriteBehavior Overwrite { get; set; } = OverwriteBehavior.Ask;

        public string RootPath => Path.Combine(Directory.GetCurrentDirectory(), AppName);
        public string SrcPath => Path.Combine(RootPath, "src");
    }
}