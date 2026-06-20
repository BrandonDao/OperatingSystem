namespace HardwareEmulator;

public interface IOperatingSystem
{
    static abstract IOperatingSystem Create(Hardware hardware);

    void HandleTrap();

    // Magic:
    void SpawnProcess(byte[] program);
}
