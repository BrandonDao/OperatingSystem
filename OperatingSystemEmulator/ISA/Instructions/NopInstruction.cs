using ISA;

namespace ISA.Instructions;

public sealed class NopInstruction : IInstruction
{
    public int SizeInBytes => IInstruction.Size;

    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCodes.NOP,
            0xBD,
            0xBD,
            0xBD,
        ];
    }
}