using System.Diagnostics;

namespace PrototypeOS;

public enum ProcessStatus
{
    New,
    Running,
    Waiting,
    Stopped
}

[DebuggerDisplay("PID: {PID}, {Status}")]
public class Process(ushort pid, ushort parentPID, string name, byte[] program)
{

    public ushort PID { get; set; } = pid;
    public ushort ParentPID { get; set; } = parentPID;
    public string Name { get; set; } = name;
    public ProcessStatus Status { get; set; } = ProcessStatus.New;
    public bool NeedsReschedule { get; set; } = false;

    public MappedABIRegisters Registers { get; set; } = new MappedABIRegisters(new HardwareEmulator.Registers());

    public Process(ushort pid, ushort parentPID, byte[] program)
        : this(pid, parentPID, $"process_{pid}", program)
    { }

    // magic:
    public byte[] Program { get; set; } = program;
}
