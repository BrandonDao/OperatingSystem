using HardwareEmulator.Enums;
using HardwareEmulator.Utility.DebugLoggers;

namespace HardwareEmulator;

public enum CPUState
{
    Running,
    WaitingForInterrupt
}

public class CPU(Hardware hardware)
{
    private PrivilegeMode mode = PrivilegeMode.Invalid;
    public PrivilegeMode Mode
    {
        get => mode == PrivilegeMode.Invalid
            ? throw new NotImplementedException("CPU mode wasn't initialized!")
            : mode;

        private set => mode = value;
    }

    public CPUDebugLogger DebugLogger { get; } = new(hardware, hardware.DebugLogOutput);

    public Registers Registers { get; } = new(hardware);
    public CPUState State { get; set; }

    /// <summary>
    /// Magic
    /// </summary>
    public void SetMode(PrivilegeMode newMode) => Mode = newMode;
}
