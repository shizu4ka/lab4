using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectionCommands;

public class DisconnectCommand : ICommand
{
    public CommandResult Execute(FileSystemContext context)
    {
        return context.Disconnect();
    }
}