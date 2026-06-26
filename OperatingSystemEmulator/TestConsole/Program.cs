// using System.Reflection;
// using System.Runtime.Loader;
using HardwareEmulator;
using HardwareEmulator.Utility.DebugLoggers;
using PrototypeOS;

namespace TestConsole;

internal class ConsoleLogOutput : ILogOutput
{
    public void Log(DebugLog log)
    {
        Console.Write(log.Header);

        Console.ForegroundColor = log.Source switch
        {
            "CPU" => ConsoleColor.Yellow,
            "Hardware" => ConsoleColor.Green,
            "OS" => ConsoleColor.Cyan,
            "Scheduler" => ConsoleColor.Blue,
            _ => ConsoleColor.White,
        };

        Console.WriteLine(log.Message);
        Console.ForegroundColor = ConsoleColor.White;
    }
}

internal class Program
{
    static void Main()
    {
        Hardware hardware = new(new ConsoleLogOutput());
        IOperatingSystem operatingSystem = PrototypeOS.OperatingSystem.Create(hardware);

        hardware.LoadOperatingSystem(operatingSystem);

        while (true)
        {
            hardware.TickClock();
            Thread.Sleep(50);
        }

        // string operatingSystemAssemblyPath = Path.GetFullPath(
        //     Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "OperatingSystem", "bin", "Debug", "net10.0", "OperatingSystem.dll"));

        // Hardware hardware = new(new ConsoleLogOutput());
        // IOperatingSystem operatingSystem = LoadOperatingSystem(hardware, operatingSystemAssemblyPath);

        // hardware.LoadOperatingSystem(operatingSystem);
        // Console.WriteLine($"Loaded OS: {operatingSystem.GetType().FullName}");

        // byte[] testProgram1 = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Programs", "build", "Test.bin"));
        // byte[] testProgram2 = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Programs", "build", "Test2.bin"));

        // // More magic:
        // hardware.OS?.SpawnProcess(testProgram1);
        // hardware.OS?.SpawnProcess(testProgram2);

        // while (true)
        // {
        //     hardware.ExecuteInstruction();
        // }
    }

    // private static IOperatingSystem LoadOperatingSystem(Hardware hardware, string operatingSystemAssemblyPath, string? operatingSystemTypeName = null)
    // {
    //     if (string.IsNullOrWhiteSpace(operatingSystemAssemblyPath))
    //     {
    //         throw new ArgumentException("An operating system assembly path is required.", nameof(operatingSystemAssemblyPath));
    //     }

    //     string fullPath = Path.GetFullPath(operatingSystemAssemblyPath);

    //     if (!File.Exists(fullPath))
    //     {
    //         throw new FileNotFoundException("The operating system assembly could not be found.", fullPath);
    //     }

    //     Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(fullPath);

    //     Type operatingSystemType = assembly
    //         .GetTypes()
    //         .SingleOrDefault(type =>
    //             typeof(IOperatingSystem).IsAssignableFrom(type)
    //             && !type.IsAbstract
    //             && !type.IsInterface
    //             && (operatingSystemTypeName is null
    //                 || string.Equals(type.FullName, operatingSystemTypeName, StringComparison.Ordinal)
    //                 || string.Equals(type.Name, operatingSystemTypeName, StringComparison.Ordinal)))
    //         ?? throw new InvalidOperationException($"No concrete type implementing {nameof(IOperatingSystem)} was found in '{fullPath}'.");

    //     // Find a static Create(...) method
    //     MethodInfo? createMethod = operatingSystemType
    // .GetMethods(BindingFlags.Public | BindingFlags.Static)
    // .SingleOrDefault(m =>
    //     m.Name == "Create"
    //     && typeof(IOperatingSystem).IsAssignableFrom(m.ReturnType))
    // ?? throw new InvalidOperationException($"Type '{operatingSystemType.FullName}' does not define a suitable static Create method.");

    //     // Prepare arguments for Create(...)
    //     object?[] args = [hardware];

    //     // Invoke Create(...)
    //     object? result = createMethod.Invoke(null, args);

    //     if (result is not IOperatingSystem operatingSystem)
    //     {
    //         throw new InvalidOperationException(
    //             $"Static Create method on '{operatingSystemType.FullName}' did not return an {nameof(IOperatingSystem)}.");
    //     }

    //     return operatingSystem;
    // }
}
