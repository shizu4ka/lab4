using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileComponents;

public class DirectoryComponent : IFileComponent
{
    public FileName Name { get; }

    public PathName Path { get; }

    public IEnumerable<IFileComponent> Components { get; }

    public DirectoryComponent(FileName name, PathName path, IEnumerable<IFileComponent> components)
    {
        Name = name;
        Path = path;
        Components = components;
    }

    public void Accept(IFileComponentVisitor visitor)
    {
        visitor.Visit(this);
    }
}