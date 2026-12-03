using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectionCommands;

public class ConnectCommand : ICommand
{
    private readonly IFileSystemFactory _factory;

    public string Address { get; }

    public ConnectCommand(string address, IFileSystemFactory factory)
    {
        Address = address;
        _factory = factory;
    }

    public CommandResult Execute(FileSystemContext context)
    {
        if (context.FindFileSystem() is not null)
        {
            return new ConnectionResult.AlreadyConnected();
        }

        if (!_factory.TryCreate(Address, out IFileSystem? fileSystem))
        {
            return new ConnectionResult.InvalidPath();
        }

        return context.Connect(fileSystem);
    }
}