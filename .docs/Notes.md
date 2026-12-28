
---

### Goals
1. Write an OS Emulator (in C#)
    * Make swappable components (e.g. memory managers, schedulers, etc)
    * Use C# solely because it's familiar — ideas/algorithms can be ported later

2. Write an actual, bootable OS (in C) to run in QEMU (likely targetting RISC-V)

Fix all instances of `"Magic"` from prototyping stages

---
### OS Notes

On boot, OS tells hardware where to jump to handle traps (trap vector / argumentless callback)

Read OSTEP for extra material on paging

---

### Processes
A process is a data structure that the OS uses to keep track of each program running on hardware.
* PID
    * Bit map tracks usage for assignment
* Parent PID (if parentless, Parent PID is own PID)
    * If parent is dead, child should stop being scheduled
        * Unless the process isn't really a child and can live alone
    * It's the job of the parent to let the OS know that it's child can be safely cleaned up (the parent isn't waiting on any data).
    * Parent also needs permissions and a way to get data back from a child process.
* ? Ownership (UID: User ID) influences permissions

**Process System Calls**
* `fork` clones the current process (new PID though)
    * Returns child PID or status code
        * `< 0` for fork failure
        * `= 0` if you're the child
        * `> 0` is the child PID
    * Can use Copy-On-Write (COW)
        * Can also use a shared zero page for initial page demands (copy on write to the shared page)
* `wait(PID)` waits until the specified PID finishes
* `exec` replaces the current process with the one being `exec`'ed
    * Basically the process loader on Linux which places code + libraries at addresses requested by the program
        * Linker/back-end compiler requests addresses (although Loader doesn't have to listen)
            * Scans ELF / program binary for segments + virtual mappings to set up BSS / Stack / Heap / Program
            * Sets up stack (some initial size + grows on faults)
                * Not sure if it grows on faults (because of lazily loaded PTEs) or if the process has to request more stack
            * BSS is typically assigned on demand
* `kill`
* `exit`

**Process Memory Layout**
* Kernel Mode
    * Kernel Space: (*RW for kernel only*)
        * Kernel Stack
        * Kernel Heap
* User Mode
    * Program Space: *(R for user, RW for kernel)*
        * Program (Copied per-process so that modifying a program binary doesn't effect a running process)
    * User Space: *(RW for both user + kernel)*
        * User Stack (user mode, user space)
        * User Heap (user mode, user space)

---

### Scheduling
* Programs can tell the OS that they're okay to be suspended (syscall for yield)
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

---

### Memory

Little Endian

### Paging & Virtualization

**Multiprogramming Motivation**
1. Base + Bound Register
    * MMU adds a base for all addresses before they hit the rest of hardware
    * MMU also does range checks
    * Issues:
        * Contiguous allocation is required (which leads to fragmentation issues)
2. Segmentation (Linked List of Base + Bounds)
    * Typically: Code / Data / Stack / Heap
    * Enables virtual addressing (segment number + offset)
    * Issues:
        * Resulted in fragmentation over time since you still need contiguous allocation for a new segment
        * Swapping to disk may be extremely inefficient, since the entire segment must be swapped
        * Variable length accounting introduces overhead
        * Compaction is realistically way too slow
3. Paging
    * "Virtual" Address spaces are assigned per-process (virtual pages map to physical frames)
        * 4KB per page is common
            * Only need a 12 bit address for a single page, known as the `"offset"` (address relative to page)
            * All other bits are used for the VPN
        * Physical pages can be moved or swapped since VPNs don't change.
        * Processes are isolated because they each have their own virtual address space (page tables are per-process)
    * Demand Paging: page is left unmapped until R/W triggers a page fault
    * Sharing: multiple processes' PTEs map to the same physical frame (with potentially different permissions)
    * Issues:
        * Internal fragmentation

**Physical Frames**
Map (`memmap`) of all physical frames, indexed by PPN (Physical Page Number)
* `FLATMEM` on Linux is literally a giant array of pages
* 4KB per frame
* On actual allocation, new pages are zeroed (done by buddy allocator)

**Page Table**
* Created per-process, used by the **Memory Management Unit (MMU)** which walks the table for address translation
    * On RV32I, the `satp` (Supervisor Address Translation Protection) register holds a pointer to the root PTE
* Indexed via VPNs (Virtual Page Numbers)
    * `VPN = Virtual Address / Page Size`
    * Multi-level 32-bit address:
        * VPN[1]: 10 bits for root page table
        * VPN[0]: 10 bits for leaf page table (can be lazily allocated)
        * Offset: 12-bit offset within the 4KB page
* **Page Table Entry (PTE)**
    * PFN
    * Present/Valid (V bit) (Set to 0 when swapped out to disk)
    * User Permissions (R/W/X)

**Memory Management Struct**
* Stores **Virtual Memory Areas (VMAs)**
    * Linked list was used historically; Red-Black is more modern; Maple trees are most recent 
    * VMAs act as the OS source of truth during page fault handling
        * Allows for lazy page allocation: PTEs and Pages aren't allocated/mapped until a page fault happens
        * The VMA distinguishes illegal memory access from an unmapped PTE
    * Per VMA:
        * Base + Bound / Start + End
        * Permissions
        * Maybe a pointer to a backing object (maybe it belongs to a memory mapped file)

**Translation Lookaside Buffer (TLB)**
* Buffer/Cache of PTEs to avoid the MMU walking the Page Table on every memory read/write
* Typically, each entry is tagged with an Address Space ID (ASID) per-PTE to avoid flushing the TLB per-process
    * Need some allocator for ASID assigment/eviction (Round robin? LRU? Clock/Second Chance?)
* Typically split:
    * ITLB for instructions (pages in program space)
    * DTLB for data (pages in data space)
* Typical sizing: 32+ entries (maybe 1024 for mine)

**Page Allocator**
Base allocator used by the rest of the OS (Buddy Allocator on Linux)
* Doesn't know about virtual pages / page tables

**Higher Level Allocators**
* **`kmalloc`**
    * For kernel allocations that shouldn't be swapped or lazily allocated
    * Linux uses a SLAB/SLUB allocator
    * PID 

### File System
* Writeback Cache (Buffer in RAM)
    * Broken into blocks which have metadata:
        * Dirty flag
            * Can be set back to 0 if a process writes and deletes a file before it's committed to disk
        * ??? Owner (Process? User?)
    * Blocks are periodically written to disk


INodes store pointers to blocks that actually represent a file
* Designed to reward smaller files
* One structure per file
* Entire structure is fixed size
* Each part stores 1024??? ptrs to blocks (blocks are fixed size)
* Can have a direct pointer to a block
* Can have a ptr to a ptr to a block (double INode) (some fixed amount of these)
* Can have a ptr to a ptr to a ptr to a block (triple INode) (some fixed amount of these)
* The things that the 2x and 3x pointers point to are not part of the fixed size

---

### Security Rings/Modes
0. Kernel Space
1. Drivers
2. I/O
3. User Space

---