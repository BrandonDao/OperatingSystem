namespace PrototypeOS.RunQueues;

public interface IRunQueue
{
    int Count { get; }
    Process Current { get; set; }

    static abstract IRunQueue Create(Process initialProcess);

    void Enqueue(Process process);
    Process Dequeue();
    void Remove(Process process);
}
