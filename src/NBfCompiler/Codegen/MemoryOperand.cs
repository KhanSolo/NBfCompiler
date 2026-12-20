namespace NBfCompiler.Codegen;

public readonly struct MemoryOperand
{
    public Register Base { get; }
    public int Displacement { get; }
}