using ISA;

namespace Assembler.Instructions;

public sealed class NopInstruction : IInstruction
{
    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCode.NOP,
            0xBD,
            0xBD,
            0xBD,
        ];
    }
}
