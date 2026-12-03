using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCommands;

public class FileCopyCommand : ICommand
{
    public PathName SourcePath { get; }

    public PathName DestinationPath { get; }

    public FileName? Name { get; }

    public FileCopyCommand(PathName sourcePath, PathName destinationPath, FileName? name)
    {
        SourcePath = sourcePath;
        DestinationPath = destinationPath;
        Name = name;
    }

    public CommandResult Execute(FileSystemContext context)
    {
        IFileSystem? fileSystem = context.FindFileSystem();
        if (fileSystem is null)
        {
            return new FileComponentOperationResult.NotConnected();
        }

        if (context.TryResolvePath(SourcePath, out PathName? source) is false)
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        if (context.TryResolvePath(DestinationPath, out PathName? destination) is false)
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        return fileSystem.CopyFile(source.Value, destination.Value, Name);
    }
}