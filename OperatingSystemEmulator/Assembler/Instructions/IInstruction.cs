namespace Assembler.Instructions;

public interface IInstruction
{
    /// <summary>
    /// Size in bytes.
    /// </summary>
    const int Size = 4;

    byte[] Encode(Dictionary<string, ushort> resolvedLabels, ushort instructionAddress);
}
