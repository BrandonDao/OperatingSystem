using ISA;

namespace HardwareEmulator;

public partial class Hardware
{
    private void ExecuteIALU(uint instruction)
    {
        (GPR rd, Funct3 funct3, GPR rs1, ushort imm) = DecodeIType(instruction);

        switch (funct3)
        {
            case Funct3.ADDI:
                AddI(rDestination: rd, rSource: rs1, immediate: imm);
                break;

            default:
                throw new NotImplementedException(
                $"Funct3 {funct3} is not implemented yet for the {nameof(OpCode.IALU)} category.");
        }
    }
    public void AddI(GPR rDestination, GPR rSource, ushort immediate)
    {
        CPU.Registers[rDestination] = CPU.Registers[rSource] + immediate;
        CPU.DebugLogger.Log($"ADDI: {rDestination} = {rSource} + 0x{immediate:X4}; is now 0x{CPU.Registers[rDestination]:X8}");
    }
}
