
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

**Kernel Space** (Protected memory used for saving/loading the process)
* All registers (RIP, general purpose, etc)
* Memory range (memory base pointer)
* Pointer to user space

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

### Security Rings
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