namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Results;

public abstract record CommandResult
{
    public string Message { get; }

    protected CommandResult(string message)
    {
        Message = message;
    }
}