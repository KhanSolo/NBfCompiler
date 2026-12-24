/*
    Brainfuck source
    ++++++++[>+++++++++.

    Lexer / Parser
    Checking commands and braces match

    Intermediate Representation (IR)
    Abstract instructions Brainfuck

    Optimizer
    Operations folding and cycles optimization

    x86-64 Code Generator
    Генерация байтов машинных инструкций

    Executable Writer
    Формирование Windows PE32+ файла

    Windows x64 .exe
*/

using NBfCompiler.Codegen;
using NBfCompiler.Compiler;
using NBfCompiler.PE;

namespace NBfCompiler;

static class Program
{
    static void Main(string[] args)
    {
        if (!(args.Length == 1 || args.Length == 2))
        {
            Console.WriteLine("Usage: nbfcompiler <input>.bf [output.exe]");
            return;
        }

        var inputFile = args[0];
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"File not found: '{inputFile}'");
            return;
        }
        WriteLine("inputFile:", inputFile);

        var source = File.ReadAllText(inputFile);
        //WriteLine("source:", source);

        var tokens = new Lexer(source).Tokenize();
        //WriteLine("tokens:", string.Join(Environment.NewLine, tokens.Select(t => t.ToString())));

        var instructions = new Parser(tokens).Parse();
        WriteLine("Parser instructions:", string.Join(Environment.NewLine, instructions.Select(t => t.ToString())));

        instructions = new Optimizer().Optimize(instructions);
        WriteLine("Optimizer instructions:", string.Join(Environment.NewLine, instructions.Select(t => t.ToString())));

        var machineCode = new X64CodeGenerator().Generate(instructions);
        WriteLine("X64CodeGenerator machineCode:", string.Join(' ', machineCode.Select(t => t.ToString())));

        string outputFileName = args.Length == 2
                                ? args[1]
                                : "output.exe";
        new PEWriter().Write(
            outputFileName,
            machineCode
        );
    }

    private static void WriteLine(string step, string? str = null)
    {
#if DEBUG
        Console.WriteLine("--------------------");
        Console.WriteLine(step);
        Console.WriteLine(str ?? "NotImplemented");
        Console.WriteLine("--------------------");
#endif  
    }
}
