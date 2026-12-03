using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IFileSystem
{
    FileComponentOperationResult DeleteFile(PathName path);

    FileComponentOperationResult CopyFile(PathName copyPath, PathName destinationPath, FileName? name);

    FileComponentOperationResult MoveFile(PathName copyPath, PathName destinationPath);

    FileComponentOperationResult RenameFile(PathName path, FileName fileName);

    string GetFileContent(PathName path);

    IFileComponent GetCatalogContent(PathName catalogName);

    bool DirectoryExists(PathName path);

    bool FileExists(PathName path);
}