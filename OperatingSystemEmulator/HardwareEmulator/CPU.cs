using HardwareEmulator.Enums;

namespace HardwareEmulator;

public enum CPUState
{
    Running,
    WaitingForInterrupt
}

public class CPU
{
    private PrivilegeMode mode = PrivilegeMode.Invalid;
    public PrivilegeMode Mode
    {
        get => mode == PrivilegeMode.Invalid
            ? throw new NotImplementedException("CPU mode wasn't initialized!")
            : mode;

        private set => mode = value;
    }
    public GlobalCSRs GlobalCSRs { get; } = new();
    public Registers Registers { get; } = new();

    public CPUState State { get; set; }

    /// <summary>
    /// Magic
    /// </summary>
    public void SetMode(PrivilegeMode newMode) => Mode = newMode;
}
