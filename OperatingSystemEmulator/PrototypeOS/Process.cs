using System.Diagnostics;
using HardwareEmulator;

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
    private ushort value = value;

    public static implicit operator ushort(PID pid) => pid.value;

    public static explicit operator PID(ushort value) => new(value);

    public static PID operator++(PID pid) => (PID)pid.value++;
}

[DebuggerDisplay("PID: {PID}, {Status}")]
public class Process(Hardware hardware, PID pid, PID parentPID, string name, byte[] program)
{

    public PID PID { get; set; } = pid;
    public PID ParentPID { get; set; } = parentPID;
    public string Name { get; set; } = name;
    public ProcessStatus Status { get; set; } = ProcessStatus.New;
    public bool NeedsReschedule { get; set; } = false;

    public MappedABIRegisters Registers { get; set; } = new MappedABIRegisters(hardware);

    public Process(Hardware hardware, PID pid, PID parentPID, byte[] program)
        : this(hardware, pid, parentPID, $"process_{pid}", program)
    { }

    // magic:
    public byte[] Program { get; set; } = program;
}
