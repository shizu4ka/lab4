using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;

public class ConnectedState : IConnectionState
{
    public IFileSystem FileSystem { get; }

    public ConnectedState(IFileSystem fileSystem)
    {
        FileSystem = fileSystem;
    }

    public ConnectionResult Connect(FileSystemContext context, IFileSystem fileSystem)
    {
        return new ConnectionResult.AlreadyConnected();
    }

    public ConnectionResult Disconnect(FileSystemContext context)
    {
        context.ChangeState(new DisconnectedState());
        return new ConnectionResult.Success();
    }

    public IFileSystem? FindFileSystem()
    {
        return FileSystem;
    }
}