namespace Assembler;

public class Program
{
    public static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("Usage: Assembler <source.asm> <output.bin>");
            return;
        }

        string sourceFile = args[0];
        string outputFile = args[1];

        try
        {
            byte[] assembledCode = Assembler.Assemble(sourceFile, 0);
            File.WriteAllBytes(outputFile, assembledCode);
            Console.WriteLine($"Assembled successfully\n - Source: {sourceFile}\n - Output: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
