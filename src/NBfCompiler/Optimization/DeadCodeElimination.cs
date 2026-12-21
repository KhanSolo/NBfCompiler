using NBfCompiler.IR;

namespace NBfCompiler.Optimization;

// DeadCodeElimination.cs
public sealed class DeadCodeElimination
{
    public List<Instruction> Eliminate(List<Instruction> instructions)
    {
        var result = new List<Instruction>();
        foreach (var instr in instructions)
        {
            if (instr.Op == OpCode.Add && instr.Operand == 0) continue;
            if (instr.Op == OpCode.MovePointer && instr.Operand == 0) continue;
            result.Add(instr);
        }
        return result;
    }
}