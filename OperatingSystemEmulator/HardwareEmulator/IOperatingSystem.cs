namespace HardwareEmulator;

public interface IOperatingSystem
{
    static abstract IOperatingSystem Create(Hardware hardware);

    void HandleException();

    void Boot();
}
