namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;

public interface IParameterSpecification
{
    string Name { get; }

    bool IsFlag { get; }

    bool IsRequired { get; }
}
