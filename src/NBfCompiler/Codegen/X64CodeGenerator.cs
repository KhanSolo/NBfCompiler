/*
Generation of x86-64 machine code

I would pick up a next execution model:

    R12 — указатель на текущую ячейку Brainfuck.
    R13 — указатель на начало ленты.
    RAX, RCX, RDX — временные регистры.
    Лента — массив байтов размером, например, 30 000 ячеек.

Пример соответствия:

Brainfuck       Идея машинного кода
>               inc r12
<               dec r12
+               inc byte ptr [r12]
-               dec byte ptr [r12]
.               Output function call
,               Input function call
[               Проверка текущей ячейки и условный переход
]               Проверка текущей ячейки и обратный переход

Important: это не единственный вариант распределения регистров.
Например, можно использовать RDI для указателя ленты,
но тогда придётся учитывать соглашение о вызовах Windows x64.

How to implement loops:

Возьмём программу:
brainfuck

++[>+<-]

Её логика:
text

Add(2)

LoopStart:
    если текущая ячейка == 0:
        перейти после LoopEnd

    MovePointer(1)
    Add(1)
    MovePointer(-1)
    Add(-1)

    перейти к LoopStart
LoopEnd:

В машинном коде это будет выглядеть концептуально так:
asm

add byte ptr [r12], 2

loop_start:
    cmp byte ptr [r12], 0
    je loop_end

    inc r12
    inc byte ptr [r12]
    dec r12
    dec byte ptr [r12]

    jmp loop_start

loop_end:

Тебе понадобится механизм разрешения адресов переходов (branch patching).

Например:

    Генерируешь JE с временным смещением 0.
    Запоминаешь позицию четырёхбайтового displacement.
    Генерируешь тело цикла.
    Генерируешь JMP обратно.
    Вычисляешь относительное смещение JE.
    Подставляешь его в ранее зарезервированные четыре байта.

Для вложенных циклов используем Stack<int>.
csharp

Stack<int> loopStack = new();

void EmitLoopStart()
{
    EmitCmpCurrentCell();
    int patchPosition = EmitConditionalJumpPlaceholder();

    loopStack.Push(patchPosition);
}

void EmitLoopEnd()
{
    int patchPosition = loopStack.Pop();

    // Генерация обратного перехода
    // И исправление адреса JE
}

Это упрощённый псевдокод: тебе ещё понадобится хранить адрес начала цикла.

 todo: implement WinAPI functions:

    CreateFileA: открывает существующие файлы или создает новые

    WriteFile: записывает данные в файл

    ReadFile: считывает данные из файла

    CloseHandle: закрывает файл

    GetStdHandle: возвращает дескриптор одного из стандартных устройств ввода или вывода

    GetLastError: возвращает код ошибки Windows, если ошибка возникает при выполнении любой из выше перечисленных функций.

*/
using NBfCompiler.IR;
using NBfCompiler.Loggers;

namespace NBfCompiler.Codegen;

public sealed class X64CodeGenerator
{
    private readonly X64Assembler _assembler = new();

    public byte[] Generate(List<Instruction> instructions)
    {
        using var _ = Logger.Measure();

        // todo machine Code generation
        foreach (var instr in instructions)
        {
            switch (instr)
            {
                default:

                    break;
            }
        }

        _assembler.Ret();

        var machineCode = _assembler.ToArray();
        return machineCode;
    }
}