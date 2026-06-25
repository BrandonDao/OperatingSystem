using Assembler.Instructions;
using Assembler.Lexing;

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
                "NOP" => ParseNop(line, ref position, mnemonic.Line),
                "SET" => ParseSet(line, ref position, mnemonic.Line),
                "INC" => ParseInc(line, ref position, mnemonic.Line),
                "SYSCALL" => ParseSyscall(line, ref position, mnemonic.Line),
                "SETCSR" => ParseSetCsr(line, ref position, mnemonic.Line),
                "JLT10" => ParseJumpIfLessThan10(line, ref position, mnemonic.Line),
                "WFI" => ParseWaitForInterrupt(line, ref position, mnemonic.Line),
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

    private static NopInstruction ParseNop(List<Token> line, ref int position, int lineNumber)
    {
        EnsureNoOperands(line, position, lineNumber);
        return new NopInstruction();
    }

    private static SetInstruction ParseSet(List<Token> line, ref int position, int lineNumber)
    {
        byte register = ParseRegister(line, ref position, lineNumber);
        ushort immediate = ParseImmediate(line, ref position, lineNumber);
        return new SetInstruction(register, immediate);
    }

    private static IncInstruction ParseInc(List<Token> line, ref int position, int lineNumber)
    {
        byte register = ParseRegister(line, ref position, lineNumber);
        EnsureNoOperands(line, position, lineNumber);
        return new IncInstruction(register);
    }

    private static SyscallInstruction ParseSyscall(List<Token> line, ref int position, int lineNumber)
    {
        EnsureNoOperands(line, position, lineNumber);
        return new SyscallInstruction();
    }

    private static SetCsrInstruction ParseSetCsr(List<Token> line, ref int position, int lineNumber)
    {
        byte csrIndex = ParseCsr(line, ref position, lineNumber);
        ushort immediate = ParseImmediate(line, ref position, lineNumber);
        return new SetCsrInstruction(csrIndex, immediate);
    }

    private static JumpIfLessThan10Instruction ParseJumpIfLessThan10(List<Token> line, ref int position, int lineNumber)
    {
        byte register = ParseRegister(line, ref position, lineNumber);
        Token label = Expect(line, ref position, TokenType.LabelRef, "label reference");
        EnsureNoOperands(line, position, lineNumber);
        return new JumpIfLessThan10Instruction(register, label.Value);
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

        if (value is < 0 or > ushort.MaxValue)
        {
            throw new FormatException($"Line {lineNumber}: immediate '{token.Value}' is out of range 0-65535.");
        }

        return (ushort)value;
    }

    private static WaitForInterruptInstruction ParseWaitForInterrupt(List<Token> line, ref int position, int lineNumber)
    {
        EnsureNoOperands(line, position, lineNumber);
        return new WaitForInterruptInstruction();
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
}
