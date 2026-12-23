using NBfCompiler.IR;
using NBfCompiler.Optimization;

namespace NBfCompiler.Tests.Optimization;

public sealed class DeadCodeEliminationTests
{
    readonly DeadCodeElimination _sut = new();

    [Theory]
    [InlineData(OpCode.Add)]
    [InlineData(OpCode.MovePointer)]
    public void DeadCodeEliminate(OpCode opCode)
    {
        var instructions = new List<Instruction>
        {
            new (opCode, 0, 0),
        };

        var result = _sut.Eliminate(instructions);

        Assert.Empty(result);
    }

    [Theory]
    [InlineData(OpCode.Add)]
    [InlineData(OpCode.MovePointer)]
    public void NoDeadCode(OpCode opCode)
    {
        var instructions = new List<Instruction>
        {
            new (opCode, 1, 0),
        };

        var result = _sut.Eliminate(instructions);

        Assert.Single(result);
        Assert.Equal(opCode, result[0].Op);
        Assert.Equal(1, result[0].Operand);
    }
}