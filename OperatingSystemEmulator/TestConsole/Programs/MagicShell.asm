    SET x17 0x02 // 2 = run magic shell syscall id
loop:
    SYSCALL
    JLT10 x17 #loop