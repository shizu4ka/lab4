using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Factories;

public class LocalFileSystemFactory : IFileSystemFactory
{
    public bool TryCreate(string address, [NotNullWhen(true)] out IFileSystem? fileSystem)
    {
        fileSystem = null;
        if (string.IsNullOrWhiteSpace(address))
        {
            return false;
        }

        fileSystem = new LocalFileSystem(new PhysicalPath(address));
        return true;
    }
}