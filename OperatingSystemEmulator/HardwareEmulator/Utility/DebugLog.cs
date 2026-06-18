namespace HardwareEmulator.Utility;

public class DebugLog(Hardware hardware)
{
    private readonly Hardware hardware = hardware;
    private readonly List<string> messages = [];
    public IReadOnlyList<string> Messages => messages;

    public void Log(string message) => messages.Add($"(PC: {hardware.CPU.Registers.PC:X4}) {message}");
}
