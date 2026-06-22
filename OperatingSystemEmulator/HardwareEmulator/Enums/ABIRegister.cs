using ISA;

namespace HardwareEmulator.Enums;

public enum ABIRegister : byte
{
    RetAddress = GPR.x1,
    StackPointer = GPR.x2,

    a0 = GPR.x10,
    a1 = GPR.x11,
    a2 = GPR.x12,
    a3 = GPR.x13,
    a4 = GPR.x14,
    a5 = GPR.x15,
    a6 = GPR.x16,
    a7 = GPR.x17,
    ReturnValue = a0,
    SyscallID = a7
}
