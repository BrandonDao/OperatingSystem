namespace PrototypeOS.Memory;

public interface IAllocator
{
    ushort Allocate(ushort size);

    void Deallocate(ushort address, ushort size);
}
