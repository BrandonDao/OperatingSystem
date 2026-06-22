using ISA;

namespace Assembler.Config;

public static class CsrMapper
{
    public static Dictionary<string, byte> Map { get; }
        = Enum.GetValues<CSR>().ToDictionary(
            keySelector: value => value.ToString(),
            elementSelector: value => (byte)value, StringComparer.OrdinalIgnoreCase);
}
