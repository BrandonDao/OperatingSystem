using HardwareEmulator;
using HardwareEmulator.Enums;

namespace OperatingSystem;

public class SoftwareMappedRegisters(Registers registers)
{
    public class ArgumentRegisters(Registers registers)
    {
        public const int Count = 8;
        private const int HardwareStartIndex = 10;


        public ushort this[int index]
        {
            get => registers[HardwareStartIndex + index];
            set => registers[HardwareStartIndex + index] = value;
        }

        public ushort ReturnVal
        {
            get => registers[HardwareStartIndex + 0];
            set => registers[HardwareStartIndex + 0] = value;
        }
        public ushort SyscallID
        {
            get => registers[HardwareStartIndex + Count - 1];
            set => registers[HardwareStartIndex + Count - 1] = value;
        }
    }

    private readonly Registers registers = registers;

    public ArgumentRegisters Arguments { get; } = new ArgumentRegisters(registers);

    // Forwarding Properties
    public ushort this[int index] { get => registers[index]; set => registers[index] = value; }
    public ushort KProcessPtr { get => registers.KProcessPtr; set => registers.KProcessPtr = value; }
    public ushort PC { get => registers.PC; set => registers.PC = value; }
    public ushort TPC { get => registers.TPC; set => registers.TPC = value; }
    public ushort TVec { get => registers.TVec; set => registers.TVec = value; }
    public TrapCause TCause { get => registers.TCause; set => registers.TCause = value; }
}
