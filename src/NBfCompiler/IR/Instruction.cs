public readonly record struct Instruction(
    OpCode Op,
    int Operand,
    int TokenPosition,
    int? JumpTarget = null
);