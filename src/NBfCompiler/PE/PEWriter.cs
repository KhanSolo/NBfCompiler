using System.Text;
using NBfCompiler.Loggers;

namespace NBfCompiler.PE;

public sealed class PEWriter
{
    private static readonly string[] Kernel32Functions =
    [
        "GetStdHandle",
        "ReadFile",
        "WriteFile",
        "ExitProcess"
    ];

    /// <summary>
    /// Генерирует PE32+ файл и возвращает RVA-адреса слотов IAT для вызова через call [rip + disp32]
    /// </summary>
    public Dictionary<string, int> Write(string outputFileName, byte[] machineCode)
    {
        using var _ = Logger.Measure();

        const int fileAlignment = 0x200;
        const int sectionAlignment = 0x1000;
        const ulong imageBase = 0x140000000;
        const int peHeaderOffset = 0x40; // Исправлено 0x40

        // 1. Расчет размеров и RVA для .text
        int textVirtualSize = machineCode.Length;
        int textRawSize = Align(textVirtualSize, fileAlignment);
        int textRva = sectionAlignment; // 0x1000

        // 2. Расчет RVA и сборка бинарного содержимого .idata
        int idataRva = textRva + Align(textVirtualSize, sectionAlignment);
        byte[] idataBytes = BuildIdataSection(idataRva, out var iatRvas, out int idtRva, out int idtSize, out int iatRva, out int iatSize);

        int idataVirtualSize = idataBytes.Length;
        int idataRawSize = Align(idataVirtualSize, fileAlignment);

        // 3. Расчет размеров заголовков (теперь 2 секции: 2 * 40 байт)
        int headersSize = Align(peHeaderOffset + 4 + 20 + 240 + (2 * 40), fileAlignment);
        int textRawPointer = headersSize;
        int idataRawPointer = textRawPointer + textRawSize;

        // Общий размер образа в виртуальной памяти
        uint sizeOfImage = (uint)(idataRva + Align(idataVirtualSize, sectionAlignment));

        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);

        // --- DOS Header ---
        bw.Write((ushort)0x5A4D);            // MZ
        var dosHdr = new byte[0x3A];

        bw.Write(dosHdr);                   // padding до 0x3C
        bw.Write((uint)peHeaderOffset);      // e_lfanew = 0x40

        // --- PE Signature ---
        bw.Write(0x00004550);                // "PE\0\0"

        // --- COFF Header ---
        bw.Write((ushort)0x8664);            // Machine: x64
        bw.Write((ushort)0x02);              // NumberOfSections: 2 (.text и .idata)
        bw.Write((uint)0x6684a290);          // TimeDateStamp
        bw.Write((uint)0);                   // PointerToSymbolTable
        bw.Write((uint)0);                   // NumberOfSymbols
        bw.Write((ushort)240);               // SizeOfOptionalHeader
        bw.Write((ushort)0x0022);            // Characteristics: EXECUTABLE_IMAGE | LARGE_ADDRESS_AWARE

        // --- Optional Header PE32+ ---
        bw.Write((ushort)0x20B);             // Magic: PE32+
        bw.Write((byte)0); bw.Write((byte)0);
        bw.Write((uint)textRawSize);         // SizeOfCode
        bw.Write((uint)idataRawSize);        // SizeOfInitializedData
        bw.Write((uint)0);                   // SizeOfUninitializedData
        bw.Write((uint)textRva);             // AddressOfEntryPoint
        bw.Write((uint)textRva);             // BaseOfCode
        bw.Write((ulong)imageBase);          // ImageBase
        bw.Write((uint)sectionAlignment);    // SectionAlignment
        bw.Write((uint)fileAlignment);       // FileAlignment
        bw.Write((ushort)6); bw.Write((ushort)0); // OS version
        bw.Write((ushort)0); bw.Write((ushort)0); // Image version
        bw.Write((ushort)6); bw.Write((ushort)0); // Subsystem version
        bw.Write((uint)0);                   // Win32VersionValue
        bw.Write(sizeOfImage);               // SizeOfImage
        bw.Write((uint)headersSize);         // SizeOfHeaders
        bw.Write((uint)0);                   // CheckSum
        bw.Write((ushort)3);                 // Subsystem: Windows CUI (Console)
        bw.Write((ushort)0);                 // DllCharacteristics
        bw.Write((ulong)0x100000); bw.Write((ulong)0x1000); // Stack reserve/commit
        bw.Write((ulong)0x100000); bw.Write((ulong)0x1000); // Heap reserve/commit
        bw.Write((uint)0);                   // LoaderFlags
        bw.Write((uint)16);                  // NumberOfRvaAndSizes

        // --- Data Directories (16 штук по 8 байт) ---
        for (int i = 0; i < 16; i++)
        {
            if (i == 1) // [1] Import Directory (IDT)
            {
                bw.Write((uint)idtRva);
                bw.Write((uint)idtSize);
            }
            else if (i == 12) // [12] Import Address Table (IAT)
            {
                bw.Write((uint)iatRva);
                bw.Write((uint)iatSize);
            }
            else
            {
                bw.Write((ulong)0);
            }
        }

        // --- Section Headers ---
        WriteSectionHeader(bw, ".text",
            virtualSize: textVirtualSize,
            virtualAddress: textRva,
            rawSize: textRawSize,
            rawPointer: textRawPointer,
            characteristics: 0x60000020); // CNT_CODE | MEM_EXECUTE | MEM_READ

