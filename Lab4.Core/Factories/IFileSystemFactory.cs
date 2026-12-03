using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Factories;

public interface IFileSystemFactory
{
    bool TryCreate(string address, [NotNullWhen(true)] out IFileSystem? fileSystem);
}