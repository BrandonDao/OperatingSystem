namespace HardwareEmulator.Utility;

internal static class InstructionDecodingExtensions
{
    public static uint GetBit(this uint instruction, int bit)
    {
        if (bit is < 0 or > 31)
        {
            throw new ArgumentOutOfRangeException($"Invalid bit index: {bit}");
        }

        return (instruction >> bit) & 1;
    }
    public static uint GetBits(this uint instruction, int startBit, int endBit)
    {
        if (startBit < 0 || endBit > 31 || startBit > endBit)
        {
            throw new ArgumentOutOfRangeException($"Invalid bit range: {startBit} to {endBit}");
        }

        int length = endBit - startBit + 1;
        uint mask = (uint)((1 << length) - 1);
        return (instruction >> startBit) & mask;
    }
}
