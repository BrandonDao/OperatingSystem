using ISA;

namespace HardwareEmulator.Enums;

public enum MiscRegister : byte
{
    RetAddress = GPR.x1,
    StackPointer = GPR.x2,
    ProcessPointer = GPR.x4,
}
