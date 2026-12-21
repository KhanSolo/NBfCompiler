namespace NBfCompiler.IR;

public enum OpCode
{
    Nop = 0,
    // >         Increase pointer
    // <         Decrease pointer
    MovePointer,

    // +         Increase value in a cell
    // -         Decrease value in a cell
    Add,

    // .         Output a char
    Output,

    // ,         Read a char
    Input,

    // [         Loop start
    LoopStart,

    // ]         Loop end
    LoopEnd,

    // MovByte(R12, 0)
    // "mov byte [r12], 0"
    ClearCell,
}
