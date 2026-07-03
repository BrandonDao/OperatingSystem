using System.Buffers.Binary;
using Assembler.Instructions;
using Assembler.Lexing;
using ISA;

namespace Assembler.Parsing;

public static class Parser
{
    public static (List<IInstruction> instructions, Dictionary<string, int> labelToInstructionIndex) Parse(List<Token> tokens)
    {
        List<IInstruction> instructions = [];
        Dictionary<string, int> labelToInstructionIndex = new(StringComparer.Ordinal);

        foreach (IGrouping<int, Token> lineTokens in tokens.GroupBy(token => token.Line))
        {
            List<Token> line = lineTokens.ToList();
            int position = 0;

            while (position < line.Count && line[position].Type == TokenType.Label)
            {
                string label = line[position].Value;

                if (labelToInstructionIndex.ContainsKey(label))
                {
                    throw new FormatException($"Line {line[position].Line}: duplicate label '{label}'.");
                }

                labelToInstructionIndex[label] = instructions.Count;
                position++;
            }

            if (position >= line.Count)
            {
                continue;
            }

            Token mnemonic = Expect(line, ref position, TokenType.Mnemonic, "instruction mnemonic");

            IInstruction instruction = mnemonic.Value.ToUpperInvariant() switch
            {
                "ADDI" => ParseAddI(line, ref position, mnemonic.Line),
                "BEQ" => ParseBranch(line, ref position, mnemonic.Line, Funct3.BEQ),
                "BNE" => ParseBranch(line, ref position, mnemonic.Line, Funct3.BNE),
                "CSRRW" => ParseCsrrw(line, ref position, mnemonic.Line),
                "ECALL" => ParseSysImmediate(line, ref position, mnemonic.Line, Funct12.ECALL),
                "WFI" => ParseSysImmediate(line, ref position, mnemonic.Line, Funct12.WFI),
                _ => throw new FormatException($"Line {mnemonic.Line}: unknown mnemonic '{mnemonic.Value}'."),
            };

            if (position < line.Count)
            {
                throw new FormatException($"Line {line[position].Line}: unexpected token '{line[position].Value}'.");
            }

            instructions.Add(instruction);
        }

        return (instructions, labelToInstructionIndex);
    }

    private static IInstruction ParseAddI(List<Token> line, ref int position, int lineNumber)
    {
        byte rd = ParseRegister(line, ref position, lineNumber);
        byte rs1 = ParseRegister(line, ref position, lineNumber);
        ushort immediate = ParseImmediate(line, ref position, lineNumber);
        EnsureNoOperands(line, position, lineNumber);

        return new ITypeInstruction(OpCode.IALU, Funct3.ADDI, rd, rs1, immediate);
    }

    private static IInstruction ParseBranch(List<Token> line, ref int position, int lineNumber, Funct3 funct3)
    {
        byte rs1 = ParseRegister(line, ref position, lineNumber);
        byte rs2 = ParseRegister(line, ref position, lineNumber);
        Token label = Expect(line, ref position, TokenType.LabelRef, "label reference");
        EnsureNoOperands(line, position, lineNumber);

        return new BranchInstruction(funct3, rs1, rs2, label.Value);
    }

    private static IInstruction ParseCsrrw(List<Token> line, ref int position, int lineNumber)
    {
        byte rd = ParseRegister(line, ref position, lineNumber);
        ushort csr = ParseCsr(line, ref position, lineNumber);
        byte rs1 = ParseRegister(line, ref position, lineNumber);
        EnsureNoOperands(line, position, lineNumber);

        return new ITypeInstruction(OpCode.ISYS, Funct3.CSRRW, rd, rs1, csr);
    }

    private static IInstruction ParseSysImmediate(List<Token> line, ref int position, int lineNumber, Funct12 funct12)
    {
        EnsureNoOperands(line, position, lineNumber);

        return new ITypeInstruction(OpCode.ISYS, Funct3.SYSSPECIAL, 0, 0, (ushort)funct12);
    }


    private static byte ParseRegister(List<Token> line, ref int position, int lineNumber)
    {
        Token token = Expect(line, ref position, TokenType.Register, "register");

        if (!byte.TryParse(token.Value[1..], out byte register) || register > 31)
        {
            throw new FormatException($"Line {lineNumber}: register '{token.Value}' is out of range 0-31.");
        }

        return register;
    }

