
public sealed class InstructionFolding
{
    public List<Instruction> Optimize(List<Instruction> instructions)
    {
        var result = instructions;
        int l = 1;
        var prev = result[0];
        while(l < result.Count)
        {
            var cur = result[l];
            if(prev.Op == cur.Op)
            {
                // todo implement
            }
            l++;
        }
        Console.WriteLine("Not implemented yet");
        return result;
    }
}
