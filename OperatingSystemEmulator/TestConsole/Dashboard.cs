using HardwareEmulator;
using HardwareEmulator.Utility.DebugLoggers;
using ISA;
using PrototypeOS;

namespace TestConsole;

/// <summary>
/// Draws the state of the emulator in place: the process table, a timeline of which process had the
/// CPU on each clock tick, the current instruction, and the latest messages from the OS.
/// </summary>
internal class Dashboard : ILogOutput
{
    private record struct Tick(Process Process, bool IsIdle);
    private record struct Event(uint Time, DebugLog Log);

    // Sized to fit in a standard 80x24 terminal. The last column stays empty to avoid line wrapping
    public const int Width = 80;
    public const int Height = 24;

    private const int LabelWidth = 12;
    private const int TimelineWidth = Width - LabelWidth - 1;

    private static readonly ConsoleColor[] processColors =
        [ConsoleColor.DarkCyan, ConsoleColor.Yellow, ConsoleColor.Magenta, ConsoleColor.Green];

    private readonly List<Tick> timeline = [];
    private readonly List<Event> events = [];

    private Hardware? hardware;
    private PrototypeOS.OperatingSystem? os;

    private DebugLog? instruction;
    private Process? instructionProcess;

    private int row;
    private int column;

    public void Attach(Hardware hardware, PrototypeOS.OperatingSystem os)
    {
        this.hardware = hardware;
        this.os = os;
    }

    public void Log(DebugLog log)
    {
        if (hardware is null || os is null)
        {
            return;
        }

        switch (log.Source)
        {
            // The CPU logs an instruction before anything else can happen because of it,
            // so the current process at this point is the one that's executing
            case "CPU" when instruction is null:
                instruction = log;
                instructionProcess = os.CurrentProcess;
                break;

            case "OS" or "Scheduler":
                events.Add(new Event(hardware.MTime, log));
                break;
        }
    }

    /// <summary>
    /// Records the clock tick that just happened and redraws the screen.
    /// </summary>
    public void Update(string status)
    {
        if (hardware is null || os is null)
        {
            throw new InvalidOperationException($"{nameof(Attach)} must be called first.");
        }

        if (instructionProcess is not null)
        {
            timeline.Add(new Tick(instructionProcess, IsIdle: hardware.CPU.State == CPUState.WaitingForInterrupt));
        }

        Draw(hardware, os, status);

        instruction = null;
        instructionProcess = null;
    }

    private void Draw(Hardware hardware, PrototypeOS.OperatingSystem os, string status)
    {
        row = 0;
        column = 0;

        Write(" PrototypeOS", ConsoleColor.White);
        Write($"   clock tick {hardware.MTime,-3}  next timer interrupt at tick {hardware.MTimeCmp}", ConsoleColor.Gray);
        EndLine();
        EndLine();

        DrawProcesses(hardware, os);
        EndLine();
        DrawTimeline(os);
        EndLine();

        WriteHeading("CURRENT INSTRUCTION");
        Write($" {instruction?.Message}", ConsoleColor.White);
        EndLine();
        EndLine();

        WriteHeading("OPERATING SYSTEM LOG");
        int eventRows = Height - row - 1; // the last row is for the status
        foreach (Event entry in events.TakeLast(eventRows))
        {
            Write($" {entry.Time,3}  ", ConsoleColor.DarkGray);
            Write(entry.Log.Message, ConsoleLogOutput.GetColor(entry.Log.Source));
            EndLine();
        }
        while (row < Height - 1)
        {
            EndLine();
        }

        Write($" {status}", ConsoleColor.Green);
        EndLine();
    }

    private void DrawProcesses(Hardware hardware, PrototypeOS.OperatingSystem os)
    {
        WriteHeading($"{"PID",-5}{"PROCESS",-11}{"STATE",-10}{"PC",-8}{"x1",-6}{"x2",-6}{"x17",-6}");

        foreach (Process process in os.Processes)
        {
            bool isCurrent = process == os.CurrentProcess;
            string state = process.Status == ProcessStatus.Stopped ? "exited"
                : isCurrent ? "RUNNING"
                : "ready";

            // Only the running process is on the real registers; everyone else's are in their saved context.
            // They get saved from inside the exception handler, so EPC is where they'll resume (not PC)
            uint pc = isCurrent ? hardware.CPU.Registers.PC : process.SavedContext[CSR.EPC];
            uint Register(GPR gpr) => isCurrent ? hardware.CPU.Registers[gpr] : process.SavedContext[gpr];

            Write($" {process.PID,-5}{process.Name,-11}", GetColor(os, process));
            Write($"{state,-10}{$"{pc:X4}",-8}{Register(GPR.x1),-6}{Register(GPR.x2),-6}{Register(GPR.x17),-6}",
                isCurrent ? ConsoleColor.White : ConsoleColor.DarkGray);
            EndLine();
        }
    }

    private void DrawTimeline(PrototypeOS.OperatingSystem os)
    {
        WriteHeading("WHO HAS THE CPU   (1 column = 1 clock tick, ░ = waiting)");

        List<Tick> visible = timeline.TakeLast(TimelineWidth).ToList();
        foreach (Process process in os.Processes)
        {
            Write($" {process.PID} {process.Name}".PadRight(LabelWidth), GetColor(os, process));
            Write(string.Concat(visible.Select(tick => tick.Process != process ? ' ' : tick.IsIdle ? '░' : '█')),
                GetColor(os, process));
            EndLine();
        }
    }

    private static ConsoleColor GetColor(PrototypeOS.OperatingSystem os, Process process)
    {
        int index = os.Processes.TakeWhile(other => other != process).Count();
        return processColors[index % processColors.Length];
    }

    private void WriteHeading(string text)
    {
        Write($" {text}", ConsoleColor.Gray);
        EndLine();
    }

    private void Write(string text, ConsoleColor color)
    {
        text = text[..Math.Min(text.Length, Width - 1 - column)];

        Console.SetCursorPosition(column, row);
        Console.ForegroundColor = color;
        Console.Write(text);
        column += text.Length;
    }

    /// <summary>
    /// Blanks out whatever the previous frame left on the rest of the line.
    /// </summary>
    private void EndLine()
    {
        Write(new string(' ', Width - 1 - column), ConsoleColor.Gray);
        row++;
        column = 0;
    }
}
