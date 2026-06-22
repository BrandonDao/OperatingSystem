using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace HardwareEmulator;

public partial class Hardware
{
    public IOperatingSystem? OS { get; private set; }

    public DebugLogger DebugLogger { get; }

    public CPU CPU { get; } = new();
    public Memory<byte> Memory { get; } = new byte[Constants.MemorySize];

    public Hardware(ILogOutput logOutput)
    {
        DebugLogger = new DebugLogger(this, logOutput);
    }

    public void LoadOperatingSystem(IOperatingSystem operatingSystem)
    {
        OS = operatingSystem;

        // magic:
        CPU.SetMode(PrivilegeMode.Kernel);
        SetCSR(CSR.TVec, 0xBDA0);
        CPU.SetMode(PrivilegeMode.User);

        OS.Boot();
    }

    public void TriggerTrap(TrapCause cause)
    {
        if (OS is null)
        {
            throw new InvalidOperationException("No operating system loaded.");
        }

        CPU.Registers[CSR.TCause] = (ushort)cause;
        DebugLogger.Log($"Trap triggered: {cause}");

        CPU.Registers[CSR.TPC] = CPU.Registers.PC;
        CPU.Registers.PC = CPU.Registers[CSR.TVec];

        OS.HandleTrap();
    }
}
