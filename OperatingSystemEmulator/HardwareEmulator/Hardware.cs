using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
using ISA;

namespace HardwareEmulator;

public partial class Hardware
{
    private Memory<byte> currentProgram;

    public IOperatingSystem? OS { get; private set; }

    public DebugLogger DebugLogger { get; }

    public CPU CPU { get; } = new();
    public Memory<byte> Memory { get; } = new byte[Constants.MemorySize];

    public ushort MTime { get; private set; }
    public ushort MTimeCmp { get; set; }

    public Hardware(ILogOutput logOutput)
    {
        DebugLogger = new DebugLogger(this, logOutput);
    }

    public void TickClock()
    {
        MTime++; // unrealistic (magic), but tick timer every clock cycle
        if (MTime >= MTimeCmp)
        {
            DebugLogger.Log($"mtimer expired; raising interrupt pending flag");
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
                DebugLogger.Log($"CPU: Waiting for interrupt");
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
        DebugLogger.Log($"Exception triggered: {cause}");

        CPU.Registers[CSR.EPC] = (ushort)(CPU.Registers.PC - Constants.InstructionSize); // Point EPC to the instruction at the time of the exception
        CPU.Registers.PC = CPU.GlobalCSRs[GlobalCSR.EVec];

        OS.HandleException();
    }
}
