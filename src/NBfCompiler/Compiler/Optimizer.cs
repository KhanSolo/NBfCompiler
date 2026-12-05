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

class Optimizer
{
    public IReadOnlyCollection<Instruction> Optimize(IReadOnlyCollection<Instruction> instructions)
    {
        using var _ = Logger.Measure();
        // todo
        return instructions;
    }
}