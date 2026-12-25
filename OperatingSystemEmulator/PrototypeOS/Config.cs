namespace PrototypeOS;

public static class Config
{
    // TestConsole's build copies the assembled programs next to the executable
    private static readonly string ProgramDirectory = Path.Combine(AppContext.BaseDirectory, "Programs");

    public static readonly string ShellProgramPath = Path.Combine(ProgramDirectory, "Shell.bin");
    public static readonly string CounterProgramPath = Path.Combine(ProgramDirectory, "Counter.bin");
}
