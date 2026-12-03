using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

public class FileNameParser : IValueParser<FileName>
{
    public bool TryParse(string value, out FileName result)
    {
        return FileName.TryCreate(value, out result);
    }
}
