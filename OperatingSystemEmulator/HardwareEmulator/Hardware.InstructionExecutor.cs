using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace HardwareEmulator;

public partial class Hardware
{
    public void ExecuteInstruction()
    {
        ushort pc = CPU.Registers.PC;
        OpCode opCode = (OpCode)Memory.Span[pc];

        switch (opCode)
        {
            case OpCode.NOP:
                Nop();
                break;

            case OpCode.SET:
                Set(gpr: (GPR)Memory.ReadI8(pc + 1),
                    value: Memory.ReadI16(pc + 2));
                break;

            case OpCode.INC:
                Increment(gpr: (GPR)Memory.ReadI8(pc + 1));
                break;

            case OpCode.SYSCALL:
                SysCall();
                break;

            case OpCode.JLT10:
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
    public void Jump(ushort address)
    {
        DebugLogger.Log($"Jumping to 0x{address:X4}");
        CPU.Registers.PC = (ushort)(address - Constants.InstructionSize);
    }
    public void JumpIfLT10(GPR condition, ushort jumpAddress)
    {
        if (CPU.Registers[condition] < 10)
        {
            DebugLogger.Log($"JLT10 Magic: {condition} is less than 10");
            Jump(jumpAddress);
        }
        else
        {
            DebugLogger.Log($"JLT10 Magic: Not jumping because {condition} is not less than 10");
        }
    }
    public void Nop() => DebugLogger.Log("NOP executed");
    public void SysCall() => TriggerTrap(TrapCause.SysCall);
}
