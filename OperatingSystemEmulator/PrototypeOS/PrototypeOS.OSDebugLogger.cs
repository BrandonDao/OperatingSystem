using HardwareEmulator;
using HardwareEmulator.Utility.DebugLoggers;

namespace PrototypeOS;

public partial class OperatingSystem
{
    private class OSDebugLogger(Hardware hardware, ILogOutput logOutput) : DebugLogger(hardware, logOutput)
    {
        public override void Log(string message) => base.Log("OS", message);
    }
}
