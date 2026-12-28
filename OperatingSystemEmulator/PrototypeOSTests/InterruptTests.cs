using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Paging;
using ISA;

namespace PrototypeOSTests;

public class InterruptTests
{
    /// <summary>
    /// Does nothing on an exception, so that tests can look at what the hardware saved.
    /// </summary>
    private class IdleOperatingSystem(Hardware hardware) : IOperatingSystem
    {
        public Hardware Hardware { get; } = hardware;
        public Page[] MemMap { get; } = [];

        public static IOperatingSystem Create(Hardware hardware) => new IdleOperatingSystem(hardware);
        public void Boot() { }
        public void HandleException() { }
    }

    private static Hardware CreateHardware()
    {
        Hardware hardware = new(new DummyLogOutput());
        hardware.LoadOperatingSystem(IdleOperatingSystem.Create(hardware));
        return hardware;
    }

    [Fact]
    public void TimerInterrupt_ResumesAtTheInstructionThatHasNotRunYet()
    {
        Hardware hardware = CreateHardware();
        hardware.CPU.Registers.PC = 0x10;

        hardware.TriggerException(ExceptionCause.TimerInterrupt);

        Assert.Equal(0x10u, hardware.CPU.Registers[CSR.EPC]);
    }

    [Fact]
    public void SysCall_SavesTheAddressOfTheInstructionThatCausedIt()
    {
        Hardware hardware = CreateHardware();
        hardware.CPU.Registers.PC = 0x10;

        hardware.TriggerException(ExceptionCause.SysCall);

        Assert.Equal(0x0Cu, hardware.CPU.Registers[CSR.EPC]);
    }
}
