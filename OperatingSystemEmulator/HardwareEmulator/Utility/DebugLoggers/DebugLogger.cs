namespace HardwareEmulator.Utility.DebugLoggers;

public abstract class DebugLogger(Hardware hardware, ILogOutput logOutput)
{
    private readonly Hardware hardware = hardware;
    private readonly ILogOutput logOutput = logOutput;

    public abstract void Log(string message);

    protected virtual void Log(string source, string message)
        => logOutput.Log(
            new DebugLog(
                source,
                Header: $"PC: {hardware.CPU.Registers.PC:X4} | mtime: {hardware.MTime:X4}/{hardware.MTimeCmp:X4} | ",
                Message: $"{source}: {message}"));
}
