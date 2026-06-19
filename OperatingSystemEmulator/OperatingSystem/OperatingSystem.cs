using HardwareEmulator;
using HardwareEmulator.Enums;

namespace OperatingSystem;

public class OperatingSystem : IOperatingSystem
{
    // This would be actual assembly loaded into the system and pointed to by TVec
    public void HandleTrap(Hardware hardware)
    {
        TrapCause cause = (TrapCause)hardware.CPU.Registers[CSR.TCause];

        switch (cause)
        {
            case TrapCause.SysCall: HandleSystemCall(hardware); break;

            default:
                throw new NotImplementedException();
        }

        hardware.CPU.Registers.PC = hardware.CPU.Registers[CSR.TPC];
    }


    // magic
    public void LoadProgram(Hardware hardware, byte[] program)
    {
        int baseAddress = 0;
        for (int i = 0; i < program.Length; i++)
        {
            hardware.Memory.Span[baseAddress + i] = program[i];
        }
    }


    private void HandleSystemCall(Hardware hardware)
    {
        SoftwareMappedRegisters softwareMappedRegisters = new(hardware.CPU.Registers);
        SyscallID syscallID = (SyscallID)softwareMappedRegisters[ArgumentRegister.SyscallID];

        hardware.DebugLogger.Log($"Handling system call: {Enum.GetName(syscallID)}");

        ;

    }
}
