using HardwareEmulator;

namespace OperatingSystem;

// public class KernelSpace(Hardware hardware, int startAddress)
// {
//     public const int StackSize = Constants.KernelStackSize;
//     public const int Size = 2 + StackSize + IRegisters.TotalCount;

//     public ushort UserSpaceAddress => BackingMemory.Span[0];
//     public ushort UserSpaceSize => BackingMemory.Span[1];



//     public RegisterStates Registers { get; } = new(hardware, startAddress + 2);

//     Memory<ushort> BackingMemory { get; } = new(hardware.Memory, startAddress, Size);
// }

// public class UserSpace(Hardware hardware, int startAddress, int size)
// {
//     public Memory<ushort> BackingMemory { get; } = new(hardware.Memory, startAddress, size);

// }

// public class Process(Hardware hardware, int kernelSpaceAddress, int userSpaceSize)
// {
//     private readonly Hardware hardware = hardware;

//     public KernelSpace KernelSpace { get; } = new(hardware, kernelSpaceAddress);
//     public UserSpace UserSpace { get; } = new UserSpace(
//             hardware,
//             startAddress: kernelSpaceAddress + KernelSpace.Size,
//             size: userSpaceSize);

//     public void SaveState() => CopyRegisters(hardware.CPU.Registers, KernelSpace.Registers);
//     public void LoadState() => CopyRegisters(KernelSpace.Registers, hardware.CPU.Registers);
//     private static void CopyRegisters(IRegisters source, IRegisters destination)
//     {
//         destination.KProcessPtr = source.KProcessPtr;
//         destination.PC = source.PC;
//         destination.TVec = source.TVec;
//         destination.TCause = source.TCause;

//         for (int i = 0; i < Constants.GPRCount; i++)
//         {
//             destination[i] = source[i];
//         }
//     }
// }
