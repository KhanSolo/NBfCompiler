using NBfCompiler.IR;

namespace NBfCompiler.Optimization;

// ZeroingLoopOptimization.cs — detect [-] and [+]
public sealed class ZeroingLoopOptimization
{
    public List<Instruction> Optimize(List<Instruction> instructions)
    {
        var result = new List<Instruction>();
        for (int i = 0; i < instructions.Count; i++)
        {
            if (i + 2 < instructions.Count
                && instructions[i].Op == OpCode.LoopStart
                && (instructions[i + 1].Op == OpCode.Add)
                && Math.Abs(instructions[i + 1].Operand) == 1
                && instructions[i + 2].Op == OpCode.LoopEnd)
            {
                // Replace [-] with MovePointer variant? No — with "mov byte [r12], 0"
                // Represent as a new OpCode.ClearCell if you add one
                result.Add(new Instruction(OpCode.ClearCell, 0, instructions[i].TokenPosition));
                i += 2;
            }
            else result.Add(instructions[i]);
        }
        return result;
    }
}