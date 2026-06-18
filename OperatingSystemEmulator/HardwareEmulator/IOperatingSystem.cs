namespace HardwareEmulator;

public interface IOperatingSystem
{
    void HandleTrap(Hardware hardware);
}
