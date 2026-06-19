using HardwareEmulator.Enums;
using HardwareEmulator.Utility;

namespace HardwareEmulator;

public partial class Hardware
{
    public void ExecuteInstruction()
    {
        ushort pc = CPU.Registers.PC;
        Opcode opCode = (Opcode)Memory.Span[pc];

        switch (opCode)
        {
            case Opcode.NOP:
                Nop();
                break;

            case Opcode.SET:
                Set(gpr: (GPR)Memory.ReadI8(pc + 1),
                    value: Memory.ReadI16(pc + 2));
                break;

            case Opcode.INC:
                Increment(gpr: (GPR)Memory.ReadI8(pc + 1));
                break;

            case Opcode.SYSCALL:
                SysCall();
                break;

            case Opcode.JumpIfLT10:
                JumpIfLT10(
                    condition: (GPR)Memory.ReadI8(pc + 1),
                    jumpAddress: Memory.ReadI16(pc + 2)
                );
                break;
        }

        CPU.Registers.PC += Constants.InstructionSize;
    }



    public void SetCSR(CSR csr, ushort value)
    {
        DebugLogger.Log($"Attempting to set CSR {csr} to 0x{value:X4}");
        if (CPU.Mode == PrivilegeMode.User)
        {
            TriggerTrap(TrapCause.IllegalInstruction);
        }
        CPU.Registers[csr] = value;
    }

    public void Set(GPR gpr, ushort value)
    {
        CPU.Registers[gpr] = value;
        DebugLogger.Log($"{gpr} set to 0x{value:X4}");
    }
    public void Increment(GPR gpr)
    {
        CPU.Registers[gpr]++;
        DebugLogger.Log($"{gpr} incremented; is now 0x{CPU.Registers[gpr]:X4}");
    }
    public void JumpIfLT10(GPR condition, ushort jumpAddress)
    {
        if (CPU.Registers[condition] < 10)
        {
            DebugLogger.Log($"Jumping to 0x{jumpAddress:X4} because {condition} is less than 10");
            CPU.Registers.PC = (ushort)(jumpAddress - Constants.InstructionSize); // Adjust for the next instruction
        }
        else
        {
            DebugLogger.Log($"Not jumping because {condition} is not less than 10");
        }
    }
    public void Nop() => DebugLogger.Log("NOP executed");
    public void SysCall() => TriggerTrap(TrapCause.SysCall);
}
