/*
    It provides API for coding instructions x86 64

        An example of usage:

    assembler.Mov(Register.Rax, 10);
    assembler.Add(Register.Rax, 5);
    assembler.Cmp(Register.Rax, 15);
    assembler.Je(label);
    assembler.Label(label);
    assembler.Ret();

*/

// todo: implement
// REX-prefixes
// ModRM;
// SIB;
// Immediate operands;
// Relative jumps;
// Work with registers
// Work with memory
namespace NBfCompiler.Codegen;

public sealed class X64Assembler
{
    private readonly List<byte> result = new();

    public void Mov(Register r, int op) { }
    public void Add(Register r, int op) { }
    public void Cmp(Register r, int op) { }

    public Label CreateLabel()
    {
        return new Label();
    }

    public void Bind(Label label)
    {
        // Устанавливаем текущую позицию метки
    }

    public void Inc(Register register) { }

    public void Dec(Register register) { }

    public void Ret() => Emit(0xc3);

    public void Jmp(Label label)
    {
        // Генерируем переход
        // Сохраняем позицию displacement для последующего исправления
    }

    public void Je(Label label) { }

    public void Jne(Label label) { }

    public byte[] ToArray() => [.. result];

    private void Emit(byte opcode) => result.Add(opcode);
}