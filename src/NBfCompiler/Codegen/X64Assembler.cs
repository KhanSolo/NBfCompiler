/*
    It provides API for coding instructions x86 64

        An example of usage:

    assembler.Mov(Register.Rax, 10);
    assembler.Add(Register.Rax, 5);
    assembler.Cmp(Register.Rax, 15);
    assembler.Je(label);
    assembler.Label(label);
    assembler.Ret();

*/

// todo: implement
// REX-prefixes
// ModRM;
// SIB;
// Immediate operands;
// Relative jumps;
// Work with registers
// Work with memory
namespace NBfCompiler.Codegen;

public sealed class X64Assembler
{
    private readonly List<byte> result = new();

    // Register operations
    public void Mov(Register dst, Register src)
    {
        ValidateRegister(dst);
        ValidateRegister(src);
        // Алгоритм генерации:
        // 1. Определить, нужен ли REX.R для исходного регистра.
        // 2. Определить, нужен ли REX.B для регистра назначения.
        // 3. Сформировать REX с W = 1.
        // 4. Записать opcode 0x89.
        // 5. Сформировать ModRM:
        //    - MOD = 11;
        //    - REG = младшие 3 бита исходного регистра;
        //    - R/M = младшие 3 бита регистра назначения.

        // Opcode 0x89: MOV r/m64, r64 (src идет в поле REG, dst — в R/M)

        // Генерация REX
        EmitRex(w: true, r: IsExtended(src), x: false, b: IsExtended(dst));
        // Генерация opcode 0x89
        Emit(0x89);
        // Генерация ModRM
        EmitModRM(mod: 0b11, reg: Low3Bits(src), rm: Low3Bits(dst));
    }

    public void Mov(Register dst, ulong immediate)
    {
        ValidateRegister(dst);

    }

    // Memory → register
    public void Mov(Register dst, MemoryOperand src)
    {
        ValidateRegister(dst);

    }

    public void Mov(MemoryOperand dst, Register src)
    {
        ValidateRegister(src);

    }

    public void Add(Register dst, int immediate)
    {
        ValidateRegister(dst);

    }

    public void Sub(Register dst, int immediate)
    {
        ValidateRegister(dst);

    }

    public void Inc(Register register)
    {
        ValidateRegister(register);

    }

    public void Dec(Register register)
    {
        ValidateRegister(register);

    }

    // Memory operations
    public void AddByte(Register address, int immediate) { }
    public void SubByte(Register address, int immediate) { }

    public void CmpByte(Register address, int immediate) { }
    public void MovByte(Register address, int immediate) { }

    // Control flow

    public void Cmp(Register r, int op) { }

    // Function operations
    public void Call(Register register)
    {
        ValidateRegister(register);

    }

    public Label CreateLabel() => new();

    public void Bind(Label label)
    {
        // Устанавливаем текущую позицию метки
    }

    public void Ret() => Emit(0xc3);

    public void Jmp(Label label)
    {
        // Генерируем переход
        // Сохраняем позицию displacement для последующего исправления
    }

    public void Je(Label label) { }

    public void Jne(Label label) { }

    public byte[] ToArray() => [.. result];

    private void Emit(byte opcode) => result.Add(opcode);

    //--------------------------------------
    // REX занимает один байт, то есть 8 бит.
    // Бит:  7 6 5 4 3 2 1 0
    //       0 1 0 0 W R X B

    // Первые четыре бита всегда равны 0100
    // Оставшиеся четыре бита определяются параметрами:

    // Параметр    Значение
    // W           Использовать 64-битный операнд
    // R           Расширить поле REG в ModRM
    // X           Расширить поле INDEX в SIB
    // B           Расширить поле R/M в ModRM или BASE в SIB
    private void EmitRex(
        bool w,
        bool r,
        bool x,
        bool b)
    {
        // если все четыре параметра равны false, получится 0x40.
        // Обычно такой REX-префикс не нужен, поэтому в дальнейшем
        // стоит добавить проверку и не генерировать его без необходимости.
        if (!w && !r && !x && !b) return;

        byte rex = 0x40;

        if (w) rex |= 0x08;
        if (r) rex |= 0x04;
        if (x) rex |= 0x02;
        if (b) rex |= 0x01;

        Emit(rex);
    }

    //--------------------------------------
    // Структура ModRM
    // MOD     REG     R/M
    // 2 бита  3 бита  3 бита
    // Всего 8 бит (1 байт)
    private void EmitModRM(
        byte mod,
        byte reg,
        byte rm)
    {
        if (mod > 3) throw new ArgumentOutOfRangeException(nameof(mod));
        if (reg > 7) throw new ArgumentOutOfRangeException(nameof(reg));
        if (rm > 7) throw new ArgumentOutOfRangeException(nameof(rm));

        byte value = (byte)(
            (mod << 6) |
            (reg << 3) |
            rm
        );

        Emit(value);
    }

    //--------------------------------------
    // EmitSIB - формирование адреса памяти
    // SIB тоже занимает один байт.

    // Структура:
    // SIB (Scale-Index-Base)

    // SCALE   INDEX   BASE
    // 2 бита  3 бита  3 бита

    // Назначение полей:
    //     SCALE - множитель индексного регистра.
    //     INDEX - индексный регистр.
    //     BASE - базовый регистр.

    // SCALE имеет следующие значения:

    // Биты    Множитель
    // 00      1
    // 01      2
    // 10      4
    // 11      8
    private void EmitSIB(
        byte scale,
        byte index,
        byte bas)
    {
        byte value = (byte)(
            (scale << 6) |
            (index << 3) |
            bas
        );

        Emit(value);
    }

    /// <summary>
    /// Проверяет четвёртый бит номера регистра
    /// Он определяет, нужен ли REX.R или REX.B.
    /// </summary>
    private static bool IsExtended(Register reg) => ((byte)reg & 0x08) != 0;

    /// <summary>
    /// Oставляет младшие три бита для полей REG и R/M в ModRM
    /// </summary>
    private static byte Low3Bits(Register reg) => (byte)((byte)reg & 0x07);

    private static void ValidateRegister(Register reg)
    {
        if ((byte)reg > 15) throw new ArgumentOutOfRangeException(nameof(reg));
    }
}