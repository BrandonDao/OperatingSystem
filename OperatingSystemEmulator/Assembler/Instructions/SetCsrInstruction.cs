using ISA;

namespace Assembler.Instructions;

public sealed class SetCsrInstruction(byte csrIndex, ushort immediate) : IInstruction
{
    public byte CsrIndex { get; } = csrIndex;

    public ushort Immediate { get; } = immediate;

    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCode.SETGCSR,
            CsrIndex,
            (byte)(Immediate >> 8),
            (byte)(Immediate & 0xFF),
        ];
    }
}
