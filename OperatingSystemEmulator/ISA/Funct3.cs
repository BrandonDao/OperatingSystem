namespace ISA;

public enum Funct3 : byte
{
#pragma warning disable CA1069 // Enums values should not be duplicated
    /// <summary>
    /// Add Immediate
    /// </summary>
    ADDI = 0b000,

    /// <summary>
    /// Branch if Equal
    /// </summary>
    BEQ = 0b000,
    /// <summary>
    /// Branch if Not Equal
    /// </summary>
    BNE = 0b001,

    /// <summary>
    /// Non-CSR System Instruction (ECALL, WFI, etc.)
    /// </summary>
    SYSSPECIAL = 0b000,
    /// <summary>
    /// CSR Read/Write
    /// </summary>
    CSRRW = 0b001,
#pragma warning restore CA1069 // Enums values should not be duplicated
}
