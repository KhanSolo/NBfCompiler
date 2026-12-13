using NBfCompiler.Loggers;

namespace NBfCompiler.Compiler;

public enum TokenType
{
    MoveRight,
    MoveLeft,

    Increment,
    Decrement,

    Output,
    Input,

    LoopStart,
    LoopEnd
}

public readonly record struct Token(
    TokenType Type,
    int Position        // position in the source, can also be used for errors
);


public sealed class Lexer
{
    private readonly string _source;

    public Lexer(string source) => _source = source;    

    public List<Token> Tokenize()
    {
        using var _ = Logger.Measure();

        var tokens = new List<Token>();
        for (int i = 0; i < _source.Length; i++)
        {
            TokenType? type = _source[i] switch // parse by a single char
            {
                '>' => TokenType.MoveRight,
                '<' => TokenType.MoveLeft,
                '+' => TokenType.Increment,
                '-' => TokenType.Decrement,
                '.' => TokenType.Output,
                ',' => TokenType.Input,
                '[' => TokenType.LoopStart,
                ']' => TokenType.LoopEnd,
                _ => null
            };

            if (type.HasValue) tokens.Add(new Token(type.Value, i));            
        }

        return tokens;
    }
}
