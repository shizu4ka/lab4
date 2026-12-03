using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileComponents;

public class FileComponent : IFileComponent
{
    public FileName Name { get; }

    public PathName Path { get; }

    public FileComponent(FileName name, PathName path)
    {
        Name = name;
        Path = path;
    }

    public void Accept(IFileComponentVisitor visitor)
    {
        visitor.Visit(this);
    }
}