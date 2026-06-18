namespace HardwareEmulator.Enums;

public enum ArgumentRegister : byte
{
    a0 = 10,
    a1 = 11,
    a2 = 12,
    a3 = 13,
    a4 = 14,
    a5 = 15,
    a6 = 16,
    a7 = 17,
    ReturnValue = a0,
    SyscallID = a7
}
