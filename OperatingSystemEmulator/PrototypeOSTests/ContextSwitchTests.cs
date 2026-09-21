using HardwareEmulator;
using HardwareEmulator.Enums;
using ISA;
using PrototypeOS;
using PrototypeOS.RunQueues;
using PrototypeOS.Schedulers;

namespace PrototypeOSTests;

public class ContextSwitchTests
{
    private static Hardware CreateHardware() => new(new DummyLogOutput());

    /// <summary>
    /// <see cref="RRRunQueue.Create"/> leaves the initial process both as <c>Current</c> and in the
    /// queue, so the first <c>Schedule()</c> re-selects it and does not context switch. Burn that
    /// call here so the tests below start from a settled queue.
    /// </summary>
    private static IScheduler CreateSettledScheduler(Hardware hardware, IRunQueue runQueue, Process next)
    {
        IScheduler scheduler = Scheduler.Create(hardware, runQueue);
        scheduler.AddProcess(next);
        scheduler.Schedule();
        return scheduler;
    }

    [Fact]
    public void ProcessRegisters_AreIndependentBetweenProcesses()
    {
        Process a = new((PID)1, (PID)1, "a", []);
        Process b = new((PID)2, (PID)2, "b", []);

        a.Registers[ABIRegister.a0] = 111;
        b.Registers[ABIRegister.a0] = 222;

        Assert.Equal(111u, a.Registers[ABIRegister.a0]);
        Assert.Equal(222u, b.Registers[ABIRegister.a0]);
    }

    [Fact]
    public void ProcessRegisters_AreIndependentOfTheHardwareRegisterFile()
    {
        Hardware hardware = CreateHardware();
        Process process = new((PID)1, (PID)1, "a", []);

        hardware.CPU.Registers[GPR.x10] = 555;
        process.Registers[ABIRegister.a0] = 111;

        Assert.Equal(555u, hardware.CPU.Registers[GPR.x10]);
        Assert.Equal(111u, process.Registers[ABIRegister.a0]);
    }

    [Fact]
    public void Copy_MovesValuesIntoTheTargetWithoutAliasingTheSource()
    {
        Hardware hardware = CreateHardware();
        MappedABIRegisters live = new(hardware);
        MappedABIRegisters saved = MappedABIRegisters.CreateDetached();

        live.PC = 0x40;
        live[GPR.x5] = 123;
        live[CSR.EPC] = 0x80;

        MappedABIRegisters.Copy(source: live, target: saved);
        live[GPR.x5] = 999;

        Assert.Equal(0x40u, saved.PC);
        Assert.Equal(123u, saved[GPR.x5]);
        Assert.Equal(0x80u, saved[CSR.EPC]);
    }

    [Fact]
    public void Copy_LeavesGlobalCSRsAlone()
    {
        Hardware hardware = CreateHardware();
        MappedABIRegisters live = new(hardware);
        MappedABIRegisters saved = MappedABIRegisters.CreateDetached();

        live[CSR.EVec] = 0xBDA0;
        MappedABIRegisters.Copy(source: live, target: saved);

        // the global CSR survived the save...
        Assert.Equal(0xBDA0u, live[CSR.EVec]);
        // ...and was never written into the per-process save area
        Assert.Throws<InvalidOperationException>(() => saved[CSR.EVec]);
    }

    [Fact]
    public void Copy_DoesNotWriteToX0()
    {
        MappedABIRegisters saved = MappedABIRegisters.CreateDetached();
        saved[GPR.Zero] = 42;

        Assert.Equal(0u, saved[GPR.Zero]);
    }

    [Fact]
    public void Schedule_SavesTheOutgoingProcessRegistersAndRestoresTheIncomingOnes()
    {
        Hardware hardware = CreateHardware();
        Process first = new((PID)1, (PID)1, "first", []);
        Process second = new((PID)2, (PID)2, "second", []);

        second.Registers[ABIRegister.a0] = 222;
        second.Registers[CSR.EPC] = 0x80;

        IRunQueue runQueue = RRRunQueue.Create(first);
        IScheduler scheduler = CreateSettledScheduler(hardware, runQueue, second);

        hardware.CPU.Registers[GPR.x10] = 111;
        hardware.CPU.Registers[CSR.EPC] = 0x40;

        scheduler.Schedule();

        Assert.Equal(second, runQueue.Current);
        // the outgoing process' live state was saved
        Assert.Equal(111u, first.Registers[ABIRegister.a0]);
        Assert.Equal(0x40u, first.Registers[CSR.EPC]);
        // the incoming process' saved state is now live
        Assert.Equal(222u, hardware.CPU.Registers[GPR.x10]);
        Assert.Equal(0x80u, hardware.CPU.Registers[CSR.EPC]);
    }

    [Fact]
    public void Schedule_RoundTripRestoresTheOriginalProcessRegisters()
    {
        Hardware hardware = CreateHardware();
        Process first = new((PID)1, (PID)1, "first", []);
        Process second = new((PID)2, (PID)2, "second", []);

        IRunQueue runQueue = RRRunQueue.Create(first);
        IScheduler scheduler = CreateSettledScheduler(hardware, runQueue, second);

        hardware.CPU.Registers[GPR.x10] = 111;
        scheduler.Schedule();

        hardware.CPU.Registers[GPR.x10] = 222;
        scheduler.Schedule();

        Assert.Equal(first, runQueue.Current);
        Assert.Equal(111u, hardware.CPU.Registers[GPR.x10]);
        Assert.Equal(222u, second.Registers[ABIRegister.a0]);
    }
}
