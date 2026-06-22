using Assembler.Config;

namespace Assembler.Lexing;

public static class Lexer
{
    public static List<Token> Lex(string source)
    {
        Dictionary<string, byte> csrMap = CsrMapper.Map;
        List<Token> tokens = [];

        string normalizedSource = source.Replace("\r\n", "\n").Replace('\r', '\n');
        string[] lines = normalizedSource.Split('\n');

        for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            string line = StripComment(lines[lineIndex]);
            int position = 0;

            while (position < line.Length)
            {
                while (position < line.Length && (char.IsWhiteSpace(line[position]) || line[position] == ','))
                {
                    position++;
                }

                if (position >= line.Length)
                {
                    break;
                }

                int start = position;

                while (position < line.Length && !char.IsWhiteSpace(line[position]) && line[position] != ',')
                {
                    position++;
                }

                string rawToken = line[start..position];
                tokens.Add(CreateToken(rawToken, lineIndex + 1, csrMap));
            }
        }

        return tokens;
    }

    private static Token CreateToken(string rawToken, int line, IReadOnlyDictionary<string, byte> csrMap)
    {
        if (rawToken.Length == 0)
        {
            throw new FormatException($"Line {line}: empty token.");
        }

        if (rawToken.EndsWith(':'))
        {
            string label = rawToken[..^1];
            ValidateIdentifier(label, line, "label");
            return new Token(TokenType.Label, label, line);
        }

        if (rawToken[0] == '#')
        {
            string labelRef = rawToken[1..];
            ValidateIdentifier(labelRef, line, "label reference");
            return new Token(TokenType.LabelRef, labelRef, line);
        }

        if (IsRegister(rawToken, out _))
        {
            return new Token(TokenType.Register, rawToken, line);
        }

        if (IsImmediate(rawToken))
        {
            return new Token(TokenType.Immediate, rawToken, line);
        }

        if (csrMap.ContainsKey(rawToken))
        {
            return new Token(TokenType.CsrName, rawToken, line);
        }

        if (IsMnemonic(rawToken))
        {
            return new Token(TokenType.Mnemonic, rawToken, line);
        }

        throw new FormatException($"Line {line}: unrecognisable token '{rawToken}'.");
    }

    private static string StripComment(string line)
    {
        int doubleSlashIndex = line.IndexOf("//", StringComparison.Ordinal);
        int semicolonIndex = line.IndexOf(';');

        int commentIndex = -1;

        if (doubleSlashIndex >= 0 && semicolonIndex >= 0)
        {
            commentIndex = Math.Min(doubleSlashIndex, semicolonIndex);
        }
        else if (doubleSlashIndex >= 0)
        {
            commentIndex = doubleSlashIndex;
        }
        else if (semicolonIndex >= 0)
        {
            commentIndex = semicolonIndex;
        }

        return commentIndex >= 0 ? line[..commentIndex] : line;
    }

    private static bool IsRegister(string token, out byte register)
    {
        register = 0;

        if (token.Length < 2 || token[0] != 'x' || !int.TryParse(token[1..], out int value))
        {
            return false;
        }

        if (value is < 0 or > 31)
        {
            return false;
        }

        register = (byte)value;
        return true;
    }

    private static bool IsImmediate(string token)
    {
        if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            return ushort.TryParse(token[2..], System.Globalization.NumberStyles.HexNumber, null, out _);
        }

        return int.TryParse(token, out int value) && value is >= 0 and <= ushort.MaxValue;
    }

    private static bool IsMnemonic(string token)
    {
        return token.Length > 0
            && char.IsLetter(token[0])
            && token.All(character => char.IsLetterOrDigit(character) || character == '_');
    }

    private static void ValidateIdentifier(string value, int line, string kind)
    {
        if (string.IsNullOrWhiteSpace(value) || !IsMnemonic(value))
        {
            throw new FormatException($"Line {line}: invalid {kind} '{value}'.");
        }
    }
}
