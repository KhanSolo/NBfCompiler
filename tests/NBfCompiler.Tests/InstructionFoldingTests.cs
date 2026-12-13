using NBfCompiler.Compiler;
using NBfCompiler.IR;
using NBfCompiler.Optimization;
using Xunit;

namespace NBfCompiler.Tests;

public sealed class InstructionFoldingTests
{
    [Fact]
    public void FoldingAddSum_Success()
    {
        var instructions = new List<Instruction>
        {
            new(OpCode.Add, 1, 1, null),
            new(OpCode.Add, 1, 2, null),
            new(OpCode.Add, 1, 3, null),
            new(OpCode.Add, 1, 4, null),
            new(OpCode.Add, 1, 5, null),
        };

        var folder = new InstructionFolding();
        var result = folder.Optimize(instructions);

        Assert.Single(result);
        AssertInstruction(result[0], OpCode.Add, 5, 1);
    }

    [Fact]
    public void FoldingAddSub_Success()
    {
        var instructions = new List<Instruction>
        {
            new(OpCode.Add, 1, 1, null),
            new(OpCode.Add, -1, 2, null),
            new(OpCode.Add, 1, 3, null),
            new(OpCode.Add, -1, 4, null),
            new(OpCode.Add, 1, 5, null),
        };

        var folder = new InstructionFolding();
        var result = folder.Optimize(instructions);

        Assert.Single(result);
        AssertInstruction(result[0], OpCode.Add, 1, 1);
    }

    [Fact]
    public void FoldingAddSub_WithLoops_Success()
    {
        var instructions = new List<Instruction>
        {
            new(OpCode.Add, 1, 1, null),
            new(OpCode.Add, -1, 2, null),
            new(OpCode.Add, 1, 3, null),
            new(OpCode.Add, -1, 4, null),
            new(OpCode.Add, 1, 5, null),
            new(OpCode.LoopStart, 0, 6, 6),
            new(OpCode.LoopEnd, 0, 7, 5),
        };

        var folder = new InstructionFolding();
        var result = folder.Optimize(instructions);

        Assert.Equal(3, result.Count);

        AssertInstruction(result[0], OpCode.Add, 1, 1);
        AssertInstruction(result[1], OpCode.LoopStart, 0, 6, 6);
        AssertInstruction(result[2], OpCode.LoopEnd, 0, 7, 5);
    }

    [Fact]
    public void FoldingAddSum_WithProperMoving_Success()
    {
        var instructions = new List<Instruction>
        {
            new(OpCode.Add, 1, 2, null),
            new(OpCode.Add, 1, 3, null),
            new(OpCode.Add, 1, 4, null),
            new(OpCode.Add, 1, 5, null),
            new(OpCode.Add, 1, 6, null),
            new(OpCode.Add, 1, 8, null),
            new(OpCode.Add, 1, 9, null),
            new(OpCode.Add, 1, 10, null),
            new(OpCode.Add, 1, 11, null),
            new(OpCode.Add, 1, 12, null),
            new(OpCode.LoopStart, 0, 61, 41),
            new(OpCode.MovePointer, 1, 141, null),
            new(OpCode.Add, 1, 143, null),
            new(OpCode.Add, 1, 144, null),
            new(OpCode.Add, 1, 145, null),
            new(OpCode.Add, 1, 146, null),
            new(OpCode.Add, 1, 147, null),
            new(OpCode.Add, 1, 149, null),
            new(OpCode.Add, 1, 150, null),
            new(OpCode.MovePointer, 1, 187, null),
        };

        var folder = new InstructionFolding();
        var result = folder.Optimize(instructions);

        Assert.Equal(5, result.Count);

        AssertInstruction(result[0], OpCode.Add, 10, 2);
        AssertInstruction(result[1], OpCode.LoopStart, 0, 61, 41);
        AssertInstruction(result[2], OpCode.MovePointer, 1, 141);
        AssertInstruction(result[3], OpCode.Add, 7, 143);
        AssertInstruction(result[4], OpCode.MovePointer, 1, 187);
    }


    private void AssertInstruction(Instruction actual, OpCode opCode, int operand, int tokenPos, int? jumpTarget = null)
    {
        Assert.Equal(opCode, actual.Op);
        Assert.Equal(operand, actual.Operand);
        Assert.Equal(tokenPos, actual.TokenPosition);
        Assert.Equal(jumpTarget, actual.JumpTarget);
    }
}