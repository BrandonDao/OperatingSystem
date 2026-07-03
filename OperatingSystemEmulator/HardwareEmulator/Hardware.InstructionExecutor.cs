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

        uint actualPC = CPU.Registers.PC;

        if (actualPC > int.MaxValue)
        {
            throw new InvalidOperationException($"PC value {actualPC} is too large for C# array indexing :(");
        }
        int pc = (int)actualPC;

        uint instruction = currentProgram.ReadI32(pc);
        CPU.Registers.PC += Constants.InstructionSize;

        OpCode opCode = (OpCode)(instruction & 0b1111111);

        switch (opCode)
        {
            case OpCode.IALU: ExecuteIALU(instruction); break;
            case OpCode.ISYS: ExecuteISYS(instruction); break;
            case OpCode.BBRANCH: ExecuteBBranch(instruction); break;

            default: throw new NotImplementedException($"OpCode {opCode} is not implemented yet.");
        }
    }

    private static (GPR rd, Funct3 funct3, GPR rs1, ushort imm) DecodeIType(uint instruction)
        => ((GPR)instruction.GetBits(7, 11),
            (Funct3)instruction.GetBits(12, 14),
            (GPR)instruction.GetBits(15, 19),
            (ushort)instruction.GetBits(20, 31));

    private static (Funct3 funct3, GPR rs1, GPR rs2, int imm) DecodeBType(uint instruction)
    {
        int imm = (int)((instruction.GetBits(8, 11) << 1)
            | (instruction.GetBits(25, 30) << 5)
            | (instruction.GetBit(7) << 11)
            | (instruction.GetBit(31) << 12));

        if ((imm & 0x1000) != 0)
        {
            imm |= unchecked((int)0xFFFFE000);
        }

        return ((Funct3)instruction.GetBits(12, 14),
            (GPR)instruction.GetBits(15, 19),
            (GPR)instruction.GetBits(20, 24),
            imm);
    }

    private void Branch(int offset)
    {
        CPU.DebugLogger.Log($"Branching to 0x{CPU.Registers.PC + offset - Constants.InstructionSize:X4}");
        CPU.Registers.PC = (uint)(CPU.Registers.PC + offset - Constants.InstructionSize);
    }
}
