using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;

public class DisconnectedState : IConnectionState
{
    public ConnectionResult Connect(FileSystemContext context, IFileSystem fileSystem)
    {
        if (!fileSystem.DirectoryExists(new PathName("/")))
        {
            return new ConnectionResult.ConnectionFailed();
        }

        context.ChangeState(new ConnectedState(fileSystem));
        return new ConnectionResult.Success();
    }

    public ConnectionResult Disconnect(FileSystemContext context)
    {
        return new ConnectionResult.NotConnected();
    }

    public IFileSystem? FindFileSystem()
    {
        return null;
    }
}