using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

public class TreeDepthParser : IValueParser<TreeDepth>
{
    public bool TryParse(string value, out TreeDepth result)
    {
        if (!int.TryParse(value, out int depth))
        {
            result = default;
            return false;
        }

        return TreeDepth.TryCreate(depth, out result);
    }
}
