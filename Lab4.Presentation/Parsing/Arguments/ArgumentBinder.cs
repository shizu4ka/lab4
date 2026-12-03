using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;

public class ArgumentBinder
{
    public CommandParsingResult<T> Bind<T>(ParsedArgument[] arguments, ParameterSpecification<T> specification)
    {
        string? value = arguments.FirstOrDefault(argument => argument.Name == specification.Name)?.Value;

        if (value is null)
        {
            if (specification.TryGetDefault(out T? defaultValue))
            {
                return new CommandParsingResult<T>.Success(defaultValue);
            }

            return new CommandParsingResult<T>.Failure(new ParsingError.MissingArgument(specification.Name));
        }

        if (!specification.Parser.TryParse(value, out T? parsed))
        {
            return new CommandParsingResult<T>.Failure(new ParsingError.InvalidValue(specification.Name));
        }

        return new CommandParsingResult<T>.Success(parsed);
    }
}
