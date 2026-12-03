using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCommands;

public class FileShowCommand : ICommand
{
    public PathName Path { get; }

    private readonly IOutputWriter _writer;

    public FileShowCommand(PathName path, IOutputWriter writer)
    {
        Path = path;
        _writer = writer;
    }

    public CommandResult Execute(FileSystemContext context)
    {
        IFileSystem? fileSystem = context.FindFileSystem();
        if (fileSystem is null)
        {
            return new FileComponentOperationResult.NotConnected();
        }

        if (!context.TryResolvePath(Path, out PathName? path))
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        if (!fileSystem.FileExists(path.Value))
        {
            return new FileComponentOperationResult.FileNotFound();
        }

        _writer.WriteLine(fileSystem.GetFileContent(path.Value));
        return new FileComponentOperationResult.Success();
    }
}