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
        while (r < result.Count)
        {
            var cur = result[r];
            if (prev.Op == cur.Op)
            {
                switch (cur.Op)
                {
                    case OpCode.Add:
                    case OpCode.MovePointer:
                        prev = prev with { Operand = prev.Operand + cur.Operand };
                        result[l] = prev;
                        break;
                }
            }
            else
            {
                l++;
                result[l] = cur;
                prev = cur;
            }
            r++;
        }
        result.RemoveRange(l + 1, result.Count - (l + 1));

#if DEBUG
        Console.WriteLine("------------------------");
        Console.WriteLine("InstructionFolding:");
        Console.WriteLine(string.Join(Environment.NewLine, result.Select(r => r.ToString())));
        Console.WriteLine("------------------------");
#endif

        return result;
    }
}
