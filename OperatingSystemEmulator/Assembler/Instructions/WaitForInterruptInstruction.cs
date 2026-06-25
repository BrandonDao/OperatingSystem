using ISA;

namespace Assembler.Instructions;

public sealed class WaitForInterruptInstruction : IInstruction
{
    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCode.WFI,
            0xBD,
            0xBD,
            0xBD,
        ];
    }
}
