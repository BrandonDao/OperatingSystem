using ISA;

namespace ISA.Instructions;

public sealed class IncInstruction(byte register) : IInstruction
{
    public byte Register { get; } = register;

    public int SizeInBytes => IInstruction.Size;

    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCodes.INC,
            Register,
            0xBD,
            0xBD,
        ];
    }
}