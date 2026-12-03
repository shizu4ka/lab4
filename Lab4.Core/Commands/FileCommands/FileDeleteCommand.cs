using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCommands;

public class FileDeleteCommand : ICommand
{
    public PathName Path { get; }

    public FileDeleteCommand(PathName path)
    {
        Path = path;
    }

    public CommandResult Execute(FileSystemContext context)
    {
        IFileSystem? fileSystem = context.FindFileSystem();
        if (fileSystem is null)
        {
            return new FileComponentOperationResult.NotConnected();
        }

        if (context.TryResolvePath(Path, out PathName? path) is false)
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        return fileSystem.DeleteFile(path.Value);
    }
}