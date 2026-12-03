using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeComands;

public class TreeGoToPathCommand : ICommand
{
    public PathName Path { get; }

    public TreeGoToPathCommand(PathName path)
    {
        Path = path;
    }

    public CommandResult Execute(FileSystemContext context)
    {
        return context.GoToPath(Path);
    }
}