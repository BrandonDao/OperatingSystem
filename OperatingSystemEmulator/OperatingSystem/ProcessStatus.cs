namespace OperatingSystem;

public enum ProcessStatus : byte
{
    /// <summary>
    /// For debugging
    /// </summary>
    Invalid,
    Runnable,
    Finished,
    Killed,
}
