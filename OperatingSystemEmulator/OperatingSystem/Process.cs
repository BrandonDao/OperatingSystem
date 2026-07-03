using HardwareEmulator;
using HardwareEmulator.Utility;

namespace OperatingSystem;

public class ProcessControlBlock : MemoryBacked
{
    public const ushort HeaderSize = 5;
    public static ushort TotalSize { get; } = (ushort)(5 + RegisterStates.Size);

    /// <summary>
    /// Process ID -- also functions as the address of the Process Control Block
    /// </summary>
    public ushort PID
    {
        get => BackingMemory.ReadI16(0);
        set => BackingMemory.WriteI16(0, value);
    }
    public ushort ParentPID
    {
        get => BackingMemory.ReadI16(2);
        set => BackingMemory.WriteI16(2, value);
    }
    public ProcessStatus Status
    {
        get => (ProcessStatus)BackingMemory.ReadI8(4);
        set => BackingMemory.WriteI8(4, (byte)value);
    }

    public RegisterStates RegisterStates { get; }

    public ProcessControlBlock(Hardware hardware, ushort startAddress)
        : base(hardware.Memory, startAddress, length: TotalSize)
    {
        PID = startAddress;
        ParentPID = PID;
        Status = ProcessStatus.Runnable;
        RegisterStates = new RegisterStates(hardware.Memory.Slice(startAddress + HeaderSize, RegisterStates.Size));
    }

    public void SaveState(Hardware hardware)
        => RegisterStates.CopyState(hardware.CPU.Registers, RegisterStates);
    public void LoadState(Hardware hardware)
        => RegisterStates.CopyState(RegisterStates, hardware.CPU.Registers);
}
