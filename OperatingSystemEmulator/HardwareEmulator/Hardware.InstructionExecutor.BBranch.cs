using ISA;

namespace HardwareEmulator;

public partial class Hardware
{
    private void ExecuteBBranch(uint instruction)
    {
        (Funct3 funct3, GPR rs1, GPR rs2, int imm) = DecodeBType(instruction);

        switch (funct3)
        {
            case Funct3.BNE:
                BranchIfNotEqual(rs1, rs2, offset: imm);
                break;
            default:
                throw new NotImplementedException(
                $"Funct3 {funct3} is not implemented yet for the {nameof(OpCode.BBRANCH)} category.");
        }
    }

    public void BranchIfNotEqual(GPR rs1, GPR rs2, int offset)
    {
        if (CPU.Registers[rs1] != CPU.Registers[rs2])
        {
            CPU.DebugLogger.Log($"BNE: {rs1} != {rs2}; branching");
            Branch(offset);
        }
        else
        {
            CPU.DebugLogger.Log($"BNE: {rs1} == {rs2}; NOT branching");
        }
    }
    public void BranchIfEqual(GPR rs1, GPR rs2, int offset)
    {
        if (CPU.Registers[rs1] == CPU.Registers[rs2])
        {
            CPU.DebugLogger.Log($"BEQ: {rs1} == {rs2}; branching ");
            Branch(offset);
        }
        else
        {
            CPU.DebugLogger.Log($"BEQ: {rs1} != {rs2}; NOT branching");
        }
    }
}
