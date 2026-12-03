using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeComands;

public class TreeListCommand : ICommand
{
    private readonly TreeOutput _treeOutput;

    public TreeDepth Depth { get; }

    public TreeListCommand(TreeDepth depth, TreeOutput treeOutput)
    {
        Depth = depth;
        _treeOutput = treeOutput;
    }

    public CommandResult Execute(FileSystemContext context)
    {
        IFileSystem? fileSystem = context.FindFileSystem();
        if (fileSystem is null)
        {
            return new FileComponentOperationResult.NotConnected();
        }

        if (!fileSystem.DirectoryExists(context.CurrentPath))
        {
            return new FileComponentOperationResult.DirectoryNotFound();
        }

        _treeOutput.Render(fileSystem.GetCatalogContent(context.CurrentPath), Depth);
        return new FileComponentOperationResult.Success();
    }
}