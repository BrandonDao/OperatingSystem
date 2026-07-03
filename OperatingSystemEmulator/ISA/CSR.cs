namespace ISA;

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

    /// ======== Global CSRs ========
    /// <summary>
    /// Exception Handler Vector
    /// </summary>
    EVec,
    PendingTimerInterrupt
}

public static class GlobalCSRSet
{
    public static HashSet<CSR> Set { get; } =
    [
        CSR.EVec,
        CSR.PendingTimerInterrupt
    ];
}
