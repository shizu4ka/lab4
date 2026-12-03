using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public interface ICommand
{
    CommandResult Execute(FileSystemContext context);
}