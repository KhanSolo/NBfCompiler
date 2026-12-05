public sealed class Parser
{
    private readonly IReadOnlyCollection<Token> _tokens;
    public Parser(IReadOnlyCollection<Token> tokens) => _tokens = tokens;    

    public IReadOnlyCollection<Instruction> Parse()
    {
        using var _ = Logger.Measure();
        
        var result = new List<Instruction>();
        var stack = new Stack<Token>();

        foreach(var token in _tokens)
        {
            var p = token.Position;
            switch (token.Type)
            {
                case TokenType.MoveRight:
                result.Add(new(OpCode.MovePointer, 1, p));
                break;

                case TokenType.MoveLeft:
                result.Add(new(OpCode.MovePointer, -1, p));
                break;

                case TokenType.Increment:
                result.Add(new(OpCode.Add, 1, p));
                break;

                case TokenType.Decrement:
                result.Add(new(OpCode.Add, -1, p));
                break;

                case TokenType.Output:
                result.Add(new(OpCode.Output, 0, p));
                break;

                case TokenType.Input:
                result.Add(new(OpCode.Input, 0, p));
                break;

                case TokenType.LoopStart:
                stack.Push(token);
                result.Add(new(OpCode.LoopStart, 0, p));
                break;

                case TokenType.LoopEnd:
                if(stack.Count is 0) throw new ParseException("Have not found [ before ]", p);
                stack.Pop();
                result.Add(new(OpCode.LoopEnd, 0, p));
                break;
            }
        }

        if (stack.Count > 0)
        {
            var token = stack.Peek();
            throw new ParseException("Unclosed [ has been found", token.Position);
        }

        return result;
    }
}