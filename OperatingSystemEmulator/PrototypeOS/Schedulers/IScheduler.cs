using HardwareEmulator;
using PrototypeOS.RunQueues;

namespace PrototypeOS.Schedulers;

public interface IScheduler
{
    public ushort BaseTimeSlice { get; }

    public static abstract IScheduler Create(Hardware hardware, IRunQueue runQueue);

    public void AddProcess(Process process);
    public void Schedule();

    public void SetProcessNeedsReschedule(Process process);
}
