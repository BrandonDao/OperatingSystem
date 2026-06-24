using Assembler.Instructions;

namespace Assembler.Encoding;

public static class InstructionEncoder
{
    public static byte[] Encode(List<IInstruction> instructions, Dictionary<string, ushort> resolvedLabels)
    {
        byte[] encoded = new byte[instructions.Count * IInstruction.Size];

        for (int index = 0; index < instructions.Count; index++)
        {
            byte[] instructionBytes = instructions[index].Encode(resolvedLabels);

            if (instructionBytes.Length != IInstruction.Size)
            {
                throw new InvalidOperationException($"Instruction at index {index} encoded to {instructionBytes.Length} bytes instead of {IInstruction.Size}.");
            }

            Buffer.BlockCopy(instructionBytes, 0, encoded, index * IInstruction.Size, IInstruction.Size);
        }

        return encoded;
    }
}
