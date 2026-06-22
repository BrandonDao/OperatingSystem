using System.Transactions;
using HardwareEmulator;
using HardwareEmulator.Enums;
using ISA;

namespace PrototypeOS;

public interface IScheduler
{
    public static abstract IScheduler Create(Hardware hardware, Process idleProcess);

    public void AddProcess(Process process);
    public void Schedule();
}

public class Scheduler(Hardware hardware, Process current) : IScheduler
{
    private readonly Hardware hardware = hardware;
    private readonly MappedABIRegisters registers = new(hardware.CPU.Registers);

    private readonly Queue<Process> processQueue = new();
    private Process current = current;

    public static IScheduler Create(Hardware hardware, Process idleProcess)
    {
        Scheduler scheduler = new(hardware, current: idleProcess);
        scheduler.processQueue.Enqueue(idleProcess);
        return scheduler;
    }

    public void AddProcess(Process process) => processQueue.Enqueue(process);
    public void Schedule()
    {
        if (processQueue.Count == 0)
        {
            throw new InvalidOperationException("No processes to schedule.");
        }

        Process previous = current;

        Process process = processQueue.Dequeue();

        current = process;
        current.State = ProcessState.Running;

        AddProcess(previous);
    }
}

public class OperatingSystem : IOperatingSystem
{
    private readonly Hardware hardware;
    private readonly MappedABIRegisters registers;
    private IScheduler? scheduler;

    private static ushort nextPID = 0;

    public static IOperatingSystem Create(Hardware hardware)
        => new OperatingSystem(hardware);
    private OperatingSystem(Hardware hardware)
    {
        this.hardware = hardware;
        registers = new MappedABIRegisters(hardware.CPU.Registers);
    }



    public void Boot()
    {
        byte[] idleProgram = [(byte)OpCode.SET, 0x00, 0x00, 0x00, (byte)OpCode.JLT10, 0x00, 0x00, 0x04];
        ushort pid = GeneratePID();
        Process idleProcess = new(pid, parentPID: pid, idleProgram);

        scheduler = Scheduler.Create(hardware, idleProcess);

        hardware.DebugLogger.Log("OS: Created scheduler with idle process");

        // magic (I know... it's bad)
        byte[] magicShellProgram = File.ReadAllBytes(Config.MagicShellProgramPath);
        pid = GeneratePID();
        Process magicShellProcess = new(pid, parentPID: pid, magicShellProgram);

        scheduler.AddProcess(magicShellProcess);
        scheduler.Schedule();

        hardware.DebugLogger.Log("OS: Scheduled magic shell process");
    }

    public void HandleTrap()
    {
        TrapCause cause = (TrapCause)hardware.CPU.Registers[CSR.TCause];
        hardware.DebugLogger.Log($"Handling trap: {Enum.GetName(cause)}");

        switch (cause)
        {
            case TrapCause.SysCall: HandleSystemCall(); break;
            default: throw new NotImplementedException();
        }

        hardware.Jump(hardware.CPU.Registers[CSR.TPC]);
    }


    private static ushort GeneratePID() => nextPID++;
    private void HandleSystemCall()
    {
        SyscallID syscallID = (SyscallID)registers[ABIRegister.SyscallID];
        hardware.DebugLogger.Log($"Handling system call: {Enum.GetName(syscallID)}");

        switch (syscallID)
        {
            case SyscallID.Halt:
                break;
            default:
                throw new NotImplementedException();
        }
    }
}
