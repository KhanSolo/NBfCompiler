namespace NBfCompiler.IR;

public readonly record struct Instruction(
    /// <summary>
    /// Opcode of an operator
    /// </summary>
    OpCode Op,

    /// <summary>
    /// Operand for the operator (if exists)
    /// </summary>
    int Operand,

    /// <summary>
    /// Position of a token in a source file
    /// </summary>
    int TokenPosition,

    /// <summary>
    /// Index in array for loop operators
    /// </summary>
    int? JumpTarget = null
);