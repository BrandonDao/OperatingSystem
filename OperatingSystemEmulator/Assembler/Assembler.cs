using Assembler.Encoding;
using Assembler.Instructions;
using Assembler.Lexing;
using Assembler.Parsing;

namespace Assembler;

public class Assembler
{
    public static byte[] Assemble(string filePath, uint baseAddress)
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
        Dictionary<string, uint> resolvedLabels = ResolveLabels(instructions, labelToInstructionIndex, baseAddress);

        return InstructionEncoder.Encode(instructions, resolvedLabels, baseAddress);
    }

    private static Dictionary<string, uint> ResolveLabels(List<IInstruction> instructions, Dictionary<string, int> labelToInstructionIndex, uint baseAddress)
    {
        Dictionary<string, uint> resolvedLabels = new(StringComparer.Ordinal);
        Dictionary<int, List<string>> labelsByInstructionIndex = labelToInstructionIndex
            .GroupBy(entry => entry.Value)
            .ToDictionary(group => group.Key, group => group.Select(entry => entry.Key).ToList());

        uint currentAddress = baseAddress;

        for (int instructionIndex = 0; instructionIndex <= instructions.Count; instructionIndex++)
        {
            if (labelsByInstructionIndex.TryGetValue(instructionIndex, out List<string>? labels))
            {
                foreach (string label in labels)
                {
                    resolvedLabels[label] = currentAddress;
                }
            }

            if (instructionIndex < instructions.Count)
            {
                currentAddress = checked(currentAddress + (uint)IInstruction.Size);
            }
        }

        return resolvedLabels;
    }
}
