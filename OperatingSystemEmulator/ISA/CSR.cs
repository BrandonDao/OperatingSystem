namespace ISA;

public enum GlobalCSR : byte
{
    /// <summary>
    /// Exception Handler Vector
    /// </summary>
    EVec,
}
public enum CSR : byte
{
    /// <summary>
    /// Exception Program Counter (PC at time of exception)
    /// </summary>
    EPC,
    /// <summary>
    /// Exception Cause
    /// </summary>
    ECause,
    PendingTimerInterrupt
}
