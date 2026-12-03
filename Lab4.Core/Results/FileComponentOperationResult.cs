namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Results;

public abstract record FileComponentOperationResult : CommandResult
{
    private FileComponentOperationResult(string message) : base(message) { }

    public sealed record Success() : FileComponentOperationResult("Success") { }

    public sealed record NotConnected() : FileComponentOperationResult("Not connected") { }

    public sealed record InvalidPath() : FileComponentOperationResult("Invalid path") { }

    public sealed record DirectoryNotFound() : FileComponentOperationResult("Directory not found.");

    public sealed record FileNotFound() : FileComponentOperationResult("File not found.");

    public sealed record OperationFailed(string Reason) : FileComponentOperationResult(Reason) { }
}