using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public class Splitter
{
    public bool TrySplit(string input, [NotNullWhen(true)] out IReadOnlyList<string>? result)
    {
        var parts = new List<string>();
        string currentPart = string.Empty;
        bool insideQuotes = false;
        bool tokenStarted = false;
        foreach (char character in input)
        {
            if (character == '"')
            {
                insideQuotes = !insideQuotes;
                tokenStarted = true;
                continue;
            }

            if (char.IsWhiteSpace(character) && !insideQuotes)
            {
                if (tokenStarted)
                {
                    parts.Add(currentPart);
                    currentPart = string.Empty;
                    tokenStarted = false;
                }

                continue;
            }

            currentPart += character;
            tokenStarted = true;
        }

        if (insideQuotes)
        {
            result = null;
            return false;
        }

        if (tokenStarted)
        {
            parts.Add(currentPart);
        }

        result = parts;
        return true;
    }
}
