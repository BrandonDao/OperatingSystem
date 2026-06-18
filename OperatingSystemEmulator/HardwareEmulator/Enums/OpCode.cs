namespace HardwareEmulator.Enums;

public enum Opcode : byte
{
    NOP = 0x00,
    
    SET = 0x40,
    INC = 0x41,
    
    SYSCALL = 0x50,
    SETCSR = 0x51,

    // Temporary Magic:
    JumpIfLT10 = 0x33,
}
