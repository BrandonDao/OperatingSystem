using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using HardwareEmulator.Utility.DebugLoggers;
using ISA;

namespace HardwareEmulator;

public partial class Hardware
{
    private Memory<byte> currentProgram;

    private readonly HardwareDebugLogger hardwareLogger;
    private readonly CPUDebugLogger cpuLogger;

    public IOperatingSystem? OS { get; private set; }

    public ILogOutput DebugLogOutput { get; }

    public CPU CPU { get; } = new();
    public Memory<byte> Memory { get; } = new byte[Constants.MemorySize];

    // magic: these should be memory mapped values
    public ushort MTime { get; private set; }
    public ushort MTimeCmp { get; set; }

    public Hardware(ILogOutput logOutput)
    {
        DebugLogOutput = logOutput;
        hardwareLogger = new HardwareDebugLogger(this, logOutput);
        cpuLogger = new CPUDebugLogger(this, logOutput);
    }

    public void TickClock()
    {
        MTime++; // unrealistic (magic), but tick timer every clock cycle
        if (MTime >= MTimeCmp)
        {
            hardwareLogger.Log($"mtimer expired; raising interrupt pending flag");
            CPU.GlobalCSRs[GlobalCSR.PendingTimerInterrupt] = 1;
        }

        if (CPU.GlobalCSRs[GlobalCSR.PendingTimerInterrupt] == 1)
        {
            CPU.GlobalCSRs[GlobalCSR.PendingTimerInterrupt] = 0;
            CPU.State = CPUState.Running;
            TriggerException(ExceptionCause.TimerInterrupt);
        }

        switch (CPU.State)
        {
            case CPUState.WaitingForInterrupt:
                cpuLogger.Log($"Waiting for interrupt");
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

        // magic:
        CPU.SetMode(PrivilegeMode.Kernel);
        SetGlobalCSR(GlobalCSR.EVec, 0xBDA0);
        CPU.SetMode(PrivilegeMode.User);

        OS.Boot();
    }

    public void TriggerException(ExceptionCause cause)
    {
        if (OS is null)
        {
            throw new InvalidOperationException("No operating system loaded.");
        }

        CPU.Registers[CSR.ECause] = (ushort)cause;
        hardwareLogger.Log($"Exception triggered: {cause}");

        CPU.Registers[CSR.EPC] = (ushort)(CPU.Registers.PC - Constants.InstructionSize); // Point EPC to the instruction at the time of the exception
        CPU.Registers.PC = CPU.GlobalCSRs[GlobalCSR.EVec];

        OS.HandleException();
    }
}
