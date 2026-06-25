using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace HardwareEmulator;

public partial class Hardware
{
    public void ExecuteInstruction()
    {
        if (currentProgram.IsEmpty)
        {
            throw new InvalidOperationException("No program loaded.");
        }

        ushort pc = CPU.Registers.PC;
        OpCode opCode = (OpCode)currentProgram.Span[pc];
        CPU.Registers.PC += Constants.InstructionSize;

        switch (opCode)
        {
            case OpCode.NOP:
                Nop();
                break;

            case OpCode.JMP:
                Jump(address: currentProgram.ReadI16(pc + 2));
                break;

            case OpCode.SET:
                Set(gpr: (GPR)currentProgram.ReadI8(pc + 1),
                    value: currentProgram.ReadI16(pc + 2));
                break;
            case OpCode.INC:
                Increment(gpr: (GPR)currentProgram.ReadI8(pc + 1));
                break;

            case OpCode.SYSCALL:
                TriggerException(ExceptionCause.SysCall);
                break;
            case OpCode.SETGCSR:
                SetGlobalCSR(globalCsr: (GlobalCSR)currentProgram.ReadI8(pc + 1),
                       value: currentProgram.ReadI16(pc + 2));
                break;
            case OpCode.WFI:
                WaitForInterrupt();
                break;

            case OpCode.JLT10:
                JumpIfLT10(
                    condition: (GPR)currentProgram.ReadI8(pc + 1),
                    jumpAddress: currentProgram.ReadI16(pc + 2)
                );
                break;
        }

    }



    public void SetCSR(CSR globalCsr, ushort value)
    {
        DebugLogger.Log($"Attempting to set CSR {globalCsr} to 0x{value:X4}");
        if (CPU.Mode == PrivilegeMode.User)
        {
            TriggerException(ExceptionCause.IllegalInstruction);
        }
        CPU.Registers[globalCsr] = value;
    }
    public void SetGlobalCSR(GlobalCSR globalCsr, ushort value)
    {
        DebugLogger.Log($"Attempting to set CSR {globalCsr} to 0x{value:X4}");
        if (CPU.Mode == PrivilegeMode.User)
        {
            TriggerException(ExceptionCause.IllegalInstruction);
        }
        CPU.GlobalCSRs[globalCsr] = value;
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

    public void WaitForInterrupt()
    {
        DebugLogger.Log($"Switching CPU state to {nameof(CPUState.WaitingForInterrupt)}");
        CPU.State = CPUState.WaitingForInterrupt;
    }
}
