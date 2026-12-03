using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Output;

public class TreeOutput
{
    private readonly TreeOutputSettings _settings;

    private readonly IOutputWriter _writer;

    public TreeOutput(TreeOutputSettings settings, IOutputWriter writer)
    {
        _settings = settings;
        _writer = writer;
    }

    public void Render(IFileComponent component, TreeDepth depth)
    {
        component.Accept(new TreeOutputVisitor(_settings, _writer, string.Empty, depth.Value, isRoot: true));
    }
}