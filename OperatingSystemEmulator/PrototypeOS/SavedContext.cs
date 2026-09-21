using HardwareEmulator.Utility;
using ISA;

namespace PrototypeOS;

/// <summary>
/// A process' saved register context, held as bytes.
/// <para>
/// A context switch copies the live hardware registers into here and copies the incoming
/// process' bytes back out onto them.
/// </para>
/// magic: the backing bytes are process-local for now; they should eventually be a region of
/// emulated memory handed out by the page allocator, which is what the
/// <see cref="SavedContext(Memory{byte}, int)"/> overload is for.
/// </summary>
public partial class SavedContext
{
    private readonly Memory<byte> storage;
    private readonly int baseOffset;

    public SavedContext()
        : this(new byte[Layout.Size], baseOffset: 0)
    { }

    public SavedContext(Memory<byte> storage, int baseOffset)
    {
        if (baseOffset < 0 || storage.Length - baseOffset < Layout.Size)
        {
            throw new ArgumentException($"Storage does not have {Layout.Size} bytes available at offset {baseOffset}.", nameof(storage));
        }

        this.storage = storage;
        this.baseOffset = baseOffset;
    }

    public uint PC
    {
        get => Read(Layout.PCOffset);
        set => Write(Layout.PCOffset, value);
    }

    public uint this[GPR gprIndex]
    {
        // x0 is hardwired to 0, so it has no slot to read from or write to
        get => gprIndex == GPR.Zero ? 0 : Read(Layout.OffsetOf(gprIndex));
        set
        {
            if (gprIndex == GPR.Zero)
            {
                return;
            }
            Write(Layout.OffsetOf(gprIndex), value);
        }
    }

    public uint this[CSR csrIndex]
    {
        get => Read(Layout.OffsetOf(csrIndex));
        set => Write(Layout.OffsetOf(csrIndex), value);
    }

    /// <summary>
    /// Copies the live registers into this context.
    /// </summary>
    public void SaveFrom(MappedABIRegisters registers)
    {
        PC = registers.PC;

        // skip x0 since it's always 0
        for (int i = 1; i < Constants.GPRCount; i++)
        {
            this[(GPR)i] = registers[(GPR)i];
        }
        foreach (CSR csr in Layout.SavedCSRs)
        {
            this[csr] = registers[csr];
        }
    }

    /// <summary>
    /// Copies this context back onto the live registers.
    /// </summary>
    public void RestoreTo(MappedABIRegisters registers)
    {
        registers.PC = PC;

        // skip x0 since it's always 0
        for (int i = 1; i < Constants.GPRCount; i++)
        {
            registers[(GPR)i] = this[(GPR)i];
        }
        foreach (CSR csr in Layout.SavedCSRs)
        {
            registers[csr] = this[csr];
        }
    }

    private uint Read(int offset) => storage.ReadI32(baseOffset + offset);
    private void Write(int offset, uint value) => storage.WriteI32(baseOffset + offset, value);
}
