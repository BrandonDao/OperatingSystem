using System.Diagnostics;

namespace PrototypeOS;

public enum ProcessState
{
    New,
    Running,
    Waiting,
    Stopped
}

[DebuggerDisplay("PID: {PID}, {State}")]
public class Process(ushort pid, ushort parentPID, byte[] program)
{
    public ushort PID { get; set; } = pid;
    public ushort ParentPID { get; set; } = parentPID;
    public ProcessState State { get; set; } = ProcessState.New;

    // magic:
    public byte[] Program { get; set; } = program;
}
