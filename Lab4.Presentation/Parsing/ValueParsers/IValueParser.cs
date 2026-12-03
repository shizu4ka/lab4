using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

public interface IValueParser<T>
{
    bool TryParse(string value, [MaybeNullWhen(false)] out T result);
}
