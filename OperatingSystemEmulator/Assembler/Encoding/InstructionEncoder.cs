using Assembler.Instructions;

namespace Assembler.Encoding;

public static class InstructionEncoder
{
    public static byte[] Encode(List<IInstruction> instructions, Dictionary<string, uint> resolvedLabels, uint baseAddress)
    {
        byte[] encoded = new byte[instructions.Count * IInstruction.Size];
        uint currentAddress = baseAddress;

        for (int index = 0; index < instructions.Count; index++)
        {
            byte[] instructionBytes = instructions[index].Encode(resolvedLabels, currentAddress);

            if (instructionBytes.Length != IInstruction.Size)
            {
                throw new InvalidOperationException($"Instruction at index {index} encoded to {instructionBytes.Length} bytes instead of {IInstruction.Size}.");
            }

            Buffer.BlockCopy(instructionBytes, 0, encoded, index * IInstruction.Size, IInstruction.Size);
            currentAddress = checked(currentAddress + (uint)IInstruction.Size);
        }

        return encoded;
    }
}
