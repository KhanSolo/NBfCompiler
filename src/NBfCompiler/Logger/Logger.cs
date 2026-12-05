using System.Diagnostics;
using System.Runtime.CompilerServices;

public static class Logger
{
    public static IDisposable Measure([CallerMemberName] string callerName = "")
    =>
        new Measurement(callerName);    

    private sealed class Measurement : IDisposable
    {
        private readonly string _methodName;
        private readonly Stopwatch _stopwatch;

        public Measurement(string methodName)
        {
            _methodName = methodName;
            Console.WriteLine($"Starting {_methodName}...");
            _stopwatch = Stopwatch.StartNew();
        }

        public void Dispose()
            =>
                Console.WriteLine($"{_methodName} completed in {_stopwatch.ElapsedMilliseconds} ms");        
    }}
