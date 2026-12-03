namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Specifications;

public class ArgumentDefinition
{
    public IReadOnlyList<IParameterSpecification> Positionals { get; }

    public IReadOnlyCollection<IParameterSpecification> Flags { get; }

    public ArgumentDefinition(IEnumerable<IParameterSpecification> parameters)
    {
        IParameterSpecification[] specifications = parameters.ToArray();
        Positionals = specifications.Where(parameter => !parameter.IsFlag).ToArray();
        Flags = specifications.Where(parameter => parameter.IsFlag).ToArray();
    }
}
