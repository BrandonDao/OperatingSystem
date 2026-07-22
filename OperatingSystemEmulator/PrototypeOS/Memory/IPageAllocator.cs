using HardwareEmulator.Paging;

namespace PrototypeOS.Memory;

public interface IPageAllocator
{
    Page? Allocate(uint size);

    void Deallocate(Page page, uint size);
}
