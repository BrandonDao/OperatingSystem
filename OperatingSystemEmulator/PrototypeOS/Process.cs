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
public class Process(ushort pid, ushort parentPID, byte[] program)
{
    public ushort PID { get; set; } = pid;
    public ushort ParentPID { get; set; } = parentPID;
    public ProcessStatus Status { get; set; } = ProcessStatus.New;
    public bool NeedsReschedule { get; set; } = false;

    public MappedABIRegisters Registers { get; set; } = new MappedABIRegisters(new HardwareEmulator.Registers());

    // magic:
    public byte[] Program { get; set; } = program;
}
