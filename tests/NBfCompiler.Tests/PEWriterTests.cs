using System.Reflection.PortableExecutable;
using NBfCompiler.PE;

namespace NBfCompiler.Tests;

public sealed class PEWriterTests
{
    readonly PEWriter _writer = new();

    [Fact]
    public void TestOpenReadPEHeaders()
    {
        const string outputFileName = "output.exe";
        _writer.Write(outputFileName, new byte[] { 0xc3 }); // RET

        using var fs = File.OpenRead(outputFileName);
        using var peReader = new PEReader(fs);

        // Если заголовки кривые, здесь сразу вылетит BadImageFormatException с описанием причины
        var headers = peReader.PEHeaders;
        Console.WriteLine($"EntryPoint: 0x{headers.PEHeader!.AddressOfEntryPoint:X}");
    }
}
