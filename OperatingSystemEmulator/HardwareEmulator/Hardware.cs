using System.Reflection;
using System.Runtime.Loader;
using HardwareEmulator.Enums;

namespace HardwareEmulator;

// Based on 32-bit RISC-V (RV32I)
public class Hardware
{
    public IOperatingSystem OS { get; }

    public DebugLog DebugLog { get; }

    public CPU CPU { get; } = new();
    public Memory<byte> Memory { get; } = new byte[Constants.MemorySize];

    public Hardware(IOperatingSystem os)
    {
        OS = os;
        DebugLog = new DebugLog(this);
    }

    public Hardware(string operatingSystemAssemblyPath)
        : this(LoadOperatingSystem(operatingSystemAssemblyPath)) { }
    public Hardware(string operatingSystemAssemblyPath, string operatingSystemTypeName)
        : this(LoadOperatingSystem(operatingSystemAssemblyPath, operatingSystemTypeName)) { }


    public void TriggerTrap(TrapCause cause)
    {
        CPU.Registers[CSR.TCause] = (ushort)cause;
        DebugLog.Log($"Trap triggered: {cause}");

        CPU.Registers[CSR.TPC] = CPU.Registers.PC;
        CPU.Registers.PC = CPU.Registers[CSR.TVec];

        OS.HandleTrap(this);
    }

    public void ExecuteInstruction()
    {
        ushort pc = CPU.Registers.PC;
        Opcode opCode = (Opcode)Memory.Span[pc];

        switch (opCode)
        {
            case Opcode.NOP:
                Nop();
                break;

            case Opcode.SET:
                Set(gpr: (GPR)Memory.ReadI8(pc + 1),
                    value: Memory.ReadI16(pc + 2));
                break;

            case Opcode.INC:
                Increment(gpr: (GPR)Memory.ReadI8(pc + 1));
                break;

            case Opcode.SYSCALL:
                SysCall();
                break;

            case Opcode.JumpIfLT10:
                JumpIfLT10(
                    condition: (GPR)Memory.ReadI8(pc + 1),
                    jumpAddress: Memory.ReadI16(pc + 2)
                );
                break;
        }

        CPU.Registers.PC += Constants.InstructionSize;
    }



    public void SetCSR(CSR csr, ushort value)
    {
        DebugLog.Log($"Attempting to set CSR {csr} to {value:X4}");
        if (CPU.Mode == PrivilegeMode.User)
        {
            TriggerTrap(TrapCause.IllegalInstruction);
        }
        CPU.Registers[csr] = value;
    }

    public void Set(GPR gpr, ushort value)
    {
        CPU.Registers[gpr] = value;
        DebugLog.Log($"x{gpr} set to {value:X4}");
    }
    public void Increment(GPR gpr)
    {
        CPU.Registers[gpr]++;
        DebugLog.Log($"x{gpr} incremented; is now {CPU.Registers[gpr]:X4}");
    }
    public void JumpIfLT10(GPR condition, ushort jumpAddress)
    {
        if (CPU.Registers[condition] < 10)
        {
            DebugLog.Log($"Jumping to {jumpAddress:X4} because x{condition} is less than 10");
            CPU.Registers.PC = (ushort)(jumpAddress - Constants.InstructionSize); // Adjust for the next instruction
        }
        else
        {
            DebugLog.Log($"Not jumping because x{condition} is not less than 10");
        }
    }
    public void Nop() => DebugLog.Log("NOP executed");
    public void SysCall() => TriggerTrap(TrapCause.SysCall);

    private static IOperatingSystem LoadOperatingSystem(string operatingSystemAssemblyPath, string? operatingSystemTypeName = null)
    {
        if (string.IsNullOrWhiteSpace(operatingSystemAssemblyPath))
        {
            throw new ArgumentException("An operating system assembly path is required.", nameof(operatingSystemAssemblyPath));
        }

        string fullPath = Path.GetFullPath(operatingSystemAssemblyPath);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("The operating system assembly could not be found.", fullPath);
        }

        Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(fullPath);

        Type operatingSystemType = assembly
            .GetTypes()
            .SingleOrDefault(type =>
                typeof(IOperatingSystem).IsAssignableFrom(type) &&
                !type.IsAbstract &&
                !type.IsInterface &&
                (operatingSystemTypeName is null
                    || string.Equals(type.FullName, operatingSystemTypeName, StringComparison.Ordinal)
                    || string.Equals(type.Name, operatingSystemTypeName, StringComparison.Ordinal)))
            ?? throw new InvalidOperationException($"No concrete type implementing {nameof(IOperatingSystem)} was found in '{fullPath}'.");

        if (Activator.CreateInstance(operatingSystemType) is not IOperatingSystem operatingSystem)
        {
            throw new InvalidOperationException($"Type '{operatingSystemType.FullName}' could not be created as an {nameof(IOperatingSystem)}.");
        }

        return operatingSystem;
    }
}
