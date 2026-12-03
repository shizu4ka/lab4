using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;
using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;

public sealed class PositionalArgumentParser
{
    public bool TryParse(IReadOnlyCollection<string> values, IReadOnlyList<IParameterSpecification> parameters, [NotNullWhen(true)] out IReadOnlyCollection<ParsedArgument>? arguments)
    {
        if (values.Count != parameters.Count)
        {
            arguments = null;
            return false;
        }

        arguments = parameters.Zip(values, (parameter, value) => new ParsedArgument(parameter.Name, value)).ToArray();
        return true;
    }
}
