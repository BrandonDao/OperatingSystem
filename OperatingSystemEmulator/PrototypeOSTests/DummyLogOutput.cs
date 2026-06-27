using HardwareEmulator.Utility.DebugLoggers;

namespace PrototypeOSTests;

internal class DummyLogOutput : ILogOutput
{
    private readonly List<DebugLog> logs = [];
    public void Log(DebugLog log) => logs.Add(log);
}
