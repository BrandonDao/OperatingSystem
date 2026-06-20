
---

### Goals
1. Write an OS Emulator (in C#)
    * Make swappable components (e.g. memory managers, schedulers, etc)
    * Use C# solely because it's familiar — ideas/algorithms can be ported later

2. Write an actual, bootable OS (in C) to run in QEMU (likely targetting RISC-V)

Fix all instances of `"Magic"` from prototyping stages

---
### OS Notes

On boot, OS tells hardware what traps exist and how to handle them (trap vector / argumentless callback)

---

### Processes
A process is a data structure that the OS uses to keep track of each program running on hardware.
* PID
* Parent PID (if parentless, Parent PID is own PID)
    * If parent is dead, child should stop being scheduled
        * Unless the process isn't really a child and can live alone
    * It's the job of the parent to let the OS know that it's child can be safely cleaned up (the parent isn't waiting on any data).
    * Parent also needs permissions and a way to get data back from a child process.

System Calls
* `fork` clones the current process (new PID though)
    * Returns child PID or status code
        * `< 0` for fork failure
        * `= 0` if you're the child
        * `> 0` is the child PID
* `wait(PID)` waits until the specified PID finishes
* `exec` replaces the current process with the one being `exec`'ed
* `kill`
* `exit`


### Kernel Space
Protected memory used for saving/loading the process
* Kernel code (scheduler, syscalls, trap handlers)
* Heap
* Per-Process Stacks
* MMIO?


**User Space**
* Stack space that the program actually uses
    * Memory (Stack + Heap) and Registers are virtualized

---

### Scheduling
* Programs can tell the OS that they're okay to be suspended
* If a program makes a syscall that requires some I/O bound work, then that's a good time to suspend the process
    * Syscalls are trapped function calls
    * One module of the OS can check permissions while another performs the context switch asynchronously
* Otherwise the OS must preempt the program

Metrics:
* Average waiting time (and std dev / min / max)
* Per-process ratio of CPU time given vs CPU time needed (retrospectively measured)
* Per-process variance in the interval between scheduling (aka scheduling consistency)
* Time scheduled while not ready (should be 0)
* Scheduler overhead

Potential Policy: MLFQ

### Security Rings/Modes
0. Kernel Space
1. Drivers
2. I/O
3. User Space

---

### Memory Blocks

OS
* Current process (register?)
* User Processes Info Block (Kernel Space) for saving state
    * Permissions
    * Info Block bounds (start + end addresses)
    * Registers + Pointer to user space