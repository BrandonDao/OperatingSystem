# A Small Operating System & Simulated Computer

I'm building my own operating system (OS) from scratch, using C#. The OS runs on simulated hardware that I also built, modeled on RISC-V *(a commercially used instruction set)*. There's also an assembler that turns programs into machine code that the OS can manage.

![Terminal recording: a shell and two programs (they count to 5) take turns on one CPU until both counters reach 5 and exit](.docs/images/demo.gif)

Above is a small demo of the OS working, slowed down so that it's easy to follow. The CPU can only do one thing at a time, but the OS switches between three programs so quickly that it feels like they're running at the same time (from a user's perspective).

1. Every 5 clock ticks, a timer interrupts whichever program is running.
2. The operating system saves everything that program was working on.
3. Based on a scheduling policy, the OS picks the next program, restores it, and has it continue running where it left off.

The colored blocks represent which program is running. The yellow & purple programs count to 5 *(shown in the `x1` column)* using the same physical registers (the CPU's built-in storage), but neither interferes with the other's count. When a program finishes, it asks the operating system to close it.

### Why I Built This

This is the most recent project in my series of educational projects on computer architecture. Previously, I designed [my own computer](https://github.com/BrandonDao/DigitalLogic) and [the instruction set](https://github.com/BrandonDao/DigitalLogic#custom-instruction-set-architecture-overview) that it runs. From those projects, I knew that a CPU can only do one thing at a time. But somehow, operating systems enable multiple programs to run "at the same time" without them interfering with each other. Understanding how that works was the main motivation for this project.

Along the way, I realized that an OS can't do this alone -- the hardware has to be built to support it. The CPU can't run the OS at the same time it runs a program, so the OS relies on the CPU to interrupt that program and hand over control. That's what the timer in the demo is for. The hardware portions of my previous projects weren't designed with that in mind, so figuring out how the CPU and OS pass control back and forth was new to me.

The hardest part to understand (so far) was memory virtualization, which lets each program act like it has the memory to itself. Two programs can both save something at "address 100," and it ends up in two different places, because the OS and the hardware work together to translate each address. I've built early versions of some of the pieces, but they aren't connected to the running OS yet. That's next, along with security features.

### What's Next

This version of the OS was intended as a place to prototype ideas in a language I already know well (C#). The long-term goal is to write a bootable operating system in C that runs on an emulated RISC-V machine in QEMU. I also plan to connect [my compiler](https://github.com/BrandonDao/Compiler) once it can compile from my custom language to RISC-V machine code.

---

## How It Fits Together

```mermaid
flowchart LR
    source["My program<br/>(assembly code)"] --> assembler["Assembler"]
    assembler --> binary["Machine code"]
    binary --> cpu["Simulated CPU"]
    cpu -- "timer interrupts<br/>and system calls" --> os["Operating system"]
    os -- "picks which program<br/>runs next" --> cpu
```

| Part | What it does | Status |
| :--- | :--- | :--- |
| **CPU emulator** | Reads and runs machine code one instruction at a time, with 32 registers, a clock, and a timer | Working in the demo |
| **Assembler** | Translates assembly code into the machine code that the CPU runs | Working in the demo |
| **Process scheduler** | Gives every program an equal turn, and saves and restores its state in between | Working in the demo |
| **System calls** | Let a program ask the operating system for something, like starting another program or exiting | Working in the demo |
| **Memory allocator** | Hands out blocks of memory by splitting large blocks in half, and merges them again when they're freed *(a buddy allocator)* | Built and tested, not connected yet |
| **Page table** | Keeps track of which piece of physical memory belongs where | Early version built and tested, not connected yet |
| **Virtual memory, privilege levels, `fork`/`exec`, a smarter scheduler** | | Planned |

There are 121 automated tests covering these parts.

---

## Try It

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), then run this from the root of the repo:

```
dotnet run --project OperatingSystemEmulator/TestConsole
```

It needs a terminal that's at least 80 columns by 24 rows. Add `-- --log` to the end to print every step instead of the live view, and use `dotnet test OperatingSystemEmulator/OperatingSystemEmulator.slnx` to run the tests.

---

## Technical Details

### CPU and Instruction Set

The OS runs on a 32-bit simulated machine, closely modeled on RISC-V (RV32I). It only runs a few instructions *(`ADDI`, `BNE`, `ECALL`, `WFI`, and `CSRRW`)*, but that's enough to run the counter demo. Below are the counter program's assembly instructions *(what I wrote)*, the machine code *(the same program in a form that the machine can read)*, and what each instruction does.

| Assembly | Machine code | Meaning |
| :--- | :--- | :--- |
| `ADDI x1 x0 0` | `0x00000093` | Start the count at `0` |
| `ADDI x2 x0 5` | `0x00500113` | Save `5` as the stopping point |
| `ADDI x1 x1 1` | `0x00108093` | Add `1` to the count |
| `BNE x1 x2 #loop` | `0xFE209EE3` | If the count isn't `5` yet, go back a step |
| `ADDI x17 x0 1` | `0x00100893` | Choose the "exit" system call |
| `ECALL` | `0x00000073` | Ask the operating system to run it |

These six match real RISC-V encodings, but `WFI` *(wait for interrupt)* and the control register IDs don't, so this isn't a compatible RISC-V machine.

### Operating System

* **Traps:** system calls and timer interrupts both stop the program and enter the OS through a single handler. A system call resumes *after* the instruction that made it, while a timer interrupt resumes *at* the instruction that hadn't run yet.
* **Context switching:** the program counter, registers, and per-process control registers are copied into a block of bytes owned by the outgoing process, then loaded from the incoming one's.
* **Scheduling:** preemptive round-robin with a 5-tick time slice. The scheduler and run queue are behind interfaces so that other policies can be swapped in.
* **Buddy allocator:** keeps a list of free blocks for each block size, and uses one bit per pair of buddies to know when two halves can be merged.

### Known Limitations

* Memory:
    * Programs aren't loaded into memory yet -- they run from their own byte arrays, and can't read or write memory.
    * Page numbers are too small to cover the full 1 GB of memory, and the buddy allocator can only track 16 of its smallest blocks.
* Security:
    * There's no separation between user and kernel modes.
    * Page table lookup happens via physical page numbers *(not virtual)*, so there's no address translation yet.
* Interactivity: The shell in the demo doesn't support input or output. It just starts the two counters and waits.
* Realism: The OS itself isn't machine code running on the simulated CPU. It's C# code that the emulator calls into.

Known bugs and planned features are tracked in the [open issues](https://github.com/BrandonDao/OperatingSystem/issues).

### Where Things Are

Everything is inside of `OperatingSystemEmulator/`:

| Directory | Contents |
| :--- | :--- |
| `HardwareEmulator/` | The CPU, registers, timer, and instruction execution |
| `PrototypeOS/` | The operating system: boot, trap handling, processes, scheduling, and memory management |
| `Assembler/` | Lexer, parser, and encoder |
| `ISA/` | Instruction set definitions shared by the assembler and the CPU |
| `TestConsole/` | The demo and its assembly programs |
| `HardwareEmulatorTests/`, `PrototypeOSTests/` | Automated tests |

My notes on operating system design are in [`.docs/Notes.md`](.docs/Notes.md).
