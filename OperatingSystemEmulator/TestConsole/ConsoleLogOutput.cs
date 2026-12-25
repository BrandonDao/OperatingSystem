using HardwareEmulator.Utility.DebugLoggers;

namespace TestConsole;

/// <summary>
/// Prints every log line as it happens.
/// </summary>
internal class ConsoleLogOutput : ILogOutput
{
    public void Log(DebugLog log)
    {
        Console.Write(log.Header);

        Console.ForegroundColor = GetColor(log.Source);
        Console.WriteLine(log.Message);
        Console.ForegroundColor = ConsoleColor.White;
    }

    public static ConsoleColor GetColor(string source) => source switch
    {
        "CPU" => ConsoleColor.Yellow,
        "Hardware" => ConsoleColor.Green,
        "OS" => ConsoleColor.Cyan,
        "Scheduler" => ConsoleColor.Blue,
        _ => ConsoleColor.White,
    };
}
