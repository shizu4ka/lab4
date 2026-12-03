using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class LocalFileSystem : IFileSystem
{
    private readonly PhysicalPath _connectionPath;

    public LocalFileSystem(PhysicalPath connectionPath)
    {
        _connectionPath = connectionPath;
    }

    public FileComponentOperationResult DeleteFile(PathName path)
    {
        if (TryResolvePhysicalPath(path, out PhysicalPath physicalPath) is false)
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        if (File.Exists(physicalPath.Value) is false)
        {
            return new FileComponentOperationResult.FileNotFound();
        }

        File.Delete(physicalPath.Value);
        return new FileComponentOperationResult.Success();
    }

    public FileComponentOperationResult CopyFile(PathName copyPath, PathName destinationPath, FileName? name)
    {
        if (!TryResolvePhysicalPath(copyPath, out PhysicalPath source) || !TryResolvePhysicalPath(destinationPath, out PhysicalPath destination))
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        if (!File.Exists(source.Value))
        {
            return new FileComponentOperationResult.FileNotFound();
        }

        if (!Directory.Exists(destination.Value))
        {
            return new FileComponentOperationResult.DirectoryNotFound();
        }

        string fileName = name?.Value ?? Path.GetFileName(source.Value);
        if (!IsValidPhysicalName(fileName))
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        string targetPath = Path.Combine(destination.Value, fileName);

        File.Copy(source.Value, targetPath);
        return new FileComponentOperationResult.Success();
    }

    public FileComponentOperationResult MoveFile(PathName copyPath, PathName destinationPath)
    {
        if (!TryResolvePhysicalPath(copyPath, out PhysicalPath source) || !TryResolvePhysicalPath(destinationPath, out PhysicalPath destination))
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        if (!File.Exists(source.Value))
        {
            return new FileComponentOperationResult.FileNotFound();
        }

        if (!Directory.Exists(destination.Value))
        {
            return new FileComponentOperationResult.DirectoryNotFound();
        }

        string targetPath = Path.Combine(destination.Value, Path.GetFileName(source.Value));
        return MoveToTarget(source.Value, targetPath);
    }

    public FileComponentOperationResult RenameFile(PathName path, FileName fileName)
    {
        if (!TryResolvePhysicalPath(path, out PhysicalPath physicalPath) || !IsValidPhysicalName(fileName.Value))
        {
            return new FileComponentOperationResult.InvalidPath();
        }

        if (!File.Exists(physicalPath.Value))
        {
            return new FileComponentOperationResult.FileNotFound();
        }

        string? directoryPath = Path.GetDirectoryName(physicalPath.Value);
        if (directoryPath is null)
        {
            return new FileComponentOperationResult.DirectoryNotFound();
        }

        string targetPath = Path.Combine(directoryPath, fileName.Value);
        return MoveToTarget(physicalPath.Value, targetPath);
    }

    public string GetFileContent(PathName path)
    {
        PhysicalPath physicalPath = ResolvePhysicalPath(path);
        string content = File.ReadAllText(physicalPath.Value);
        return content;
    }

    public IFileComponent GetCatalogContent(PathName catalogName)
    {
        PhysicalPath physicalPath = ResolvePhysicalPath(catalogName);
        string directoryName = catalogName.Value == "/" ? "Root" : Path.GetFileName(catalogName.Value);
        var component = new DirectoryComponent(new FileName(directoryName), catalogName, EnumerateComponents(physicalPath, catalogName));
        return component;
    }

    public bool DirectoryExists(PathName path)
    {
        return TryResolvePhysicalPath(path, out PhysicalPath physicalPath) && Directory.Exists(physicalPath.Value);
    }

    public bool FileExists(PathName path)
    {
        return TryResolvePhysicalPath(path, out PhysicalPath physicalPath) && File.Exists(physicalPath.Value);
    }

    private FileComponentOperationResult MoveToTarget(string source, string target)
    {
        if (TargetExists(target))
        {
            return new FileComponentOperationResult.OperationFailed("Same names");
        }

        File.Move(source, target);
        return new FileComponentOperationResult.Success();
    }

    private bool TargetExists(string path)
    {
        return File.Exists(path) || Directory.Exists(path);
    }

    private bool IsValidPhysicalName(string? name)
    {
        return !string.IsNullOrEmpty(name) &&
               name != "." && name != ".." &&
               name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
               Path.GetFileName(name) == name;
    }

    private bool TryResolvePhysicalPath(PathName path, out PhysicalPath result)
    {
        result = default;
        if (string.IsNullOrEmpty(path.Value) || !path.Value.StartsWith('/'))
        {
            return false;
        }

        string relativePath = path.Value.TrimStart('/');
        var physicalPath = new PhysicalPath(Path.Combine(_connectionPath.Value, relativePath));
        string relativeToRoot = Path.GetRelativePath(_connectionPath.Value, physicalPath.Value);
        if (Path.IsPathRooted(relativeToRoot) || relativeToRoot == ".." ||
            relativeToRoot.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
        {
            return false;
        }

        result = physicalPath;
        return true;
    }

    private PhysicalPath ResolvePhysicalPath(PathName path)
    {
        if (TryResolvePhysicalPath(path, out PhysicalPath result) is false)
        {
            throw new ArgumentException("Invalid path");
        }

        return result;
    }

    private IEnumerable<IFileComponent> EnumerateComponents(PhysicalPath physicalPath, PathName parentPath)
    {
        foreach (string path in Directory.EnumerateFileSystemEntries(physicalPath.Value))
        {
            var name = new FileName(Path.GetFileName(path));
            var componentPath = new PathName(parentPath.Value.TrimEnd('/') + '/' + name.Value);
            if (Directory.Exists(path))
            {
                IEnumerable<IFileComponent> components = EnumerateComponents(new PhysicalPath(path), componentPath);
                yield return new DirectoryComponent(name, componentPath, components);
            }
            else
            {
                yield return new FileComponent(name, componentPath);
            }
        }
    }
}