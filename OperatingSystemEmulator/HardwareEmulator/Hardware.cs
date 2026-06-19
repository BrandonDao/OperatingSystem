using System.Reflection;
using System.Runtime.Loader;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;

namespace HardwareEmulator;

// Based on 32-bit RISC-V (RV32I)
public partial class Hardware
{
    public IOperatingSystem OS { get; }

    public DebugLogger DebugLogger { get; }

    public CPU CPU { get; } = new();
    public Memory<byte> Memory { get; } = new byte[Constants.MemorySize];

    public Hardware(IOperatingSystem os, ILogOutput logOutput)
    {
        OS = os;
        DebugLogger = new DebugLogger(this, logOutput);
    }

    public Hardware(string operatingSystemAssemblyPath, ILogOutput logOutput)
        : this(LoadOperatingSystem(operatingSystemAssemblyPath), logOutput) { }
    public Hardware(string operatingSystemAssemblyPath, string operatingSystemTypeName, ILogOutput logOutput)
        : this(LoadOperatingSystem(operatingSystemAssemblyPath, operatingSystemTypeName), logOutput) { }


    public void TriggerTrap(TrapCause cause)
    {
        CPU.Registers[CSR.TCause] = (ushort)cause;
        DebugLogger.Log($"Trap triggered: {cause}");

        CPU.Registers[CSR.TPC] = CPU.Registers.PC;
        CPU.Registers.PC = CPU.Registers[CSR.TVec];

        OS.HandleTrap(this);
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
