using NBfCompiler.IR;
using NBfCompiler.Optimization;

namespace NBfCompiler.Tests.Optimization;

public sealed class ZeroingLoopOptimizationTests
{
    private readonly ZeroingLoopOptimization _sut = new();

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void LoopZeroTest(int operand)
    {
        var result = _sut.Optimize(new() {
            new Instruction(OpCode.LoopStart, 0, 0, 2),
            new Instruction(OpCode.Add, operand, 1),
            new Instruction(OpCode.LoopEnd, 0, 2, 0),
            });

        Assert.Single(result);
        var instr = result[0];
        Assert.Equal(OpCode.ClearCell, instr.Op);
        Assert.Equal(0, instr.Operand);
        Assert.Equal(0, instr.TokenPosition);
    }
}
