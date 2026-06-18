using HardwareEmulator;
using HardwareEmulator.Enums;
using OperatingSystem;

namespace TestConsole;

internal class Program
{
    static void Main()
    {
        string operatingSystemAssemblyPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "OperatingSystem", "bin", "Debug", "net10.0", "OperatingSystem.dll"));

        Hardware hardware = new(operatingSystemAssemblyPath);
        Console.WriteLine($"Loaded OS: {hardware.OS.GetType().FullName}");

        // Magic:
        hardware.CPU.SetMode(PrivilegeMode.Kernel);
        hardware.SetTrapVector(0xBDA0);
        hardware.CPU.SetMode(PrivilegeMode.User);

        SoftwareMappedRegisters registers = new(hardware.CPU.Registers);

        // ________ Program ________

        hardware.Nop();
        hardware.Set(gpr: 1, value: 5);
        hardware.Increment(gpr: 1);
        hardware.Increment(gpr: 1);
        hardware.Increment(gpr: 1);

        hardware.JumpIfGreaterThan10(1, 0x1000);
        registers.Arguments.SyscallID = (ushort)SyscallID.Dummy;

        hardware.SysCall();
        hardware.Nop();

        // _________________________

        foreach (string message in hardware.DebugLog.Messages)
        {
            Console.WriteLine(message);
        }
    }
}
