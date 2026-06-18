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
    public ushort[] Memory { get; } = new ushort[Constants.MemorySize];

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
        CPU.Registers.TCause = cause;
        DebugLog.Log($"Trap triggered: {cause}");

        CPU.Registers.TPC = CPU.Registers.PC;
        CPU.Registers.PC = CPU.Registers.TVec;

        OS.HandleTrap(this);
    }

    public void SetTrapVector(ushort vector)
    {
        if (CPU.Mode == PrivilegeMode.User)
        {
            throw new NotImplementedException("Trap for user mode access of TVec is not implemented");
        }

        CPU.Registers.TVec = vector;
    }

    public void Set(byte gpr, ushort value)
    {
        CPU.Registers[gpr] = value;
        DebugLog.Log($"x{gpr} set to {value}");
        CPU.Registers.PC++;
    }
    public void Increment(byte gpr)
    {
        CPU.Registers[gpr]++;
        DebugLog.Log($"x{gpr} incremented; is now {CPU.Registers[gpr]}");
        CPU.Registers.PC++;
    }
    public void JumpIfGreaterThan10(byte gprConditionIndex, ushort jumpAddress)
    {
        if (CPU.Registers[gprConditionIndex] > 10)
        {
            DebugLog.Log($"Jumping to {jumpAddress} because x{gprConditionIndex} is greater than 10");
            CPU.Registers.PC = jumpAddress;
        }
        else
        {
            DebugLog.Log($"Not jumping because x{gprConditionIndex} is not greater than 10");
            CPU.Registers.PC++;
        }
    }
    public void Nop()
    {
        DebugLog.Log("NOP executed");
        CPU.Registers.PC++;
    }
    public void SysCall()
    {
        TriggerTrap(TrapCause.SysCall);
        CPU.Registers.PC++;
    }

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
