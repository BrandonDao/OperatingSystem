using HardwareEmulator.Enums;
using ISA;

namespace HardwareEmulator;

public partial class Hardware
{

    private void ExecuteISYS(uint instruction)
    {
        (GPR rd, Funct3 funct3, GPR rs1, ushort imm) = DecodeIType(instruction);

        switch (funct3)
        {
            case Funct3.SYSSPECIAL:
                Funct12 funct12 = (Funct12)imm;
                switch (funct12)
                {
                    case Funct12.ECALL:
                        CPU.DebugLogger.Log("ECALL: Requesting a system call");
                        TriggerException(ExceptionCause.SysCall);
                        break;

                    case Funct12.WFI:
                        WaitForInterrupt();
                        break;
                    default:
                        throw new NotImplementedException(
                        $"Funct12 {funct12} is not implemented yet for the {nameof(OpCode.ISYS)} category.");
                }
                break;

            case Funct3.CSRRW:
                CSRReadWrite(rDestination: rd, rSource: rs1, csr: (CSR)imm);
                break;

            default:
                throw new NotImplementedException(
                $"Funct3 {funct3} is not implemented yet for the {nameof(OpCode.ISYS)} category.");
        }
    }

    public void CSRReadWrite(GPR rDestination, GPR rSource, CSR csr)
    {
        uint csrValue = CPU.Registers[csr];
        CPU.Registers[rDestination] = csrValue;
        CPU.Registers[csr] = CPU.Registers[rSource];

        CPU.DebugLogger.Log($"CSRRW: {rDestination} = CSR {csr} (0x{csrValue:X4}); CSR {csr} set to {rSource} (0x{CPU.Registers[rSource]:X8})");
    }
    public void WaitForInterrupt()
    {
        CPU.DebugLogger.Log($"WFI: Switching CPU state to {nameof(CPUState.WaitingForInterrupt)}");
        CPU.State = CPUState.WaitingForInterrupt;
    }
}
