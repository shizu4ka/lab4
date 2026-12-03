using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileComponents;

public interface IFileComponent
{
    FileName Name { get; }

    PathName Path { get; }

    void Accept(IFileComponentVisitor visitor);
}