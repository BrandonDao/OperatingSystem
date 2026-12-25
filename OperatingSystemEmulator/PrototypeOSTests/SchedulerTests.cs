using HardwareEmulator;
using PrototypeOS;
using PrototypeOS.RunQueues;
using PrototypeOS.Schedulers;

namespace PrototypeOSTests;

public class SchedulerTests
{
    private static Process CreateProcess(ushort pid) => new((PID)pid, (PID)pid, []);

    private static IScheduler CreateScheduler(Process initialProcess, out IRunQueue runQueue)
    {
        runQueue = RRRunQueue.Create(initialProcess);
        return Scheduler.Create(new Hardware(new DummyLogOutput()), runQueue);
    }

    [Fact]
    public void Schedule_GivesEveryProcessTheSameNumberOfTurns()
    {
        Process[] processes = [CreateProcess(0), CreateProcess(1), CreateProcess(2)];
        IScheduler scheduler = CreateScheduler(processes[0], out IRunQueue runQueue);
        scheduler.AddProcess(processes[1]);
        scheduler.AddProcess(processes[2]);

        List<Process> turns = [];
        for (int i = 0; i < 6; i++)
        {
            scheduler.Schedule();
            turns.Add(runQueue.Current);
        }

        Assert.Equal([processes[1], processes[2], processes[0], processes[1], processes[2], processes[0]], turns);
    }

    [Fact]
    public void Schedule_KeepsRunningAProcessThatIsAlone()
    {
        Process process = CreateProcess(0);
        IScheduler scheduler = CreateScheduler(process, out IRunQueue runQueue);

        scheduler.Schedule();
        scheduler.Schedule();

        Assert.Equal(process, runQueue.Current);
    }

    [Fact]
    public void Schedule_DropsStoppedProcesses()
    {
        Process first = CreateProcess(0);
        Process second = CreateProcess(1);
        IScheduler scheduler = CreateScheduler(first, out IRunQueue runQueue);
        scheduler.AddProcess(second);

        first.Status = ProcessStatus.Stopped;
        scheduler.Schedule();
        scheduler.Schedule();

        Assert.Equal(second, runQueue.Current);
    }
}
