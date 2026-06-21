using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace OperatingSystem;

public interface IScheduler
{
    ProcessControlBlock PickNextProcess(Dictionary<ushort, ProcessControlBlock> processesByPID);
}

public class Scheduler(Hardware hardware) : IScheduler
{
    private readonly Hardware hardware = hardware;
    private readonly SoftwareMappedRegisters mappedRegisters = new(hardware.CPU.Registers);

    public ProcessControlBlock PickNextProcess(Dictionary<ushort, ProcessControlBlock> processesByPID)
    {
        ushort currentPID = mappedRegisters[MiscRegister.ProcessPointer];
        if (!processesByPID.TryGetValue(currentPID, out ProcessControlBlock? currentProcess))
        {
            throw new InvalidOperationException("Current process not found.");
        }

        // Simple round-robin scheduling for demonstration purposes
        ProcessControlBlock? nextProcess = processesByPID.Values
            .FirstOrDefault(p => p.Status == ProcessStatus.Runnable)
        ?? throw new InvalidOperationException("No ready processes available.");
        
        return nextProcess;
    }
}

public class OperatingSystem : IOperatingSystem
{
    private readonly Hardware hardware;

    private readonly SoftwareMappedRegisters mappedRegisters;
    private readonly Scheduler scheduler;
    private readonly Dictionary<ushort, ProcessControlBlock> processesByPID;


    public static IOperatingSystem Create(Hardware hardware)
        => new OperatingSystem(hardware);
    private OperatingSystem(Hardware hardware)
    {
        this.hardware = hardware;
        mappedRegisters = new(hardware.CPU.Registers);
        scheduler = new Scheduler(hardware);
        processesByPID = [];
    }


    // This would be actual assembly loaded into the system and pointed to by TVec
    public void HandleTrap()
    {
        TrapCause cause = (TrapCause)hardware.CPU.Registers[CSR.TCause];

        switch (cause)
        {
            case TrapCause.SysCall: HandleSystemCall(); break;
            default: throw new NotImplementedException();
        }

        hardware.Jump(hardware.CPU.Registers[CSR.TPC]);
    }

    // magic
    public void SpawnProcess(byte[] program)
    {
        ProcessControlBlock process = new(
            hardware,
            startAddress: (ushort)(Constants.KSpaceBaseAddress + processesByPID.Count * ProcessControlBlock.TotalSize));

        // magic:
        ushort baseAddress = (ushort)(processesByPID.Count == 0 ? 0 : 0xF0);
        process.RegisterStates.PC = baseAddress;

        processesByPID.Add(process.PID, process);
        process.RegisterStates[MiscRegister.ProcessPointer] = process.PID;

        for (int i = 0; i < program.Length; i++)
        {
            hardware.Memory.Span[baseAddress + i] = program[i];
        }

        if(process.PID == Constants.KSpaceBaseAddress)
        {
            process.LoadState(hardware);
        }
    }

    private void FinishProcess(ProcessControlBlock process)
    {
        process.Status = ProcessStatus.Finished;
        hardware.DebugLogger.Log($"Marked process {process.PID} as finished");
        SwitchContext();
    }

    private void SwitchContext()
    {
        ProcessControlBlock currentProcess = processesByPID[mappedRegisters[MiscRegister.ProcessPointer]];
        ProcessControlBlock nextProcess = scheduler.PickNextProcess(processesByPID);

        if(currentProcess.PID == nextProcess.PID)
        {
            hardware.DebugLogger.Log($"Continuing to run process {currentProcess.PID}");
            return;
        }

        hardware.DebugLogger.Log($"Switching context from process {currentProcess.PID} to {nextProcess.PID}");
        currentProcess.SaveState(hardware);
        nextProcess.LoadState(hardware);
    }

    private void HandleSystemCall()
    {
        SyscallID syscallID = (SyscallID)mappedRegisters[ArgumentRegister.SyscallID];

        hardware.DebugLogger.Log($"Handling system call: {Enum.GetName(syscallID)}");

        switch (syscallID)
        {
            case SyscallID.Halt:
                FinishProcess(processesByPID[mappedRegisters[MiscRegister.ProcessPointer]]);
                break;

            default:
                throw new NotImplementedException();
        }
        ;
    }
}
