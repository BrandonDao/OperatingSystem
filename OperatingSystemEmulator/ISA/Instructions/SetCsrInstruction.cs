using ISA;

namespace ISA.Instructions;

public sealed class SetCsrInstruction(byte csrIndex, ushort immediate) : IInstruction
{
    public byte CsrIndex { get; } = csrIndex;

    public ushort Immediate { get; } = immediate;

    public int SizeInBytes => IInstruction.Size;

    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCodes.SETCSR,
            CsrIndex,
            (byte)(Immediate >> 8),
            (byte)(Immediate & 0xFF),
        ];
    }
}