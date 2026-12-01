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
    static void Main()
    {
        string source = "+++>--[<+>]";

        var lexer = new Lexer(source);
        var tokens = lexer.Tokenize();

        foreach (var token in tokens)
        {
            Console.WriteLine(token);
        }
    }
}
