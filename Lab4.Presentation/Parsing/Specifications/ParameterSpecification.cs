using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;
using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;

public class ParameterSpecification<T> : IParameterSpecification
{
    private readonly DefaultParameterValue? _defaultValue;

    public ParameterSpecification(string name, IValueParser<T> parser, bool isFlag = false)
    {
        Name = name;
        Parser = parser;
        IsFlag = isFlag;
    }

    public ParameterSpecification(string name, IValueParser<T> parser, bool isFlag, T defaultValue) : this(name, parser, isFlag)
    {
        _defaultValue = new DefaultParameterValue(defaultValue);
    }

    public string Name { get; }

    public IValueParser<T> Parser { get; }

    public bool IsFlag { get; }

    public bool IsRequired => _defaultValue is null;

    public bool TryGetDefault([MaybeNullWhen(false)] out T value)
    {
        if (_defaultValue is null)
        {
            value = default;
            return false;
        }

        value = _defaultValue.Value;
        return true;
    }

    private record DefaultParameterValue
    {
        public T Value { get; }

        public DefaultParameterValue(T value)
        {
            Value = value;
        }
    }
}
