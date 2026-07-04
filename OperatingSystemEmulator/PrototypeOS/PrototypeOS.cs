using System.Transactions;
using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;
using PrototypeOS.RunQueues;
using PrototypeOS.Schedulers;

namespace PrototypeOS;

public partial class OperatingSystem : IOperatingSystem
{
    private readonly Hardware hardware;
    private readonly MappedABIRegisters registers;
    private readonly OSDebugLogger debugLogger;

    private OSDependencies dependencies;
    private IRunQueue RunQueue => dependencies.RunQueue;
    private IScheduler Scheduler => dependencies.Scheduler;

    private static ushort nextPID = 0;

    public static IOperatingSystem Create(Hardware hardware)
        => new OperatingSystem(hardware);
    private OperatingSystem(Hardware hardware)
    {
        this.hardware = hardware;
        registers = new MappedABIRegisters(hardware);
        dependencies = new PreBootDependencies();
        debugLogger = new OSDebugLogger(hardware, hardware.DebugLogOutput);
    }



    // magic (I know... it's bad)
    private Process MagicallyGetProcess(string programFilepath, string processName)
    {
        byte[] program = File.ReadAllBytes(programFilepath);
        ushort pid = GeneratePID();
        return new(hardware, pid, parentPID: pid, processName, program);
    }

    public void Boot()
    {
        Process magicShellProcess = MagicallyGetProcess(Config.MagicShellProgramPath, "magic_shell");

        hardware.AddI(rDestination: GPR.x1, rSource: GPR.x0, immediate: 0xBDA0); // set x1 = 0xBDA0
        hardware.CSRReadWrite(rDestination: GPR.x0, GPR.x1, CSR.EVec); // set EVec = x1
        hardware.AddI(rDestination: GPR.x1, rSource: GPR.x0, immediate: 0); // clear x1

        IRunQueue runQueue = RRRunQueue.Create(magicShellProcess);
        IScheduler scheduler = Schedulers.Scheduler.Create(hardware, runQueue);
        dependencies = new BootedDependencies(runQueue, scheduler);

        debugLogger.Log("Created scheduler with magic shell process");

        Scheduler.Schedule();
    }

    public void HandleException()
    {
        ExceptionCause cause = (ExceptionCause)hardware.CPU.Registers[CSR.ECause];
        debugLogger.Log($"Handling Exception: {Enum.GetName(cause)}");

        switch (cause)
        {
            case ExceptionCause.SysCall:
                HandleSystemCall();
                hardware.CPU.Registers[CSR.EPC] += Constants.InstructionSize; // Jump past the syscall instruction
                CheckForPreemption();
                break;
            case ExceptionCause.TimerInterrupt:
                RunQueue.Current.NeedsReschedule = true;
                CheckForPreemption();
                break;
            default: throw new NotImplementedException();
        }

        hardware.CPU.Registers.PC = hardware.CPU.Registers[CSR.EPC];
    }

    // magic: pretty sure this check should be in the kernel mode of a process, not in the trap handler directly
    private void CheckForPreemption()
    {
        if (!RunQueue.Current.NeedsReschedule)
        {
            return;
        }
        if (RunQueue.Current.Status == ProcessStatus.Stopped)
        {
            debugLogger.Log($"Removing stopped process {RunQueue.Current.Name} ({RunQueue.Current.PID}) from run queue");
            RunQueue.Remove(RunQueue.Current);
        }

        Scheduler.Schedule();
    }


    private static ushort GeneratePID() => nextPID++;
    private void HandleSystemCall()
    {
        SyscallID syscallID = (SyscallID)registers[ABIRegister.SyscallID];
        debugLogger.Log($"Handling system call: {Enum.GetName(syscallID)}");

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

    private void KillCurrentProcess()
    {
        RunQueue.Current.Status = ProcessStatus.Stopped;
        RunQueue.Current.NeedsReschedule = true;
    }

    private void RunMagicProcess()
    {
        Process testProcess = MagicallyGetProcess(Config.TestProgramPath, "test_process");
        Scheduler.AddProcess(testProcess);
    }
}
