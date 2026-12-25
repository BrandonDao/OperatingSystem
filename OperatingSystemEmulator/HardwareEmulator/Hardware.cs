using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using HardwareEmulator.Utility.DebugLoggers;
using ISA;

namespace HardwareEmulator;

public partial class Hardware
{
    private Memory<byte> currentProgram;

    private readonly HardwareDebugLogger hardwareLogger;

    public IOperatingSystem? OS { get; private set; }

    public ILogOutput DebugLogOutput { get; }

    public CPU CPU { get; }
    public Memory<byte> Memory { get; } = new byte[Config.MemorySize];

    // magic: these should be memory mapped values
    public uint MTime { get; private set; }
    public uint MTimeCmp { get; set; }

    public Hardware(ILogOutput logOutput)
    {
        DebugLogOutput = logOutput;
        hardwareLogger = new HardwareDebugLogger(this, logOutput);
        CPU = new CPU(this);
    }

    public void TickClock()
    {
        MTime++; // unrealistic (magic), but tick timer every clock cycle
        if (MTime >= MTimeCmp)
        {
            hardwareLogger.Log($"mtimer expired; raising interrupt pending flag");
            CPU.Registers[CSR.PendingTimerInterrupt] = 1;
        }

        if (CPU.Registers[CSR.PendingTimerInterrupt] == 1)
        {
            CPU.Registers[CSR.PendingTimerInterrupt] = 0;
            CPU.State = CPUState.Running;
            TriggerException(ExceptionCause.TimerInterrupt);
        }

        switch (CPU.State)
        {
            case CPUState.WaitingForInterrupt:
                CPU.DebugLogger.Log($"Waiting for interrupt");
                break;
            case CPUState.Running:
                ExecuteInstruction();
                break;

            default: throw new InvalidOperationException("Invalid CPU state.");
        }
    }

    public void SetProgram(byte[] program) => currentProgram = program;

    public void LoadOperatingSystem(IOperatingSystem operatingSystem)
    {
        OS = operatingSystem;
        OS.Boot();
    }

    public void TriggerException(ExceptionCause cause)
    {
        if (OS is null)
        {
            throw new InvalidOperationException("No operating system loaded.");
        }

        CPU.Registers[CSR.ECause] = (uint)cause;
        hardwareLogger.Log($"Exception triggered: {cause}");

        // Exceptions come from the instruction that was just fetched, and PC has already moved past it.
        // Timer interrupts arrive between instructions, so PC already points to the one to resume at.
        CPU.Registers[CSR.EPC] = cause == ExceptionCause.TimerInterrupt
            ? CPU.Registers.PC
            : CPU.Registers.PC - Constants.InstructionSize;
        CPU.Registers.PC = CPU.Registers[CSR.EVec];

        OS.HandleException();
    }
}
