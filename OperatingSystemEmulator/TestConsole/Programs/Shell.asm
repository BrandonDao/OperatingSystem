start:
    ADDI x17 x0 2     // x17 = a7 = ECALL ID for SpawnCounter
    ECALL             // start the first counter
    ECALL             // start the second counter

loop:
    WFI               // sleep until the next timer interrupt
    BNE x17 x0 #loop  // x17 is still 2, so this always loops
