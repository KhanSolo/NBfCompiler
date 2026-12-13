using NBfCompiler.Compiler;
using NBfCompiler.IR;
using Xunit;

namespace NBfCompiler.Tests;

public sealed class LexerTests
{
    [Fact]
    public void Tokenize_AllCommands_ReturnsExpectedTokens()
    {
        const string source = "><+-.,[]";

        var tokens = new Lexer(source).Tokenize();

        TokenType[] expected =
        [
            TokenType.MoveRight,
            TokenType.MoveLeft,
            TokenType.Increment,
            TokenType.Decrement,
            TokenType.Output,
            TokenType.Input,
            TokenType.LoopStart,
            TokenType.LoopEnd
        ];

        Assert.Equal(expected, tokens.Select(t => t.Type));
    }

    [Fact]
    public void Tokenize_StoresCorrectPositions()
    {
        const string source = "+>-[<]";

        var tokens = new Lexer(source).Tokenize();

        int[] expectedPositions = [0, 1, 2, 3, 4, 5];

        Assert.Equal(
            expectedPositions,
            tokens.Select(t => t.Position));
    }

    [Fact]
    public void Tokenize_IgnoresUnknownCharacters()
    {
        const string source = "hello + world! > test";

        var tokens = new Lexer(source).Tokenize();

        Assert.Equal(
            [TokenType.Increment, TokenType.MoveRight],
            tokens.Select(t => t.Type));
    }

    [Fact]
    public void Tokenize_EmptySource_ReturnsEmptyCollection()
    {
        var tokens = new Lexer("").Tokenize();

        Assert.Empty(tokens);
    }

    [Fact]
    public void Tokenize_OnlyComments_ReturnsEmptyCollection()
    {
        const string source = "Hello World! 123 abc";

        var tokens = new Lexer(source).Tokenize();

        Assert.Empty(tokens);
    }

    [Fact]
    public void Tokenize_PreservesPositionsAfterIgnoredCharacters()
    {
        const string source = "abc+xyz>";

        var tokens = new Lexer(source).Tokenize();

        Assert.Collection(
            tokens,
            token =>
            {
                Assert.Equal(TokenType.Increment, token.Type);
                Assert.Equal(3, token.Position);
            },
            token =>
            {
                Assert.Equal(TokenType.MoveRight, token.Type);
                Assert.Equal(7, token.Position);
            });
    }

    [Theory]
    [InlineData(">")]
    [InlineData("<")]
    [InlineData("+")]
    [InlineData("-")]
    [InlineData(".")]
    [InlineData(",")]
    [InlineData("[")]
    [InlineData("]")]
    public void Tokenize_SingleCommand_ReturnsOneToken(string source)
    {
        var tokens = new Lexer(source).Tokenize();

        Assert.Single(tokens);
    }
}
