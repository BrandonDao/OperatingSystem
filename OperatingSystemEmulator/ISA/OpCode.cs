namespace ISA;

public enum OpCode : byte
{
    /// <summary>
    /// Immediate-Type ALU Instruction
    /// </summary>
    IALU = 0b0010011,

    /// <summary>
    /// Branch Instruction
    /// </summary>
    BBRANCH = 0b1100011,

    /// <summary>
    /// Immediate-Type System Instruction
    /// </summary>
    ISYS = 0b1110011,
}
