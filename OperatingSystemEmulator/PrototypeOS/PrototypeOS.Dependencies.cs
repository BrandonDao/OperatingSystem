using HardwareEmulator;
using PrototypeOS.RunQueues;
using PrototypeOS.Schedulers;

namespace PrototypeOS;

public partial class OperatingSystem : IOperatingSystem
{
    private abstract class OSDependencies
    {
        public abstract IRunQueue RunQueue { get; }
        public abstract IScheduler Scheduler { get; }
    }
    private class PreBootDependencies : OSDependencies
    {
        public override IRunQueue RunQueue => throw new InvalidOperationException("Run queue not initialized. (Was Boot() called?)");
        public override IScheduler Scheduler => throw new InvalidOperationException("Scheduler not initialized (Was Boot() called?)");
    }
    private class BootedDependencies(IRunQueue runQueue, IScheduler scheduler) : OSDependencies
    {
        public override IRunQueue RunQueue { get; } = runQueue;
        public override IScheduler Scheduler { get; } = scheduler;
    }
}
