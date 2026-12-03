namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Results;

public abstract record ConnectionResult : CommandResult
{
    private ConnectionResult(string message) : base(message) { }

    public sealed record Success() : ConnectionResult("Success") { }

    public sealed record AlreadyConnected() : ConnectionResult("File system already connected") { }

    public sealed record NotConnected() : ConnectionResult("Not connected") { }

    public sealed record InvalidPath() : ConnectionResult("Invalid path") { }

    public sealed record ConnectionFailed() : ConnectionResult("Connection failed") { }
}