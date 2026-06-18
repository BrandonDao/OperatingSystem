using HardwareEmulator.Enums;

namespace HardwareEmulator;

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
    public Registers Registers { get; } = new();

    /// <summary>
    /// Magic
    /// </summary>
    public void SetMode(PrivilegeMode newMode) => Mode = newMode;
}
