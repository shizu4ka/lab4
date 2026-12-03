using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Arguments;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ValueParsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public static class Program
{
    public static void Main()
    {
        var context = new FileSystemContext();
        IOutputWriter writer = new ConsoleOutputWriter();
        var argumentParser = new ArgumentParser(new FlagArgumentParser(), new PositionalArgumentParser());
        var tokenizer = new Splitter();
        var treeSettings = new TreeOutputSettings(string.Empty, "─── ", "    ");
        var treeRenderer = new TreeOutput(treeSettings, writer);
        IFileSystemFactory factory = new LocalFileSystemFactory();
        var binder = new ArgumentBinder();
        var pathParser = new PathNameParser();
        var nameParser = new FileNameParser();
        var optionalNameParser = new OptionalValueParser<FileName>(nameParser);
        var stringParser = new StringValueParser();
        var factories = new ICommandFactory[]
        {
            new ConnectCommandFactory(binder, stringParser, factory),
            new DisconnectCommandFactory(),
            new TreeGoToPathCommandFactory(binder, pathParser),
            new TreeListCommandFactory(binder, new TreeDepthParser(), treeRenderer),
            new FileDeleteCommandFactory(binder, pathParser),
            new FileCopyCommandFactory(binder, pathParser, optionalNameParser),
            new FileMoveCommandFactory(binder, pathParser),
            new FileRenameCommandFactory(binder, pathParser, nameParser),
            new FileShowCommandFactory(binder, pathParser, stringParser, writer),
        };
        var parser = new CommandParser(tokenizer, argumentParser, factories.Select(item => item.Definition));
        var application = new ConsoleApplication(parser, new CommandFactory(factories), context, writer);
        application.Run();
    }
}
