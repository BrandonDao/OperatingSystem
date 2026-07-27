using HardwareEmulator;

namespace PrototypeOS.Memory;

public partial class BuddyAllocator : IPageAllocator
{
    public class DebugLogger(IOperatingSystem os)
        : HardwareEmulator.Utility.DebugLoggers.DebugLogger(os.Hardware, os.Hardware.DebugLogOutput)
    {
        public override void Log(string message) => base.Log(source: "BuddyAllocator", message);
    }
}