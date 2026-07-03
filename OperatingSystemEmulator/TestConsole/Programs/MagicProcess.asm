start:
    ADDI x17 x0 2 // x17 = a7 = ECALL ID for magic shell
    ECALL
loop:
    WFI
    BNE x1 x2 #loop

done:
    ADDI x17 x0 1 // x17 = a7 = ECALL ID for Exit
    ECALL
    