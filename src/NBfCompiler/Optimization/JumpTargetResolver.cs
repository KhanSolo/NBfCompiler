using NBfCompiler.IR;
namespace NBfCompiler.Optimization;

public sealed class JumpTargetResolver
{
    public List<Instruction> Resolve(List<Instruction> result)
    {
        var stack = new Stack<int>();
        for (var i = 0; i < result.Count; i++)
        {
            var instr = result[i];
            switch (instr.Op)
            {
                case OpCode.LoopStart:
                    {
                        stack.Push(i);
                        break;
                    }
                case OpCode.LoopEnd:
                    {
                        var startIdx = stack.Pop();
                        var loopStart = result[startIdx];
                        if (loopStart.JumpTarget != i)
                        {
                            result[startIdx] = result[startIdx] with
                            {
                                JumpTarget = i,
                            };
                        }
                        if (instr.JumpTarget != startIdx) // loopEnd
                        {
                            result[i] = result[i] with
                            {
                                JumpTarget = startIdx,
                            };
                        }
                        break;
                    }
            }
        }
        return result;
    }
}
