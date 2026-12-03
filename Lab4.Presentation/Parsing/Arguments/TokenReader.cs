namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;

public sealed class TokenReader
{
    private readonly Queue<string> _tokens;

    public TokenReader(IEnumerable<string> tokens)
    {
        _tokens = new Queue<string>(tokens);
    }

    public string? Read()
    {
        return _tokens.TryDequeue(out string? token) ? token : null;
    }
}