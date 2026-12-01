public sealed class Parser
{
    private readonly IReadOnlyCollection<Token> _tokens;
    public Parser(IReadOnlyCollection<Token> tokens) => _tokens = tokens;    

    public IReadOnlyCollection<Instruction> Parse()
    {
        // todo
        return [];
    }
}