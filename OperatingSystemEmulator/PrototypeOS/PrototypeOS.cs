using System.Transactions;
using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Paging;
using HardwareEmulator.Utility;
using ISA;
using PrototypeOS.RunQueues;
using PrototypeOS.Schedulers;

namespace PrototypeOS;

public partial class OperatingSystem : IOperatingSystem
{
    private readonly MappedABIRegisters registers;
    private readonly OSDebugLogger debugLogger;

    private OSDependencies dependencies;
    private IRunQueue RunQueue => dependencies.RunQueue;
    private IScheduler Scheduler => dependencies.Scheduler;

    private static ushort nextPID = 0;

    public Hardware Hardware { get; }

    // FLATMEM-style
    // Sort of magic; should be probably abstracted with some interface
    // (but I need to play around to figure out what that interface would even look like) 
    public Page[] MemMap { get; } = new Page[HardwareEmulator.Utility.Config.PageCount];

    public static IOperatingSystem Create(Hardware hardware)
        => new OperatingSystem(hardware);
    private OperatingSystem(Hardware hardware)
    {
        Hardware = hardware;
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

        Hardware.AddI(rDestination: GPR.x1, rSource: GPR.x0, immediate: 0xBDA0); // set x1 = 0xBDA0
        Hardware.CSRReadWrite(rDestination: GPR.x0, GPR.x1, CSR.EVec); // set EVec = x1
        Hardware.AddI(rDestination: GPR.x1, rSource: GPR.x0, immediate: 0); // clear x1

        IRunQueue runQueue = RRRunQueue.Create(magicShellProcess);
        IScheduler scheduler = Schedulers.Scheduler.Create(Hardware, runQueue);
        dependencies = new BootedDependencies(runQueue, scheduler);

        debugLogger.Log("Created scheduler with magic shell process");

        Scheduler.Schedule();
    }

    public void HandleException()
    {
        ExceptionCause cause = (ExceptionCause)Hardware.CPU.Registers[CSR.ECause];
        debugLogger.Log($"Handling Exception: {Enum.GetName(cause)}");

        switch (cause)
        {
            case ExceptionCause.SysCall:
                HandleSystemCall();
                Hardware.CPU.Registers[CSR.EPC] += Constants.InstructionSize; // Jump past the syscall instruction
                CheckForPreemption();
                break;
            case ExceptionCause.TimerInterrupt:
                RunQueue.Current.NeedsReschedule = true;
                CheckForPreemption();
                break;
            default: throw new NotImplementedException();
        }

        Hardware.CPU.Registers.PC = Hardware.CPU.Registers[CSR.EPC];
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
