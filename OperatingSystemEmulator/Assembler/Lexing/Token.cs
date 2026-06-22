namespace Assembler.Lexing;

public enum TokenType
{
    Mnemonic,
    Register,
    CsrName,
    Immediate,
    Label,
    LabelRef,
}

public sealed record Token(TokenType Type, string Value, int Line);
