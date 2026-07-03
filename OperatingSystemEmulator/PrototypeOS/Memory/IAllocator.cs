namespace PrototypeOS.Memory;

public interface IAllocator
{
    uint Allocate(uint size);

    void Deallocate(uint address, uint size);
}
