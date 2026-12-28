namespace PrototypeOS.RunQueues;

public interface IRunQueue
{
    int Count { get; }

    /// <summary>
    /// The running process. It is never a member of the queue itself; the scheduler enqueues it again
    /// when its turn is over.
    /// </summary>
    Process Current { get; set; }

    static abstract IRunQueue Create(Process initialProcess);

    void Enqueue(Process process);
    Process Dequeue();
    void Remove(Process process);
}
