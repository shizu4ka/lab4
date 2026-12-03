using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileComponents;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Output;

public interface IFileComponentVisitor
{
    void Visit(FileComponent file);

    void Visit(DirectoryComponent directory);
}