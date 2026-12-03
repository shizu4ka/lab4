using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCommands;

public class FileRenameCommand : ICommand
{
    public PathName Path { get; }

    public FileName Name { get; }

    public FileRenameCommand(PathName path, FileName name)
    {
        Path = path;
        Name = name;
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

        return fileSystem.RenameFile(path.Value, Name);
    }
}