namespace HardwareEmulator.Enums;

/// <summary>
/// The cause of an exception (trap or interrupt).
/// </summary>
[Flags]
public enum ExceptionCause : ushort
{
    // Traps
    SysCall = 1 << 0,
    InstructionAccessFault = 1 << 1,
    IllegalInstruction = 1 << 2,
    LoadAccessFault = 1 << 3,
    StoreAccessFault = 1 << 4,

    // Interrupts
    TimerInterrupt = 1 << 5,
}
