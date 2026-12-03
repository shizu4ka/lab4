using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;

public interface IConnectionState
{
    ConnectionResult Connect(FileSystemContext context, IFileSystem fileSystem);

    ConnectionResult Disconnect(FileSystemContext context);

    IFileSystem? FindFileSystem();
}