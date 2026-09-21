using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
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
    public void SavedContexts_AreIndependentBetweenProcesses()
    {
        Process a = new((PID)1, (PID)1, "a", []);
        Process b = new((PID)2, (PID)2, "b", []);

        a.SavedContext[(GPR)ABIRegister.a0] = 111;
        b.SavedContext[(GPR)ABIRegister.a0] = 222;

        Assert.Equal(111u, a.SavedContext[(GPR)ABIRegister.a0]);
        Assert.Equal(222u, b.SavedContext[(GPR)ABIRegister.a0]);
    }

    [Fact]
    public void SavedContext_IsIndependentOfTheHardwareRegisterFile()
    {
        Hardware hardware = CreateHardware();
        Process process = new((PID)1, (PID)1, "a", []);

        hardware.CPU.Registers[GPR.x10] = 555;
        process.SavedContext[GPR.x10] = 111;

        Assert.Equal(555u, hardware.CPU.Registers[GPR.x10]);
        Assert.Equal(111u, process.SavedContext[GPR.x10]);
    }

    [Fact]
    public void SaveFrom_ThenMutatingTheLiveRegisters_LeavesTheSavedContextAlone()
    {
        Hardware hardware = CreateHardware();
        MappedABIRegisters live = new(hardware);
        SavedContext saved = new();

        live.PC = 0x40;
        live[GPR.x5] = 123;
        live[CSR.EPC] = 0x80;

        saved.SaveFrom(live);
        live[GPR.x5] = 999;

        Assert.Equal(0x40u, saved.PC);
        Assert.Equal(123u, saved[GPR.x5]);
        Assert.Equal(0x80u, saved[CSR.EPC]);
    }

    [Fact]
    public void RestoreTo_PutsEveryGPRBackOnTheLiveRegisters()
    {
        Hardware hardware = CreateHardware();
        MappedABIRegisters live = new(hardware);
        SavedContext saved = new();

        for (int i = 1; i < Constants.GPRCount; i++)
        {
            saved[(GPR)i] = (uint)(0x100 + i);
        }

        saved.RestoreTo(live);

        for (int i = 1; i < Constants.GPRCount; i++)
        {
            Assert.Equal((uint)(0x100 + i), live[(GPR)i]);
        }
    }

    [Fact]
    public void SavedContext_HasNoSlotForGlobalCSRs()
    {
        SavedContext saved = new();

        Assert.Throws<ArgumentOutOfRangeException>(() => saved[CSR.EVec]);
        Assert.Throws<ArgumentOutOfRangeException>(() => saved[CSR.PendingTimerInterrupt] = 1);
    }

    [Fact]
    public void RestoreTo_LeavesGlobalCSRsUntouched()
    {
        Hardware hardware = CreateHardware();
        MappedABIRegisters live = new(hardware);
        SavedContext saved = new();

        live[CSR.EVec] = 0xBDA0;
        saved.SaveFrom(live);
        saved.RestoreTo(live);

        Assert.Equal(0xBDA0u, live[CSR.EVec]);
    }

    [Fact]
    public void SavedContext_IgnoresWritesToX0()
    {
        SavedContext saved = new();
        saved[GPR.Zero] = 42;

        Assert.Equal(0u, saved[GPR.Zero]);
    }

    [Fact]
    public void SavedContext_CanBeBackedByASliceOfSharedStorage()
    {
        // the seam for moving save areas into emulated memory later
        Memory<byte> memory = new byte[SavedContext.Layout.Size * 4];
        SavedContext first = new(memory[..SavedContext.Layout.Size]);
        SavedContext second = new(memory.Slice(SavedContext.Layout.Size, SavedContext.Layout.Size));

        first[GPR.x5] = 111;
        second[GPR.x5] = 222;

        Assert.Equal(111u, first[GPR.x5]);
        Assert.Equal(222u, second[GPR.x5]);
        // the slice really is a window onto the shared buffer, at the offset it was cut at
        Assert.Equal(222u, memory.ReadI32(SavedContext.Layout.Size + SavedContext.Layout.OffsetOf(GPR.x5)));
    }

    [Fact]
    public void SavedContext_RejectsStorageTooSmallForTheLayout()
        => Assert.Throws<ArgumentException>(() => new SavedContext(new byte[SavedContext.Layout.Size - 1]));

    [Fact]
    public void Schedule_SavesTheOutgoingProcessContextAndRestoresTheIncomingOne()
    {
        Hardware hardware = CreateHardware();
        Process first = new((PID)1, (PID)1, "first", []);
        Process second = new((PID)2, (PID)2, "second", []);

        second.SavedContext[GPR.x10] = 222;
        second.SavedContext[CSR.EPC] = 0x80;

        IRunQueue runQueue = RRRunQueue.Create(first);
        IScheduler scheduler = CreateSettledScheduler(hardware, runQueue, second);

        hardware.CPU.Registers[GPR.x10] = 111;
        hardware.CPU.Registers[CSR.EPC] = 0x40;

        scheduler.Schedule();

        Assert.Equal(second, runQueue.Current);
        // the outgoing process' live state was saved
        Assert.Equal(111u, first.SavedContext[GPR.x10]);
        Assert.Equal(0x40u, first.SavedContext[CSR.EPC]);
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
        Assert.Equal(222u, second.SavedContext[GPR.x10]);
    }
}
