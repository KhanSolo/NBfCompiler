/*
    Brainfuck source
    ++++++++[>+++++++++.

    Lexer / Parser
    Проверка команд и сопоставление скобок

    Intermediate Representation (IR)
    Абстрактные инструкции Brainfuck

    Optimizer
    Свертка операций и оптимизация циклов

    x86-64 Code Generator
    Генерация байтов машинных инструкций

    Executable Writer
    Формирование Windows PE32+ файла

    Windows x64 .exe

*/


static class Program
{
    static void Main(string[] args)
    {
        // string source = "+++>--[<+>]";
        // var lexer = new Lexer(source);
        // var tokens = lexer.Tokenize();
        // foreach (var token in tokens)  
        //     Console.WriteLine(token);
        if(args.Length != 1) {
            Console.WriteLine("Usage: nbfcompiler <input>.bf");
            return;
        }
        
        var inputFile = args[0];
        if(!File.Exists(inputFile)) {
            Console.WriteLine($"File not found: '{inputFile}'");
            return;
        }

        var source = File.ReadAllText(inputFile);
        var tokens = new Lexer(source).Tokenize();
        var instructions = new Parser(tokens).Parse();
        instructions = new Optimizer().Optimize(instructions);
        var machineCode = new X64CodeGenerator().Generate(instructions);
        new PEWriter().Write(
            "output.exe",
            machineCode
        );
    }
}
