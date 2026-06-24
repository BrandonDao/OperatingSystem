using ISA;

namespace Assembler.Instructions;

public sealed class IncInstruction(byte register) : IInstruction
{
    public byte Register { get; } = register;

    public byte[] Encode(Dictionary<string, ushort> resolvedLabels)
    {
        _ = resolvedLabels;

        return [
            (byte)OpCode.INC,
            Register,
            0xBD,
            0xBD,
        ];
    }
}
