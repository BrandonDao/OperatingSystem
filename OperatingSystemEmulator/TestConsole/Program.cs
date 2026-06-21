using System.Reflection;
using System.Runtime.Loader;
using HardwareEmulator;
using HardwareEmulator.Utility;
using ISA;
using OperatingSystem;

namespace TestConsole;

internal class ConsoleLogOutput : ILogOutput
{
    public void Log(string message) => Console.WriteLine(message);
}

internal class Program
{
    static void Main()
    {
        string operatingSystemAssemblyPath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "OperatingSystem", "bin", "Debug", "net10.0", "OperatingSystem.dll"));

        Hardware hardware = new(new ConsoleLogOutput());
        IOperatingSystem operatingSystem = LoadOperatingSystem(hardware, operatingSystemAssemblyPath);

        hardware.LoadOperatingSystem(operatingSystem);
        Console.WriteLine($"Loaded OS: {operatingSystem.GetType().FullName}");

        // More magic:
        hardware.OS?.SpawnProcess(
            program: [
                (byte)OpCode.NOP, 0x00, 0x00, 0x00,
                (byte)OpCode.SET, 0x01, 0x00, 0x05,
                (byte)OpCode.INC, 0x01, 0x00, 0x00,
                (byte)OpCode.JLT10, 0x01, 0x00, 0x08,
                (byte)OpCode.SET, 0x11, 0x00, (byte)SyscallID.Halt,
                (byte)OpCode.SYSCALL, 0x00, 0x00, 0x00
            ]);
        hardware.OS?.SpawnProcess(
            program: [  // Hardcoded with 0xF0 as the base address
                (byte)OpCode.SET, 0x01, 0x00, 0x05,
                (byte)OpCode.INC, 0x01, 0x00, 0x00,
                (byte)OpCode.NOP, 0x00, 0x00, 0x00,
                (byte)OpCode.NOP, 0x00, 0x00, 0x00,
                (byte)OpCode.NOP, 0x00, 0x00, 0x00,
                (byte)OpCode.JLT10, 0x01, 0x00, 0xF4,
                (byte)OpCode.SET, 0x11, 0x00, (byte)SyscallID.Halt,
                (byte)OpCode.SYSCALL, 0x00, 0x00, 0x00
            ]);

        while (true)
        {
            hardware.ExecuteInstruction();
        }
    }

    private static IOperatingSystem LoadOperatingSystem(Hardware hardware, string operatingSystemAssemblyPath, string? operatingSystemTypeName = null)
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
                typeof(IOperatingSystem).IsAssignableFrom(type)
                && !type.IsAbstract
                && !type.IsInterface
                && (operatingSystemTypeName is null
                    || string.Equals(type.FullName, operatingSystemTypeName, StringComparison.Ordinal)
                    || string.Equals(type.Name, operatingSystemTypeName, StringComparison.Ordinal)))
            ?? throw new InvalidOperationException($"No concrete type implementing {nameof(IOperatingSystem)} was found in '{fullPath}'.");

        // Find a static Create(...) method
        MethodInfo? createMethod = operatingSystemType
    .GetMethods(BindingFlags.Public | BindingFlags.Static)
    .SingleOrDefault(m =>
        m.Name == "Create"
        && typeof(IOperatingSystem).IsAssignableFrom(m.ReturnType))
    ?? throw new InvalidOperationException($"Type '{operatingSystemType.FullName}' does not define a suitable static Create method.");

        // Prepare arguments for Create(...)
        object?[] args = [hardware];

        // Invoke Create(...)
        object? result = createMethod.Invoke(null, args);

        if (result is not IOperatingSystem operatingSystem)
        {
            throw new InvalidOperationException(
                $"Static Create method on '{operatingSystemType.FullName}' did not return an {nameof(IOperatingSystem)}.");
        }

        return operatingSystem;
    }
}
