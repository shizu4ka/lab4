using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Output;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Results;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class ConsoleApplication
{
    private readonly CommandParser _parser;
    private readonly CommandFactory _commandFactory;
    private readonly FileSystemContext _context;
    private readonly IOutputWriter _writer;

    public ConsoleApplication(CommandParser parser, CommandFactory commandFactory, FileSystemContext context, IOutputWriter writer)
    {
        _parser = parser;
        _commandFactory = commandFactory;
        _context = context;
        _writer = writer;
    }

    public void Run()
    {
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null || input == "exit")
            {
                return;
            }

            try
            {
                CommandParsingResult<ParsedCommand> parseResult = _parser.Parse(input);

                if (!parseResult.TryGetValue(out ParsedCommand? parsed))
                {
                    _writer.WriteLine(parseResult.ParsingError.Message);
                    continue;
                }

                CommandParsingResult<ICommand> createResult = _commandFactory.Create(parsed);

                if (!createResult.TryGetValue(out ICommand? command))
                {
                    _writer.WriteLine(createResult.ParsingError.Message);
                    continue;
                }

                CommandResult result = command.Execute(_context);
                _writer.WriteLine(result.Message);
            }
            catch (ArgumentException exception)
            {
                _writer.WriteLine(exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                _writer.WriteLine(exception.Message);
            }
            catch (UnauthorizedAccessException)
            {
                _writer.WriteLine("Access denied.");
            }
            catch (IOException exception)
            {
                _writer.WriteLine(exception.Message);
            }
        }
    }
}
