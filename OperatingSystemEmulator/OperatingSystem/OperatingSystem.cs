using HardwareEmulator;
using HardwareEmulator.Enums;

namespace OperatingSystem;

public class OperatingSystem : IOperatingSystem
{
    // This would be actual assembly loaded into the system and pointed to by TVec
    public void HandleTrap(Hardware hardware)
    {
        TrapCause cause = hardware.CPU.Registers.TCause;

        switch (cause)
        {
            case TrapCause.SysCall: HandleSystemCall(hardware); break;

            default:
                throw new NotImplementedException();
        }

        hardware.CPU.Registers.PC = hardware.CPU.Registers.TPC;
    }

    private void HandleSystemCall(Hardware hardware)
    {
        SoftwareMappedRegisters softwareMappedRegisters = new(hardware.CPU.Registers);
        SyscallID syscallID = (SyscallID)softwareMappedRegisters.Arguments.SyscallID;

        hardware.DebugLog.Log($"Handling system call: {Enum.GetName(syscallID)}");

        ;

    }
}
