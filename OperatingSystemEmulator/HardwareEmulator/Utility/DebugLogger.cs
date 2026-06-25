namespace HardwareEmulator.Utility;

public class DebugLogger(Hardware hardware, ILogOutput logOutput)
{
    private readonly Hardware hardware = hardware;
    private readonly ILogOutput logOutput = logOutput;

    public void Log(string message)
    => logOutput.Log($"PC: {hardware.CPU.Registers.PC:X4} | mtime: {hardware.MTime:X4}/{hardware.MTimeCmp:X4}  | {message}");
}
