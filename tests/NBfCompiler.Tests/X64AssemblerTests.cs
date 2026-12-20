using NBfCompiler.Codegen;

namespace NBfCompiler.Tests;

public sealed class X64AssemblerTests
{
    private readonly X64Assembler _asm = new();

    [Theory]
    [InlineData(Register.Rax, Register.Rbx, 0x48, 0x89, 0xD8)]
    [InlineData(Register.Rcx, Register.Rax, 0x48, 0x89, 0xC1)]
    [InlineData(Register.R8, Register.R9, 0x4D, 0x89, 0xC8)]
    [InlineData(Register.R9, Register.R8, 0x4D, 0x89, 0xC1)]
    [InlineData(Register.Rax, Register.R8, 0x4C, 0x89, 0xC0)]
    [InlineData(Register.R8, Register.Rax, 0x49, 0x89, 0xC0)]
    public void Mov(Register dst, Register src, byte rex, byte opcode, byte modrm)
    {
        _asm.Mov(dst, src);
        var arr = _asm.ToArray();
        Assert.Equal(3, arr.Length);
        Assert.Equal(rex, arr[0]);
        Assert.Equal(opcode, arr[1]);
        Assert.Equal(modrm, arr[2]);
    }
}