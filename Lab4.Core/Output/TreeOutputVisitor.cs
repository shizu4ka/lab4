using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileComponents;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Output;

public class TreeOutputVisitor : IFileComponentVisitor
{
    private readonly TreeOutputSettings _settings;
    private readonly IOutputWriter _writer;
    private readonly string _prefix;
    private readonly int _remainingDepth;
    private readonly bool _isRoot;

    public TreeOutputVisitor(
        TreeOutputSettings settings,
        IOutputWriter writer,
        string prefix,
        int remainingDepth,
        bool isRoot = false)
    {
        _settings = settings;
        _writer = writer;
        _prefix = prefix;
        _remainingDepth = remainingDepth;
        _isRoot = isRoot;
    }

    public void Visit(FileComponent file)
    {
        if (_isRoot)
        {
            _writer.WriteLine(file.Path.Value);
            return;
        }

        _writer.WriteLine(_prefix + _settings.FileSymbol + file.Name.Value);
    }

    public void Visit(DirectoryComponent directory)
    {
        _writer.WriteLine(_isRoot ? directory.Path.Value : _prefix + _settings.DirectorySymbol + directory.Name.Value);
        if (_remainingDepth == 0)
        {
            return;
        }

        var childVisitor = new TreeOutputVisitor(_settings, _writer, _isRoot ? string.Empty : _prefix + _settings.Offset, _remainingDepth - 1);
        foreach (IFileComponent component in directory.Components)
        {
            component.Accept(childVisitor);
        }
    }
}