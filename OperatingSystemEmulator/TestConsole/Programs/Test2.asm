
    NOP
    SET x1 0x05
loop:
    NOP
    NOP
    NOP
    NOP
    NOP
    NOP
    NOP
    INC x1
    JLT10 x1 #loop
    SET x17 0x01
    SYSCALL