using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;

public class FileSystemContext
{
    private readonly PathResolver _pathResolver;

    public IConnectionState State { get; private set; }

    public PathName CurrentPath { get; private set; }

    public FileSystemContext()
    {
        State = new DisconnectedState();
        CurrentPath = new PathName("/");
        _pathResolver = new PathResolver();
    }

    public void ChangeState(IConnectionState state)
    {
        State = state;
        CurrentPath = new PathName("/");
    }

    public ConnectionResult Connect(IFileSystem fileSystem)
    {
        return State.Connect(this, fileSystem);
    }

    public ConnectionResult Disconnect()
    {
        return State.Disconnect(this);
    }

    public IFileSystem? FindFileSystem()
    {
        return State.FindFileSystem();
    }

    public bool TryResolvePath(PathName path, [NotNullWhen(true)] out PathName? result)
    {
        return _pathResolver.TryResolve(CurrentPath, path, out result);
    }

    public FileComponentOperationResult GoToPath(PathName path)
    {
        IFileSystem? fileSystem = FindFileSystem();
        if (fileSystem is null)
        {
            return new FileComponentOperationResult.NotConnected();
        }

        if (!TryResolvePath(path, out PathName? resolvedPath))
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        if (!fileSystem.DirectoryExists(resolvedPath.Value))
        {
            return new FileComponentOperationResult.DirectoryNotFound();
        }

        CurrentPath = resolvedPath.Value;
        return new FileComponentOperationResult.Success();
    }
}