    private static byte ParseCsr(List<Token> line, ref int position, int lineNumber)
    {
        Token token = Expect(line, ref position, TokenType.CsrName, "CSR name");

        Dictionary<string, byte> csrMap = Config.CsrMapper.Map;

        if (!csrMap.TryGetValue(token.Value, out byte csrIndex))
        {
            throw new FormatException($"Line {lineNumber}: unknown CSR '{token.Value}'.");
        }

        return csrIndex;
    }

    private static ushort ParseImmediate(List<Token> line, ref int position, int lineNumber)
    {
        Token token = Expect(line, ref position, TokenType.Immediate, "immediate");

        int value;

        if (token.Value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            if (!int.TryParse(token.Value[2..], System.Globalization.NumberStyles.HexNumber, null, out value))
            {
                throw new FormatException($"Line {lineNumber}: invalid hexadecimal immediate '{token.Value}'.");
            }
        }
        else if (!int.TryParse(token.Value, out value))
        {
            throw new FormatException($"Line {lineNumber}: invalid immediate '{token.Value}'.");
        }

        if (value is < 0 or > 0x0FFF)
        {
            throw new FormatException($"Line {lineNumber}: immediate '{token.Value}' is out of range 0-4095.");
        }

        return (ushort)value;
    }

    private static Token Expect(List<Token> line, ref int position, TokenType type, string description)
    {
        if (position >= line.Count)
        {
            int lineNumber = line.Count > 0 ? line[^1].Line : 0;
            throw new FormatException($"Line {lineNumber}: expected {description}.");
        }

        Token token = line[position];

        if (token.Type != type)
        {
            throw new FormatException($"Line {token.Line}: expected {description} but found '{token.Value}'.");
        }

        position++;
        return token;
    }

    private static void EnsureNoOperands(List<Token> line, int position, int lineNumber)
    {
        if (position < line.Count)
        {
            throw new FormatException($"Line {lineNumber}: unexpected token '{line[position].Value}'.");
        }
    }

    private static byte[] ToLittleEndianBytes(uint instruction)
    {
        byte[] bytes = new byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, instruction);
        return bytes;
    }

    private sealed record ITypeInstruction(OpCode OpCode, Funct3 Funct3, byte Rd, byte Rs1, ushort Immediate) : IInstruction
    {
        public byte[] Encode(Dictionary<string, ushort> resolvedLabels, ushort instructionAddress)
        {
            if (Immediate > 0x0FFF)
            {
                throw new InvalidOperationException($"Immediate 0x{Immediate:X4} does not fit in the 12-bit I-type field.");
            }

            uint instruction = ((uint)Immediate << 20)
                | ((uint)Rs1 << 15)
                | ((uint)Funct3 << 12)
                | ((uint)Rd << 7)
                | (uint)OpCode;

            return ToLittleEndianBytes(instruction);
        }
    }

    private sealed record BranchInstruction(Funct3 Funct3, byte Rs1, byte Rs2, string Label) : IInstruction
    {
        public byte[] Encode(Dictionary<string, ushort> resolvedLabels, ushort instructionAddress)
        {
            if (!resolvedLabels.TryGetValue(Label, out ushort targetAddress))
            {
                throw new KeyNotFoundException($"Unknown label '{Label}'.");
            }

            int offset = targetAddress - instructionAddress;

            if ((offset & 1) != 0)
            {
                throw new InvalidOperationException($"Label '{Label}' resolved to an unaligned branch offset {offset}.");
            }

            if (offset is < -4096 or > 4094)
            {
                throw new InvalidOperationException($"Label '{Label}' resolved to a branch offset {offset}, which does not fit in the 13-bit B-type field.");
            }

            uint immediate = (uint)offset & 0x1FFF;
            uint instruction = (((immediate >> 12) & 0b1) << 31)
                | (((immediate >> 5) & 0b11_1111) << 25)
                | ((uint)Rs2 << 20)
                | ((uint)Rs1 << 15)
                | ((uint)Funct3 << 12)
                | (((immediate >> 1) & 0b1111) << 8)
                | (((immediate >> 11) & 0b1) << 7)
                | (uint)OpCode.BBRANCH;

            return ToLittleEndianBytes(instruction);
        }
    }
}
