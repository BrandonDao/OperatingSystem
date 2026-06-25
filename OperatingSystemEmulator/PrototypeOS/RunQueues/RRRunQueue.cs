namespace PrototypeOS.RunQueues;

public class RRRunQueue : IRunQueue
{
    private readonly LinkedList<Process> linkedList;

    private RRRunQueue(Process initialProcess)
    {
        Current = initialProcess;
        linkedList = new LinkedList<Process>();
        linkedList.AddLast(initialProcess);
    }

    public int Count => linkedList.Count;
    public Process Current { get; set; }

    public static IRunQueue Create(Process initialProcess)
        => new RRRunQueue(initialProcess);

    public void Enqueue(Process process) => linkedList.AddLast(process);
    public Process Dequeue()
    {
        if (linkedList.First is null)
        {
            throw new InvalidOperationException("No processes to dequeue.");
        }

        Process process = linkedList.First.Value;
        linkedList.RemoveFirst();
        return process;
    }

    public void Remove(Process process) => linkedList.Remove(process);
}
