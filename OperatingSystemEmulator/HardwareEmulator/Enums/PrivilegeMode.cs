namespace HardwareEmulator.Enums;

public enum PrivilegeMode : ushort
{
    /// <summary>
    /// For debugging purposes / catching uninitialized states
    /// </summary>
    Invalid = 0,

    Kernel,
    User
}
