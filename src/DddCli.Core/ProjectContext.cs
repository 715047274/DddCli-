using System.IO;

namespace DddCli.Core
{
    public class ProjectContext
    {
        public string AppName { get; }
        public string RootPath { get; }
        public string SrcPath => Path.Combine(RootPath, "src");
        public OverwriteBehavior Overwrite { get; }

        public ProjectContext(string appName, OverwriteBehavior overwrite)
        {
            AppName = appName;
            RootPath = Path.Combine(Directory.GetCurrentDirectory(), appName);
            Overwrite = overwrite;
        }
    }
}