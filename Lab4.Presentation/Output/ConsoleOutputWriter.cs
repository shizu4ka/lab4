using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Output;

public sealed class ConsoleOutputWriter : IOutputWriter
{
    public void WriteLine(string value)
    {
        Console.WriteLine(value);
    }
}