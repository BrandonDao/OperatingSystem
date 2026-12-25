using HardwareEmulator;
using HardwareEmulator.Utility.DebugLoggers;
using PrototypeOS.RunQueues;

namespace PrototypeOS.Schedulers;

public class Scheduler(Hardware hardware, IRunQueue runQueue) : IScheduler
{
    private class SchedulerDebugLogger(Hardware hardware, ILogOutput logOutput) : DebugLogger(hardware, logOutput)
    {
        public override void Log(string message) => base.Log("Scheduler", message);
    }

    private readonly Hardware hardware = hardware;
    private readonly IRunQueue runQueue = runQueue;
    private readonly MappedABIRegisters registers = new(hardware);

    private readonly SchedulerDebugLogger debugLogger = new(hardware, hardware.DebugLogOutput);

    public uint BaseTimeSlice { get; } = 5;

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
        Process previous = runQueue.Current;
        previous.NeedsReschedule = false;

        // Enqueue before dequeuing so that a process running alone gets scheduled again
        if (previous.Status != ProcessStatus.Stopped)
        {
            AddProcess(previous);
        }
        if (runQueue.Count == 0)
        {
            throw new InvalidOperationException("No processes to schedule.");
        }
        runQueue.Current = runQueue.Dequeue();

        runQueue.Current.Status = ProcessStatus.Running;
        hardware.MTimeCmp = hardware.MTime + BaseTimeSlice;
        debugLogger.Log($"Scheduling {runQueue.Current.Name} ({runQueue.Current.PID}) for {BaseTimeSlice} ticks (previous: {previous.Name} ({previous.PID}))");

        if (previous != runQueue.Current)
        {
            ContextSwitch(previous, runQueue.Current);
        }

    }

    public void SetProcessNeedsReschedule(Process process) => process.NeedsReschedule = true;
    private void ContextSwitch(Process previous, Process next)
    {
        previous.SavedContext.SaveFrom(registers);
        next.SavedContext.RestoreTo(registers);
        // magic: (shouldn't have to do this once programs are actually written to memory)
        hardware.SetProgram(next.Program);
        debugLogger.Log($"Context switched from {previous.Name} ({previous.PID}) to {next.Name} ({next.PID})");
    }
}
