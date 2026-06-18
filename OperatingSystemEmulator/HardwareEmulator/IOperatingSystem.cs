namespace HardwareEmulator;

public interface IOperatingSystem
{
    void HandleTrap(Hardware hardware);

    // Magic:
    void LoadProgram(Hardware hardware, byte[] program);
}
