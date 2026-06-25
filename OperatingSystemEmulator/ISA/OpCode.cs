namespace ISA;

public enum OpCode : byte
{
    NOP = 0x00,
    JMP = 0x30,
    SET = 0x40,
    INC = 0x41,
    SYSCALL = 0x50,
    SETGCSR = 0x51,
    /// <summary>
    /// Wait for Interrupt
    /// </summary>
    WFI = 0x52,
    JLT10 = 0x60,
}
