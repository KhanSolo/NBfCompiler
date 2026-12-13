using NBfCompiler.IR;
namespace NBfCompiler.Optimization;

public sealed class InstructionFolding
{
    public List<Instruction> Optimize(List<Instruction> instructions)
    {
        if (instructions.Count < 2) return instructions;

        var result = instructions;
        int l = 0, r = 1;
        var prev = result[l];
        while(r < result.Count)
        {
            var cur = result[r];
            if(prev.Op == cur.Op)
            {
                // todo implement switch
                if(cur.Op == OpCode.Add)
                {
                    prev = prev with { Operand = prev.Operand + cur.Operand };
                    result[l] = prev;
                }
            }
            else
            {
                l++;
                prev = result[l];
                result[l] = cur;
            }
            r++;
        }
        result.RemoveRange(l+1, result.Count - (l+1));
        return result;
    }
}
