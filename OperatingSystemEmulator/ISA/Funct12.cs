namespace ISA;

public enum Funct12 : ushort
{
    /// <summary>
    /// System Call
    /// </summary>
    ECALL = 0b000000000000,
    /// <summary>
    /// Wait For Interrupt
    /// </summary>
    WFI = 0b000100000010,
}
