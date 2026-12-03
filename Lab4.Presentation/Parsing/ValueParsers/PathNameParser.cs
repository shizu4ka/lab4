using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

public class PathNameParser : IValueParser<PathName>
{
    public bool TryParse(string value, out PathName result)
    {
        return PathName.TryCreate(value, out result);
    }
}
