using HardwareEmulator;
using HardwareEmulator.Enums;
using HardwareEmulator.Utility;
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
        string operatingSystemAssemblyPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "OperatingSystem", "bin", "Debug", "net10.0", "OperatingSystem.dll"));

        Hardware hardware = new(operatingSystemAssemblyPath, new ConsoleLogOutput());
        Console.WriteLine($"Loaded OS: {hardware.OS.GetType().FullName}");

        // Magic:
        hardware.CPU.SetMode(PrivilegeMode.Kernel);
        hardware.SetCSR(CSR.TVec, 0xBDA0);
        hardware.CPU.SetMode(PrivilegeMode.User);
        // More magic:
        hardware.OS.LoadProgram(hardware,
            program: [
                (byte)Opcode.NOP, 0x00, 0x00, 0x00,
                (byte)Opcode.SET, 0x01, 0x00, 0x05,
                (byte)Opcode.INC, 0x01, 0x00, 0x00,
                (byte)Opcode.JumpIfLT10, 0x01, 0x00, 0x08,
                (byte)Opcode.SET, 0x11, 0x00, (byte)SyscallID.Halt,
                (byte)Opcode.SYSCALL, 0x00, 0x00, 0x00
            ]);

        SoftwareMappedRegisters registers = new(hardware.CPU.Registers);

        while (true)
        {
            hardware.ExecuteInstruction();
        }
    }
}
