/*
Структура           Назначение

DOS Header          Заголовок MZ
DOS Stub            DOS-заглушка
PE Signature        Сигнатура PE
COFF Header         Информация о файле
Optional Header     PE32+ заголовок
Section Headers     Описание секций
.text               Машинный код
.rdata              Константы и данные
.idata              Таблица импорта
.data               Изменяемые данные

Для первого рабочего PE я бы сделал минимальную программу,
 которая просто завершает работу с кодом возврата 0.
После этого добавил бы вывод в консоль.

Для консольного ввода-вывода можно импортировать функции Windows API:

    GetStdHandle
    ReadFile
    WriteFile
    ExitProcess

Очень важно изучить Windows x64 Calling Convention:

    Первые четыре аргумента передаются через RCX, RDX, R8, R9.
    Вызывающая сторона резервирует 32 байта shadow space.
    Стек должен быть выровнен на 16 байт перед вызовом функции.
    Некоторые регистры являются non-volatile и должны сохраняться вызываемой функцией.

Ошибки в соглашении о вызовах могут приводить к трудноуловимым падениям программы.
*/

using System.Text;
using NBfCompiler.Loggers;

namespace NBfCompiler.PE;

// DOS Header (64 bytes, "MZ")
// DOS Stub (optional, ~64 bytes)
// "PE\0\0" signature
// COFF Header (20 bytes)
// Optional Header PE32+ (240 bytes)
// Section Headers (40 bytes each, N sections)
// Section data (aligned to FileAlignment)


// Key facts you need:

// e_lfanew at offset 0x3C = pointer to PE signature
// COFF Header: Machine 0x8664 (x64), NumberOfSections, TimeDateStamp, etc.
// Optional Header PE32+:
//     Magic 0x20B
//     AddressOfEntryPoint (RVA of your code)
//     ImageBase (e.g., 0x140000000)
//     SectionAlignment (0x1000), FileAlignment (0x200)
//     SizeOfImage, SizeOfHeaders
//     NumberOfRvaAndSizes = 16
//     Data directories: export, import, etc. (RVA+size pairs, 8 bytes each)
// Sections: at minimum .text (code). Add .idata for imports.

public sealed class PEWriter
{
    public void Write(string outputFileName, byte[] machineCode)
    {
        using var _ = Logger.Measure();

        const int fileAlignment = 0x200;
        const int sectionAlignment = 0x1000;
        const ulong imageBase = 0x140000000;
        //const int peHeaderOffset = 0x3C; old
        const int peHeaderOffset = 0x40;

        // Build .text content: pad machineCode to fileAlignment
        int textRawSize = Align(machineCode.Length, fileAlignment);
        int textVirtualSize = machineCode.Length;
        int textRva = sectionAlignment; // first section starts at 0x1000
        int headersSize = Align(peHeaderOffset + 4 + 20 + 240 + 40, fileAlignment); // 1 section
        int entryPointRva = textRva;

        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);

        // --- DOS Header (0x40 bytes total from 0) ---
        bw.Write((ushort)0x5A4D);            // MZ
        bw.Write(new byte[0x3A]);            // padding
        bw.Write((uint)peHeaderOffset);      // e_lfanew at 0x3C

        // --- PE signature ---
        bw.Write(0x00004550);                // "PE\0\0"

        // --- COFF Header ---
        bw.Write((ushort)0x8664);            // Machine: x64
        bw.Write((ushort)1);                 // NumberOfSections
        bw.Write((uint)0);                   // TimeDateStamp
        bw.Write((uint)0);                   // PointerToSymbolTable
        bw.Write((uint)0);                   // NumberOfSymbols
        bw.Write((ushort)240);               // SizeOfOptionalHeader
        bw.Write((ushort)0x0022);            // Characteristics: exe, large addr aware

        // --- Optional Header PE32+ ---
        bw.Write((ushort)0x20B);                // Magic
        bw.Write((byte)0); bw.Write((byte)0);   // linker versions
        bw.Write((uint)textRawSize);            // SizeOfCode
        bw.Write((uint)0); bw.Write((uint)0);   // init/uninit data
        bw.Write((uint)entryPointRva);          // AddressOfEntryPoint
        bw.Write((uint)textRva);                // BaseOfCode
        bw.Write((ulong)imageBase);             // ImageBase
        bw.Write((uint)sectionAlignment);       // SectionAlignment
        bw.Write((uint)fileAlignment);          // FileAlignment
        bw.Write((ushort)6); bw.Write((ushort)0); // OS version
        bw.Write((ushort)0); bw.Write((ushort)0); // image version
        bw.Write((ushort)6); bw.Write((ushort)0); // subsystem version
        bw.Write((uint)0);                      // Win32VersionValue

        //bw.Write((uint)Align(headersSize + textRawSize, sectionAlignment)); // SizeOfImage
        uint sizeOfImage = (uint)(textRva + Align(textVirtualSize, sectionAlignment));
        bw.Write(sizeOfImage); // SizeOfImage

        bw.Write((uint)headersSize);         // SizeOfHeaders
        bw.Write((uint)0);                   // CheckSum
        bw.Write((ushort)3);                 // Subsystem: console
        bw.Write((ushort)0);                 // DllCharacteristics
        bw.Write((ulong)0x100000); bw.Write((ulong)0x1000); // stack reserve/commit
        bw.Write((ulong)0x100000); bw.Write((ulong)0x1000); // heap reserve/commit
        bw.Write((uint)0);                   // LoaderFlags
        bw.Write((uint)16);                  // NumberOfRvaAndSizes
        // 16 data directories × 8 bytes = 128 bytes — all zero for now
        bw.Write(new byte[128]);

        // --- Section header ---
        WriteSectionHeader(bw, ".text",
            virtualSize: textVirtualSize,
            virtualAddress: textRva,
            rawSize: textRawSize,
            rawPointer: headersSize,
            characteristics: 0x60000020); // CODE | EXECUTE | READ

        // --- Pad to headersSize ---
        while (ms.Position < headersSize) bw.Write((byte)0);

        // --- .text raw data ---
        bw.Write(machineCode);
        while (ms.Position < headersSize + textRawSize) bw.Write((byte)0);

        File.WriteAllBytes(outputFileName, ms.ToArray());
    }

    // aligns v by edge of a
    private static int Align(int v, int a) => (v + a - 1) / a * a;

    private static void WriteSectionHeader(BinaryWriter bw,
        string name,
        int virtualSize,
        int virtualAddress,
        int rawSize,
        int rawPointer,
        uint characteristics)
    {
        var nameBytes = new byte[8];
        Encoding.ASCII.GetBytes(name, nameBytes);
        bw.Write(nameBytes);
        bw.Write((uint)virtualSize);
        bw.Write((uint)virtualAddress);
        bw.Write((uint)rawSize);
        bw.Write((uint)rawPointer);
        bw.Write((uint)0); // reloc ptr
        bw.Write((uint)0); // line ptr
        bw.Write((ushort)0); bw.Write((ushort)0); // reloc/line count
        bw.Write(characteristics);
    }
}