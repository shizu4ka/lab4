using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using System.Diagnostics.CodeAnalysis;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public class PathResolver
{
    public bool TryResolve(PathName currentPath, PathName targetPath, [NotNullWhen(true)] out PathName? result)
    {
        result = null;
        if (string.IsNullOrEmpty(currentPath.Value) || string.IsNullOrEmpty(targetPath.Value))
        {
            return false;
        }

        var segments = new List<string>();
        if (!targetPath.Value.StartsWith('/'))
        {
            segments.AddRange(currentPath.Value.Split('/', StringSplitOptions.RemoveEmptyEntries));
        }

        foreach (string segment in targetPath.Value.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (segment == ".")
            {
                continue;
            }

            if (segment == "..")
            {
                if (segments.Count == 0)
                {
                    return false;
                }

                segments.RemoveAt(segments.Count - 1);
                continue;
            }

            segments.Add(segment);
        }

        string resolvedPath = "/" + string.Join("/", segments);
        result = new PathName(resolvedPath);
        return true;
    }
}