        // Для .idata ставим MEM_WRITE (0xC0000040), так как загрузчик перезаписывает IAT при старте
        WriteSectionHeader(bw, ".idata",
            virtualSize: idataVirtualSize,
            virtualAddress: idataRva,
            rawSize: idataRawSize,
            rawPointer: idataRawPointer,
            characteristics: 0xC0000040); // CNT_INITIALIZED_DATA | MEM_READ | MEM_WRITE

        // Выравнивание заголовков до headersSize
        while (ms.Position < headersSize) bw.Write((byte)0);

        // --- Тело секции .text ---
        bw.Write(machineCode);
        while (ms.Position < textRawPointer + textRawSize) bw.Write((byte)0);

        // --- Тело секции .idata ---
        bw.Write(idataBytes);
        while (ms.Position < idataRawPointer + idataRawSize) bw.Write((byte)0);

        File.WriteAllBytes(outputFileName, ms.ToArray());
        return iatRvas;
    }

    private static byte[] BuildIdataSection(
        int sectionRva,
        out Dictionary<string, int> functionIatRvas,
        out int idtRva,
        out int idtSize,
        out int iatRva,
        out int iatSize)
    {
        functionIatRvas = new Dictionary<string, int>();
        int funcCount = Kernel32Functions.Length;

        // Рассчитываем смещения внутри секции .idata:
        // 1. Import Directory Table: 2 записи по 20 байт (1 для kernel32.dll + 1 нулевая-терминатор)
        int idtOffset = 0;
        idtSize = 2 * 20;
        idtRva = sectionRva + idtOffset;

        // 2. Import Lookup Table (ILT): (funcCount + 1) записей по 8 байт (QWORD)
        int iltOffset = idtOffset + idtSize;
        int tableByteSize = (funcCount + 1) * 8;

        // 3. Import Address Table (IAT): (funcCount + 1) записей по 8 байт (QWORD)
        int iatOffset = iltOffset + tableByteSize;
        iatRva = sectionRva + iatOffset;
        iatSize = tableByteSize;

        // 4. Имя DLL ("kernel32.dll\0")
        int dllNameOffset = iatOffset + tableByteSize;
        byte[] dllNameBytes = Encoding.ASCII.GetBytes("kernel32.dll\0");

        // 5. Hint/Name Table (выравниваем каждую запись по 2 байта согласно спецификации PE)
        int currentHintNameOffset = Align(dllNameOffset + dllNameBytes.Length, 2);
        var hintNameRvas = new int[funcCount];
        var hintNameChunks = new List<byte[]>();

        for (int i = 0; i < funcCount; i++)
        {
            hintNameRvas[i] = sectionRva + currentHintNameOffset;

            byte[] nameBytes = Encoding.ASCII.GetBytes(Kernel32Functions[i] + "\0");
            int chunkLength = Align(2 + nameBytes.Length, 2); // 2 байта Hint + имя + выравнивание до четного
            byte[] chunk = new byte[chunkLength];
            // Первые 2 байта (Hint) оставляем 0x0000
            Array.Copy(nameBytes, 0, chunk, 2, nameBytes.Length);

            hintNameChunks.Add(chunk);
            currentHintNameOffset += chunkLength;
        }

        // Записываем всё в буфер
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);

        // Запись 1: IDT для kernel32.dll
        bw.Write((uint)(sectionRva + iltOffset));      // OriginalFirstThunk (RVA на ILT)
        bw.Write((uint)0);                             // TimeDateStamp
        bw.Write((uint)0);                             // ForwarderChain
        bw.Write((uint)(sectionRva + dllNameOffset));  // Name RVA ("kernel32.dll")
        bw.Write((uint)iatRva);                        // FirstThunk (RVA на IAT)

        // Запись 2: Пустой IDT-терминатор (20 нулевых байт)
        bw.Write(new byte[20]);

        // ILT (копия RVA на Hint/Name + 8 нулевых байт в конце)
        for (int i = 0; i < funcCount; i++) bw.Write((ulong)hintNameRvas[i]);
        bw.Write((ulong)0);

        // IAT (до загрузки идентичен ILT + 8 нулевых байт в конце)
        for (int i = 0; i < funcCount; i++)
        {
            int slotRva = sectionRva + iatOffset + (i * 8);
            functionIatRvas[Kernel32Functions[i]] = slotRva;
            bw.Write((ulong)hintNameRvas[i]);
        }
        bw.Write((ulong)0);

        // Строка "kernel32.dll\0" + выравнивание до начала Hint/Name
        bw.Write(dllNameBytes);
        while (ms.Position < Align(dllNameOffset + dllNameBytes.Length, 2)) bw.Write((byte)0);

        // Сами структуры Hint/Name
        foreach (var chunk in hintNameChunks) bw.Write(chunk);

        return ms.ToArray();
    }

    private static int Align(int v, int a) => (v + a - 1) / a * a;

    private static void WriteSectionHeader(BinaryWriter bw, string name, int virtualSize, int virtualAddress, int rawSize, int rawPointer, uint characteristics)
    {
        var nameBytes = new byte[8];
        Encoding.ASCII.GetBytes(name, nameBytes);
        bw.Write(nameBytes);
        bw.Write((uint)virtualSize);
        bw.Write((uint)virtualAddress);
        bw.Write((uint)rawSize);
        bw.Write((uint)rawPointer);
        bw.Write((uint)0);
        bw.Write((uint)0);
        bw.Write((ushort)0); bw.Write((ushort)0);
        bw.Write(characteristics);
    }
}