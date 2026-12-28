using System.Text;
using HardwareEmulator;
using HardwareEmulator.Utility.DebugLoggers;
using PrototypeOS;

namespace TestConsole;

internal class Program
{
    // Keep going for a bit once the counters are done, to show that the shell is still being scheduled
    private const int TicksAfterLastExit = 10;

    private static void Main(string[] args)
    {
        bool isTerminalUsable = !Console.IsOutputRedirected
            && Console.WindowWidth >= Dashboard.Width
            && Console.WindowHeight >= Dashboard.Height;

        if (args.Contains("--log") || !isTerminalUsable)
        {
            RunWithLog();
        }
        else
        {
            RunWithDashboard();
        }
    }

    private static void RunWithLog()
        => Run(new ConsoleLogOutput(), millisecondsPerTick: 50, onBoot: (_, _) => { }, onTick: _ => { });

    private static void RunWithDashboard()
    {
        Dashboard dashboard = new();

        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;
        Console.Clear();

        try
        {
            Run(dashboard, millisecondsPerTick: 200, dashboard.Attach, onTick: isDone => dashboard.Update(
                isDone ? "Both counters reached 5 and exited. Run with --log to see every step." : ""));
        }
        finally
        {
            Console.ResetColor();
            Console.CursorVisible = true;
            Console.SetCursorPosition(0, Dashboard.Height - 1);
            Console.WriteLine();
        }
    }

    private static void Run(
        ILogOutput logOutput,
        int millisecondsPerTick,
        Action<Hardware, PrototypeOS.OperatingSystem> onBoot,
        Action<bool> onTick)
    {
        Hardware hardware = new(logOutput);
        PrototypeOS.OperatingSystem operatingSystem = (PrototypeOS.OperatingSystem)PrototypeOS.OperatingSystem.Create(hardware);

        hardware.LoadOperatingSystem(operatingSystem);
        onBoot(hardware, operatingSystem);

        int ticksLeft = TicksAfterLastExit;
        while (ticksLeft > 0)
        {
            hardware.TickClock();

            // The first process is the shell, which never exits
            bool isDone = operatingSystem.Processes.Count > 1
                && operatingSystem.Processes.Skip(1).All(process => process.Status == ProcessStatus.Stopped);
            if (isDone)
            {
                ticksLeft--;
            }

            onTick(isDone);
            Thread.Sleep(millisecondsPerTick);
        }
    }
}
