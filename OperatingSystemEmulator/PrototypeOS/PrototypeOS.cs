using System.Transactions;
using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;
using PrototypeOS.RunQueues;
using PrototypeOS.Schedulers;

namespace PrototypeOS;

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
