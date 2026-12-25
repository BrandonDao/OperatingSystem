using System.Diagnostics;

namespace PrototypeOS;

public enum ProcessStatus
{
    New,
    Running,
    Waiting,
    Stopped
}

public struct PID(ushort value)
{
    private readonly ushort value = value;

    public static implicit operator ushort(PID pid) => pid.value;

    public static explicit operator PID(ushort value) => new(value);

    public static PID operator++(PID pid) => new((ushort)(pid.value + 1));

    public override string ToString() => value.ToString();
}

[DebuggerDisplay("PID: {PID}, {Status}")]
public class Process(PID pid, PID parentPID, string name, byte[] program)
{

    public PID PID { get; set; } = pid;
    public PID ParentPID { get; set; } = parentPID;
    public string Name { get; set; } = name;
    public ProcessStatus Status { get; set; } = ProcessStatus.New;
    public bool NeedsReschedule { get; set; } = false;

    public SavedContext SavedContext { get; } = new();

    public Process(PID pid, PID parentPID, byte[] program)
        : this(pid, parentPID, $"process_{pid}", program)
    { }

    // magic:
    public byte[] Program { get; set; } = program;
}
