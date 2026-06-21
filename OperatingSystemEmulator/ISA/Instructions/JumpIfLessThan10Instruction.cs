using ISA;

namespace ISA.Instructions;

public sealed class JumpIfLessThan10Instruction(byte register, string label) : IInstruction
{
    public byte Register { get; } = register;

    public string Label { get; } = label;

    public int SizeInBytes => IInstruction.Size;

    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        if (!resolvedLabels.TryGetValue(Label, out ushort address))
        {
            throw new InvalidOperationException($"Unknown label '{Label}'.");
        }

        return [
            (byte)OpCodes.JLT10,
            Register,
            (byte)(address >> 8),
            (byte)(address & 0xFF),
        ];
    }
}