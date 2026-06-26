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
    private readonly MappedABIRegisters registers = new(hardware.CPU.Registers);

    private readonly SchedulerDebugLogger debugLogger = new(hardware, hardware.DebugLogOutput);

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
        debugLogger.Log($"Scheduling {runQueue.Current.Name} ({runQueue.Current.PID}) with time slice {BaseTimeSlice} ... previous was {previous.Name} ({previous.PID}) ");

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
        debugLogger.Log($"Context switched from {previous.Name} ({previous.PID}) to {next.Name} ({next.PID})");
    }
}
