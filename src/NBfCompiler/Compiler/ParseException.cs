namespace NBfCompiler.Compiler;

public sealed class ParseException : Exception
{
    public int Position { get; }

    public ParseException(string message, int position)
        : base($"{message} Position: {position}.")
    =>
        Position = position;
}