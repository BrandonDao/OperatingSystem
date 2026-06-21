using System.Collections.Generic;

namespace ISA.Instructions;

public interface IInstruction
{
    /// <summary>
    /// Size in bytes.
    /// </summary>
    const int Size = 4;

    int SizeInBytes { get; }

    byte[] Encode(Dictionary<string, ushort> resolvedLabels);
}