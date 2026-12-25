# A small operating system and the computer it runs on

I wrote a simulated computer, an operating system that runs on it, and an assembler that turns my own programs into machine code for it. Everything here is written from scratch in C#.

![Terminal recording: a shell and two counter programs take turns on one CPU until both counters reach 5 and exit](.docs/images/demo.gif)

### What you're looking at

Three programs are sharing one processor, which can only do one thing at a time. The operating system makes that work by switching between them:

1. Every 5 clock ticks, a timer interrupts whichever program is running.
2. The operating system saves everything that program was working on.
3. It restores the next program exactly where that one left off, and lets it run.

The colored blocks show whose turn it is. The yellow and purple programs are each counting to 5, and their counts are in the `x1` column. Both use the same physical registers *(the processor's tiny built-in storage)*, but neither one ever disturbs the other's count. When a program finishes, it asks the operating system to close it.

### Why I built this

<!-- TODO(Brandon): 2-4 sentences in your own words. What made you want to build an OS? What was the hardest part, or the thing you understand now that you didn't before? -->

---

## How it fits together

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

## Try it

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), then run this from the root of the repo:

```
dotnet run --project OperatingSystemEmulator/TestConsole
```

It needs a terminal that's at least 80 columns by 24 rows. Add `-- --log` to the end to print every step instead of the live view, and use `dotnet test OperatingSystemEmulator/OperatingSystemEmulator.slnx` to run the tests.

---

## Technical details

### CPU and instruction set

The machine is 32-bit and closely modeled on RISC-V (RV32I). It runs five instructions so far: `ADDI`, `BNE`, `ECALL`, `WFI`, and `CSRRW`. This is the whole counter program from the demo, next to what the assembler produces for it:

| Assembly | Machine code | Meaning |
| :--- | :--- | :--- |
| `ADDI x1 x0 0` | `00000093` | Start counting at 0 |
| `ADDI x2 x0 5` | `00500113` | Stop at 5 |
| `ADDI x1 x1 1` | `00108093` | Add 1 to the count |
| `BNE x1 x2 #loop` | `FE209EE3` | If the count isn't 5 yet, go back a step |
| `ADDI x17 x0 1` | `00100893` | Choose the "exit" system call |
| `ECALL` | `00000073` | Ask the operating system to run it |

These six match real RISC-V encodings. `WFI` and the control register numbers don't, so this isn't a compatible RISC-V machine.

### Operating system

* **Traps:** system calls and timer interrupts both stop the program and enter the OS through a single handler. A system call resumes *after* the instruction that made it, while a timer interrupt resumes *at* the instruction that hadn't run yet.
* **Context switching:** the program counter, registers, and per-process control registers are copied into a block of bytes owned by the outgoing process, then loaded from the incoming one's.
* **Scheduling:** preemptive round-robin with a 5-tick time slice. The scheduler and run queue are behind interfaces so that other policies can be swapped in.
* **Buddy allocator:** keeps a list of free blocks for each block size, and uses one bit per pair of buddies to know when two halves can be merged.

### Known limitations

* Programs run from their own byte arrays rather than from the emulated memory, and there are no load or store instructions yet.
* Immediates can't be negative. `BEQ` can be assembled, but the CPU doesn't run it yet.
* There's no separation between user mode and kernel mode. The OS itself is C# code that the emulator calls into, not machine code running on the emulated CPU.
* The buddy allocator can only track 16 of its smallest blocks, and page numbers are too small to cover the full 1 GB of memory.
* The page table is looked up by physical page rather than virtual page, so it can't translate addresses yet.
* The shell in the demo isn't interactive. It's a small program that starts the two counters and then waits.

### Where things are

Everything is inside of `OperatingSystemEmulator/`:

| Folder | Contents |
| :--- | :--- |
| `HardwareEmulator/` | The CPU, registers, timer, and instruction execution |
| `PrototypeOS/` | The operating system: boot, trap handling, processes, scheduling, and memory management |
| `Assembler/` | Lexer, parser, and encoder |
| `ISA/` | Instruction set definitions shared by the assembler and the CPU |
| `TestConsole/` | The demo and its assembly programs |
| `HardwareEmulatorTests/`, `PrototypeOSTests/` | Automated tests |

My notes on operating system design are in [`.docs/Notes.md`](.docs/Notes.md).

### What's next

This version is a place to prototype ideas in a language I already know well. The long-term goal is to write a bootable operating system in C that runs on an emulated RISC-V machine in QEMU.
