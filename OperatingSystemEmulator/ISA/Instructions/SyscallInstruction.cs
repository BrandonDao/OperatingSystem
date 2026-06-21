using ISA;

namespace ISA.Instructions;

public sealed class SyscallInstruction : IInstruction
{
    public int SizeInBytes => IInstruction.Size;

    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCode.SYSCALL,
            0xBD,
            0xBD,
            0xBD,
        ];
    }
}