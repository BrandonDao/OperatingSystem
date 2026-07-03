namespace PrototypeOS.Memory;

[Flags]
public enum PageFlags : byte
{
    Read = 1 << 0,
    Write = 1 << 1,
    Execute = 1 << 2,

    Valid = 1 << 7
}

public class PageTable
{
    public class Entry
    {
        /// <summary>
        /// Physical Frame Number
        /// </summary>
        public ushort PFN { get; set; }
        public PageFlags Flags { get; set; }
    }

    public Entry[] Entries { get; set; } = new Entry[HardwareEmulator.Utility.Config.PageCount];
}

