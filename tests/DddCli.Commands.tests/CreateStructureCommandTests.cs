using DddCli.Core;

namespace DddCli.Commands.tests;

public class CreateStructureCommandTests
{
    [Fact]
    public void Execute_ShouldCreateExpectedFolders()
    {
        // Arrange
        var appName = "Travel";
        var ctx = new ProjectContext(appName, OverwriteBehavior.Overwrite);
        var command = new CreateStructureCommand();
        // Act
        command.Execute(appName);

        // Assert
        var expectedFolders = new[]
        {
            ctx.RootPath,
            ctx.SrcPath,
            ctx.CorePath,
            ctx.InfrastructurePath,
            ctx.PresentationPath
        };

        foreach (var folder in expectedFolders)
            Assert.True(Directory.Exists(folder), $"Expected folder missing: {folder}");
    }

}