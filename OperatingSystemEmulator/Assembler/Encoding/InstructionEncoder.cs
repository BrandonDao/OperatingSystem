using Assembler.Instructions;

namespace Assembler.Encoding;

public static class InstructionEncoder
{
    public static byte[] Encode(List<IInstruction> instructions, Dictionary<string, ushort> resolvedLabels, ushort baseAddress)
    {
        byte[] encoded = new byte[instructions.Count * IInstruction.Size];
        int currentAddress = baseAddress;

        for (int index = 0; index < instructions.Count; index++)
        {
            byte[] instructionBytes = instructions[index].Encode(resolvedLabels, (ushort)currentAddress);

            if (instructionBytes.Length != IInstruction.Size)
            {
                throw new InvalidOperationException($"Instruction at index {index} encoded to {instructionBytes.Length} bytes instead of {IInstruction.Size}.");
            }

            Buffer.BlockCopy(instructionBytes, 0, encoded, index * IInstruction.Size, IInstruction.Size);
            currentAddress = checked(currentAddress + IInstruction.Size);
        }

        return encoded;
    }
}
