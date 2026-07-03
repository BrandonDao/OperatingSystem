using Assembler.Encoding;
using Assembler.Instructions;
using Assembler.Lexing;
using Assembler.Parsing;

namespace Assembler;

public class Assembler
{
    public static byte[] Assemble(string filePath, ushort baseAddress)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("A source file path is required.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The source file could not be found.", filePath);
        }

        string source = File.ReadAllText(filePath);
        List<Token> tokens = Lexer.Lex(source);
        (List<IInstruction> instructions, Dictionary<string, int> labelToInstructionIndex) = Parser.Parse(tokens);
        Dictionary<string, ushort> resolvedLabels = ResolveLabels(instructions, labelToInstructionIndex, baseAddress);

        return InstructionEncoder.Encode(instructions, resolvedLabels, baseAddress);
    }

    private static Dictionary<string, ushort> ResolveLabels(List<IInstruction> instructions, Dictionary<string, int> labelToInstructionIndex, ushort baseAddress)
    {
        Dictionary<string, ushort> resolvedLabels = new(StringComparer.Ordinal);
        Dictionary<int, List<string>> labelsByInstructionIndex = labelToInstructionIndex
            .GroupBy(entry => entry.Value)
            .ToDictionary(group => group.Key, group => group.Select(entry => entry.Key).ToList());

        int currentAddress = baseAddress;

        for (int instructionIndex = 0; instructionIndex <= instructions.Count; instructionIndex++)
        {
            if (labelsByInstructionIndex.TryGetValue(instructionIndex, out List<string>? labels))
            {
                foreach (string label in labels)
                {
                    resolvedLabels[label] = ToWord(currentAddress, label);
                }
            }

            if (instructionIndex < instructions.Count)
            {
                currentAddress = checked(currentAddress + IInstruction.Size);
            }
        }

        return resolvedLabels;
    }

    private static ushort ToWord(int value, string label)
    {
        if (value is < 0 or > ushort.MaxValue)
        {
            throw new OverflowException($"Label '{label}' resolved to address {value}, which is outside the 16-bit address range.");
        }

        return (ushort)value;
    }
}
