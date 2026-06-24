using ISA;

namespace Assembler.Instructions;

public sealed class SyscallInstruction : IInstruction
{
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
