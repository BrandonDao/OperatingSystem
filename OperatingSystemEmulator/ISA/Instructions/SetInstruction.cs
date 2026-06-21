using ISA;

namespace ISA.Instructions;

public sealed class SetInstruction(byte register, ushort immediate) : IInstruction
{
    public byte Register { get; } = register;

    public ushort Immediate { get; } = immediate;

    public int SizeInBytes => IInstruction.Size;

    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCodes.SET,
            Register,
            (byte)(Immediate >> 8),
            (byte)(Immediate & 0xFF),
        ];
    }
}