namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Output;

public record TreeOutputSettings
{
    public string FileSymbol { get; }

    public string DirectorySymbol { get; }

    public string Offset { get; }

    public TreeOutputSettings(string fileSymbol, string directorySymbol, string offset)
    {
        FileSymbol = fileSymbol;
        DirectorySymbol = directorySymbol;
        Offset = offset;
    }
}