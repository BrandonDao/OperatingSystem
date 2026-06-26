namespace HardwareEmulator.Utility.DebugLoggers;

public class HardwareDebugLogger(Hardware hardware, ILogOutput logOutput) : DebugLogger(hardware, logOutput)
{
    public override void Log(string message) => base.Log("Hardware", message);
}
