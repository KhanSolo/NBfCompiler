/*
После того как компилятор начнёт работать, можно реализовать несколько интересных оптимизаций.

Оптимизация             Пример      Результат
Constant folding        +++++       Add(5)
Pointer folding         >>>>        MovePointer(4)
Zeroing loop            [-]         ClearCell
Multiplication loop     [->++<]     MultiplyCell(2)
Dead code elimination   +-          Удаление операций

Особенно интересен пример:
brainfuck

[-]

Вместо генерации цикла:
asm

loop:
    cmp byte ptr [r12], 0
    je end
    dec byte ptr [r12]
    jmp loop
end:

Можно сгенерировать всего одну инструкцию:
asm

mov byte ptr [r12], 0

Это значительно быстрее.
*/
using NBfCompiler.IR;
using NBfCompiler.Loggers;
using NBfCompiler.Optimization;

namespace NBfCompiler.Compiler;

public sealed class Optimizer
{
    readonly InstructionFolding _folding = new();
    readonly DeadCodeElimination _elimination = new();
    readonly ZeroingLoopOptimization _zeroLoop = new();
    readonly JumpTargetResolver _jumpResolver = new();

    public List<Instruction> Optimize(List<Instruction> instructions)
    {
        using var _ = Logger.Measure();

        var result = instructions;
        result = _folding.Optimize(result);
        result = _elimination.Eliminate(result);
        result = _zeroLoop.Optimize(result);
        result = _jumpResolver.Resolve(result);

        return result;
    }
}