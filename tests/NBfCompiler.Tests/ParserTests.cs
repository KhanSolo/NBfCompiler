using NBfCompiler.Compiler;
using NBfCompiler.IR;
using Xunit;

namespace NBfCompiler.Tests;

public sealed class ParserTests
{
    private static IReadOnlyCollection<Instruction> Parse(string source)
    {
        var tokens = new Lexer(source).Tokenize();
        return new Parser(tokens).Parse();
    }

    [Fact]
    public void Parse_AllCommands_ReturnsExpectedInstructions()
    {
        const string source = "><+-.,[]";

        var instructions = Parse(source).ToArray();

        Instruction[] expected =
        [
            new(OpCode.MovePointer,  1, 0),
            new(OpCode.MovePointer, -1, 1),
            new(OpCode.Add,          1, 2),
            new(OpCode.Add,         -1, 3),
            new(OpCode.Output,       0, 4),
            new(OpCode.Input,        0, 5),
            new(OpCode.LoopStart,    0, 6, 7), // start refers to end
            new(OpCode.LoopEnd,      0, 7, 6), // end refers to start
        ];

        Assert.Equal(expected, instructions);
    }
    
    [Fact]
    public void Parse_AllCommandsWithComments_ReturnsExpectedInstructions()
    {
        const string source = "test><+-.,[internal]";

        var instructions = Parse(source).ToArray();

        Instruction[] expected =
        [
            new(OpCode.MovePointer,  1, 4),
            new(OpCode.MovePointer, -1, 5),
            new(OpCode.Add,          1, 6),
            new(OpCode.Add,         -1, 7),
            new(OpCode.Output,       0, 8),
            new(OpCode.Input,        0, 9),
            new(OpCode.LoopStart,    0, 10, 7), // start refers to end
            new(OpCode.LoopEnd,      0, 19, 6), // end refers to start
        ];

        Assert.Equal(expected, instructions);
    }

    [Fact]
    public void Parse_EmptySource_ReturnsEmptyCollection()
    {
        var instructions = Parse("");

        Assert.Empty(instructions);
    }

    [Fact]
    public void Parse_IgnoresNonBrainfuckCharacters()
    {
        const string source = "hello + world > test";

        var instructions = Parse(source).ToArray();

        Assert.Collection(
            instructions,
            instruction =>
            {
                Assert.Equal(OpCode.Add, instruction.Op);
                Assert.Equal(1, instruction.Operand);
            },
            instruction =>
            {
                Assert.Equal(OpCode.MovePointer, instruction.Op);
                Assert.Equal(1, instruction.Operand);
            });
    }

    [Fact]
    public void Parse_NestedLoops_AcceptsProgram()
    {
        const string source = "[[++]]";

        var instructions = Parse(source).ToArray();

        Assert.Equal(
            [
                OpCode.LoopStart,
                OpCode.LoopStart,
                OpCode.Add,
                OpCode.Add,
                OpCode.LoopEnd,
                OpCode.LoopEnd
            ],
            instructions.Select(i => i.Op));
    }

    [Fact]
    public void Parse_UnmatchedClosingBracket_ThrowsException()
    {
        const string source = "++]";

        var exception = Assert.Throws<ParseException>(() => Parse(source));

        Assert.Equal(2, exception.Position);
    }

    [Fact]
    public void Parse_UnmatchedOpeningBracket_ThrowsException()
    {
        const string source = "++[";

        var exception = Assert.Throws<ParseException>(() => Parse(source));

        Assert.Equal(2, exception.Position);
    }

    [Fact]
    public void Parse_NestedUnclosedLoops_ReportsLastUnclosedOpeningBracket()
    {
        const string source = "[[++";

        var exception = Assert.Throws<ParseException>(() => Parse(source));

        Assert.Equal(1, exception.Position);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[+]")]
    [InlineData("[[+]-]")]
    [InlineData("++[>++[<+>-]<-]")]
    public void Parse_ValidLoops_DoesNotThrow(string source)
    {
        var exception = Record.Exception(() => Parse(source));
        Assert.Null(exception);
    }

    [Theory]
    [InlineData("]")]
    [InlineData("[")]
    [InlineData("[[")]
    [InlineData("[]]")]
    [InlineData("[[]")]
    public void Parse_InvalidLoops_ThrowsParseException(string source)
    {
        Assert.Throws<ParseException>(() => Parse(source));
    }

    [Fact]
    public void Parse_PreservesOriginalTokenPositions()
    {
        const string source = "abc + xyz >";

        var instructions = Parse(source).ToArray();

        Assert.Equal(
            [4, 10],
            instructions.Select(i => i.TokenPosition));
    }

    [Fact]
    public void Parse_SimpleLoop_CreatesMatchingJumpTargets()
    {
        var instructions = Parse("[+]").ToArray();

        Assert.Equal(2, instructions[0].JumpTarget);
        Assert.Equal(0, instructions[2].JumpTarget);
    }

    [Fact]
    public void Parse_NestedLoops_CreatesCorrectJumpTargets()
    {
        var instructions = Parse("[[+]]").ToArray();

        Assert.Equal(4, instructions[0].JumpTarget);
        Assert.Equal(3, instructions[1].JumpTarget);

        Assert.Equal(1, instructions[3].JumpTarget);
        Assert.Equal(0, instructions[4].JumpTarget);
    }

    [Fact]
    public void Parse_SequentialLoops_CreatesIndependentTargets()
    {
        var instructions = Parse("[][+]").ToArray();

        Assert.Equal(1, instructions[0].JumpTarget);
        Assert.Equal(0, instructions[1].JumpTarget);

        Assert.Equal(4, instructions[2].JumpTarget);
        Assert.Equal(2, instructions[4].JumpTarget);
    }

}
