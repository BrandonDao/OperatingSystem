using HardwareEmulator.Paging;

namespace HardwareEmulator;

public interface IOperatingSystem
{
    static abstract IOperatingSystem Create(Hardware hardware);

    // potentially magic? Not sure if this should be here...
    public Hardware Hardware { get; }
    
    public Page[] MemMap { get; }

    void HandleException();

    void Boot();
}
