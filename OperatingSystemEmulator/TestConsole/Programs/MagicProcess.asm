    SET x17 0x02 // 2 = run magic shell syscall id
    SYSCALL
loop:
    WFI
    JLT10 x17 #loop