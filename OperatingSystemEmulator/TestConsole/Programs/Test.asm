start:
    ADDI x1 x0 0
    ADDI x2 x0 5

loop:
    ADDI x1 x1 1
    BNE x1 x2 #loop

done:
    ADDI x17 x0 1 // x17 = a7 = ECALL ID for Exit
    ECALL
    