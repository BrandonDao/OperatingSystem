using System.Transactions;
using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace PrototypeOS;

public interface IRunQueue
{
    int Count { get; }
    Process Current { get; set; }

    static abstract IRunQueue Create(Process initialProcess);

    void Enqueue(Process process);
    Process Dequeue();
    void Remove(Process process);
}
public interface IScheduler
{
    public ushort BaseTimeSlice { get; }

    public static abstract IScheduler Create(Hardware hardware, IRunQueue runQueue);

    public void AddProcess(Process process);
    public void Schedule();

    public void SetProcessNeedsReschedule(Process process);
}

public class RRRunQueue : IRunQueue
{
    private readonly LinkedList<Process> linkedList;

    private RRRunQueue(Process initialProcess)
    {
        Current = initialProcess;
        linkedList = new LinkedList<Process>();
        linkedList.AddLast(initialProcess);
    }

    public int Count => linkedList.Count;
    public Process Current { get; set; }

    public static IRunQueue Create(Process initialProcess)
        => new RRRunQueue(initialProcess);

    public void Enqueue(Process process) => linkedList.AddLast(process);
    public Process Dequeue()
    {
        if (linkedList.First is null)
        {
            throw new InvalidOperationException("No processes to dequeue.");
        }

        Process process = linkedList.First.Value;
        linkedList.RemoveFirst();
        return process;
    }

    public void Remove(Process process) => linkedList.Remove(process);
}

public class Scheduler(Hardware hardware, IRunQueue runQueue) : IScheduler
{
    private readonly Hardware hardware = hardware;
    private readonly IRunQueue runQueue = runQueue;
    private readonly MappedABIRegisters registers = new(hardware.CPU.Registers);

    public ushort BaseTimeSlice { get; } = 5;

    public static IScheduler Create(Hardware hardware, IRunQueue runQueue)
    {
        Scheduler scheduler = new(hardware, runQueue);

        hardware.SetProgram(runQueue.Current.Program);
        hardware.CPU.Registers.PC = 0;

        return scheduler;
    }

    public void AddProcess(Process process) => runQueue.Enqueue(process);

    public void Schedule()
    {
        if (runQueue.Count == 0)
        {
            throw new InvalidOperationException("No processes to schedule.");
        }

        Process previous = runQueue.Current;

        runQueue.Current = runQueue.Dequeue();
        if (previous.Status != ProcessStatus.Stopped)
        {
            AddProcess(previous);
        }

        runQueue.Current.Status = ProcessStatus.Running;
        hardware.MTimeCmp = (ushort)(hardware.MTime + BaseTimeSlice);
        hardware.DebugLogger.Log($"OS: Scheduling PID {runQueue.Current.PID} (previous was {previous.PID}) with time slice {BaseTimeSlice}");

        if (previous != runQueue.Current)
        {
            ContextSwitch(previous, runQueue.Current);
        }

    }

    public void SetProcessNeedsReschedule(Process process) => process.NeedsReschedule = true;
    private void ContextSwitch(Process previous, Process next)
    {
        MappedABIRegisters.Copy(source: registers, target: previous.Registers);
        MappedABIRegisters.Copy(source: next.Registers, target: registers);
        // magic: (shouldn't have to do this once programs are actually written to memory)
        hardware.SetProgram(next.Program);
        hardware.DebugLogger.Log($"OS: Context switched from {previous.PID} to {next.PID}");
    }
}

public class OperatingSystem : IOperatingSystem
{
    private readonly Hardware hardware;
    private readonly MappedABIRegisters registers;
    private IRunQueue? runQueue;
    private IScheduler? scheduler;

    private static ushort nextPID = 0;

    public static IOperatingSystem Create(Hardware hardware)
        => new OperatingSystem(hardware);
    private OperatingSystem(Hardware hardware)
    {
        this.hardware = hardware;
        registers = new MappedABIRegisters(hardware.CPU.Registers);
    }



    // magic (I know... it's bad)
    private static Process MagicallyGetProcess(string programFilepath)
    {
        byte[] program = File.ReadAllBytes(programFilepath);
        ushort pid = GeneratePID();
        return new(pid, parentPID: pid, program);
    }

    public void Boot()
    {
        Process magicShellProcess = MagicallyGetProcess(Config.MagicShellProgramPath);

        runQueue = RRRunQueue.Create(magicShellProcess);
        scheduler = Scheduler.Create(hardware, runQueue);

        hardware.DebugLogger.Log("OS: Created scheduler with magic shell process");

        scheduler.Schedule();

        hardware.MTimeCmp = (ushort)(hardware.MTime + scheduler.BaseTimeSlice);
    }

    public void HandleTrap()
    {
        ExceptionCause cause = (ExceptionCause)hardware.CPU.Registers[CSR.ECause];
        hardware.DebugLogger.Log($"Handling Exception: {Enum.GetName(cause)}");

        switch (cause)
        {
            case ExceptionCause.SysCall:
                HandleSystemCall();
                hardware.CPU.Registers[CSR.EPC] += Constants.InstructionSize; // Jump past the syscall instruction
                CheckForPreemption();
                break;
            case ExceptionCause.TimerInterrupt:
                HandleTimerInterrupt();
                CheckForPreemption();
                break;
            default: throw new NotImplementedException();
        }

        hardware.CPU.Registers.PC = hardware.CPU.Registers[CSR.EPC];
    }

    private void CheckForPreemption()
    {
        if (runQueue is null || scheduler is null)
        {
            throw new InvalidOperationException("Run queue and/or scheduler not initialized. Was boot called?");
        }

        if (!runQueue.Current.NeedsReschedule)
        {
            return;
        }
        if (runQueue.Current.Status == ProcessStatus.Stopped)
        {
            hardware.DebugLogger.Log($"OS: Removing stopped process (PID: {runQueue.Current.PID}) from run queue");
            runQueue.Remove(runQueue.Current);
        }

        scheduler.Schedule();
    }


    private static ushort GeneratePID() => nextPID++;
    private void HandleSystemCall()
    {
        if (runQueue is null || scheduler is null)
        {
            throw new InvalidOperationException("Run queue and/or scheduler not initialized. Was boot called?");
        }

        SyscallID syscallID = (SyscallID)registers[ABIRegister.SyscallID];
        hardware.DebugLogger.Log($"Handling system call: {Enum.GetName(syscallID)}");

        switch (syscallID)
        {
            case SyscallID.Exit:
                KillCurrentProcess();
                break;
            case SyscallID.RunMagicProcess:
                RunMagicProcess();
                break;
            default:
                throw new NotImplementedException();
        }
    }
    private void HandleTimerInterrupt()
    {
        if (runQueue is null || scheduler is null)
        {
            throw new InvalidOperationException("Run queue and/or scheduler not initialized. Was boot called?");
        }

        scheduler.Schedule();
    }

    private void KillCurrentProcess()
    {
        if (runQueue is null || scheduler is null)
        {
            throw new InvalidOperationException("Run queue and/or scheduler not initialized. Was boot called?");
        }

        runQueue.Current.Status = ProcessStatus.Stopped;
        runQueue.Current.NeedsReschedule = true;
    }

    private void RunMagicProcess()
    {
        if (runQueue is null || scheduler is null)
        {
            throw new InvalidOperationException("Run queue and/or scheduler not initialized. Was boot called?");
        }

        Process testProcess = MagicallyGetProcess(Config.TestProgramPath);
        scheduler.AddProcess(testProcess);
    }
}
