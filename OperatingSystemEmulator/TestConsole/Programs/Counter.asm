start:
    ADDI x1 x0 0      // x1 = the count
    ADDI x2 x0 5      // x2 = where to stop

loop:
    ADDI x1 x1 1
    BNE x1 x2 #loop   // keep going until x1 == x2

done:
    ADDI x17 x0 1     // x17 = a7 = ECALL ID for Exit
    ECALL
