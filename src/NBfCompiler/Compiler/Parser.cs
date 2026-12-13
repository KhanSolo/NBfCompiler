using NBfCompiler.IR;
using NBfCompiler.Loggers;

namespace NBfCompiler.Compiler;

public sealed class Parser
{
    private readonly IReadOnlyCollection<Token> _tokens;
    public Parser(IReadOnlyCollection<Token> tokens) => _tokens = tokens;    

    public List<Instruction> Parse()
    {
        using var _ = Logger.Measure();
        
        var result = new List<Instruction>();
        var loopStack = new Stack<int>(); // index for binding start and end

        foreach(var token in _tokens)
        {
            var pos = token.Position;
            switch (token.Type)
            {
                case TokenType.MoveRight:
                result.Add(new(OpCode.MovePointer, 1, pos));
                break;

                case TokenType.MoveLeft:
                result.Add(new(OpCode.MovePointer, -1, pos));
                break;

                case TokenType.Increment:
                result.Add(new(OpCode.Add, 1, pos));
                break;

                case TokenType.Decrement:
                result.Add(new(OpCode.Add, -1, pos));
                break;

                case TokenType.Output:
                result.Add(new(OpCode.Output, 0, pos));
                break;

                case TokenType.Input:
                result.Add(new(OpCode.Input, 0, pos));
                break;

                case TokenType.LoopStart:
                loopStack.Push(result.Count);
                result.Add(new(OpCode.LoopStart, 0, pos));
                break;

                case TokenType.LoopEnd:
                if(loopStack.Count is 0) throw new ParseException("Have not found [ before ]", pos);
                var start = loopStack.Pop();
                var end = result.Count;
                result[start] = result[start] with
                {
                    JumpTarget = end, // index in an output list of operators
                };
                result.Add(new(OpCode.LoopEnd, 0, pos, start));
                break;
            }
        }

        if (loopStack.Count > 0)
        {
            var index = loopStack.Peek();
            var token = result[index];
            throw new ParseException("Unclosed [ has been found", token.TokenPosition);
        }

        return result;
    }
}