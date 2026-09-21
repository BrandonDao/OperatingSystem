using HardwareEmulator.Utility;
using ISA;

namespace PrototypeOS;

public partial class SavedContext
{
    /// <summary>
    /// Byte layout of a saved context: PC, then x1-x31, then the per-process CSRs.
    /// </summary>
    public static class Layout
    {
        /// <summary>
        /// The CSRs that belong to a process. The ones in <see cref="GlobalCSRSet"/> are
        /// machine-global and deliberately have no slot here.
        /// </summary>
        private static readonly CSR[] savedCSRs;
        private static readonly Dictionary<CSR, int> csrOffsets;

        public const int RegisterSize = sizeof(uint);

        public const int PCOffset = 0;
        // x0 is hardwired to 0, so only x1-x31 get a slot
        private const int GPRsOffset = PCOffset + RegisterSize;
        private const int CSRsOffset = GPRsOffset + ((Constants.GPRCount - 1) * RegisterSize);

        public static int Size { get; }

        public static IReadOnlyList<CSR> SavedCSRs => savedCSRs;

        static Layout()
        {
            savedCSRs =
                [.. Enum.GetValues<CSR>()
                    .Where(csr => !GlobalCSRSet.Set.Contains(csr))
                    .OrderBy(csr => (byte)csr)];

            csrOffsets = savedCSRs
                .Select((csr, index) => (csr, offset: CSRsOffset + (index * RegisterSize)))
                .ToDictionary(entry => entry.csr, entry => entry.offset);

            Size = CSRsOffset + (savedCSRs.Length * RegisterSize);
        }

        public static int OffsetOf(GPR gprIndex)
            => gprIndex == GPR.Zero
                ? throw new ArgumentOutOfRangeException(nameof(gprIndex), "x0 is hardwired to 0 and is not saved.")
                : GPRsOffset + (((int)gprIndex - 1) * RegisterSize);

        public static int OffsetOf(CSR csrIndex)
            => csrOffsets.TryGetValue(csrIndex, out int offset)
                ? offset
                : throw new ArgumentOutOfRangeException(nameof(csrIndex), $"CSR {csrIndex} is machine-global and has no per-process copy.");
    }
}
