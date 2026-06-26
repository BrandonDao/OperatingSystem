namespace HardwareEmulator.Utility.DebugLoggers;

public class CPUDebugLogger(Hardware hardware, ILogOutput logOutput) : DebugLogger(hardware, logOutput)
{
    public override void Log(string message) => base.Log("CPU", message);
}
