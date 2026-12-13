// storing a position inside a reference type
// so we can use one Label in several places

namespace NBfCompiler.Codegen;

public sealed class Label
{
    public int? Position {get;set;}
}