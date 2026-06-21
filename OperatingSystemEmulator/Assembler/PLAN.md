That's everything I need. Here's the plan:

---

## Assembler Implementation Plan

This must be completed in the `Assember/` and `ISA/` directories independent and standalone from everything else in the repo and solution.

### Project Structure

```
Assembler/
├── Config/
|   └── CsrMapper.cs
├── Lexing/
│   ├── Token.cs
│   └── Lexer.cs
├── Parsing/
│   └── Parser.cs
├── Encoding/
│   └── InstructionEncoder.cs
└── Assembler.cs

ISA/ (referenced by the assembler)
├── Instructions/
│   ├── IInstruction.cs
│   ├── NopInstruction.cs
│   ├── SetInstruction.cs
│   ├── IncInstruction.cs
│   ├── SyscallInstruction.cs
│   ├── SetCsrInstruction.cs
│   └── JumpIfLessThan10Instruction.cs
├── OpCodes.cs
└── CSR.cs
```

---

### 1. Config

#### `OpCodes.cs`
An `eunm`. Adding a new instruction means adding one line here.

```
NOP = 0x00,
SET = 0x40,
INC = 0x41,
SYSCALL = 0x50,
SETCSR = 0x51,
JLT10 = 0x60,
```

#### `CSR.cs`
An enum for the CSR values.
```
TPC,
TVec,
TCause,
```

#### `CsrMapper.cs`
A `static class` that returns a `Dictionary<string, byte>` that maps CSR names to their enum value, reflectively constructed from the CSR enum.

```
"TPC"   → CSR.TPC
"TVec"  → CSR.TVec
"TCause"→ CSR.TCause
```

---

### 2. Lexing

#### `Token.cs`
A simple record/class with:
- `TokenType` (enum): `Mnemonic`, `Register`, `CsrName`, `Immediate`, `Label`, `LabelRef`
- `string Value`
- `int Line` (for error messages)

#### `Lexer.cs`
Takes the raw source string, returns `List<Token>`. Rules:
- Lines are processed one at a time
- `labelname:` → emits a `Label` token (the colon is stripped)
- Tokens starting with `x` followed by digits → `Register`
- Known CSR names (looked up against `CsrMap`) → `CsrName`
- `0x…` or plain integer literals → `Immediate` (`0x` signifies hex; no prefix is decimal)
- Anything else that is alphabetic → `Mnemonic`
- Comments (e.g. `//` or `;`) strip the rest of the line. Do not implement multi-line comments.
- Throws with line number on unrecognisable input
- When a label is referenced from a jump instruction, it will be prefixed by `#`. E.g. `JLT10 x1 #loop`

---

### 3. Parsing

#### `IInstruction.cs`
An interface (or abstract base class) that every instruction implements:
```csharp
interface IInstruction
{
    ///<summary>
    /// Size (in bytes)
    /// </summary>
    const int Size = 4;
    byte[] Encode(Dictionary<string, ushort> resolvedLabels);
}
```
`Size` exists so the first pass can compute label addresses without encoding anything.

#### Per-instruction classes
Each class holds only the operands it needs and implements `Encode(...)`. Encoding rules:

| Instruction | Byte 0 | Byte 1 | Byte 2 | Byte 3 |
|---|---|---|---|---|
| NOP | `0x00` | `0xBD` | `0xBD` | `0xBD` |
| SET | `0x40` | reg | imm_hi | imm_lo |
| INC | `0x41` | reg | `0xBD` | `0xBD` |
| SYSCALL | `0x50` | `0xBD` | `0xBD` | `0xBD` |
| SETCSR | `0x51` | csr_idx | imm_hi | imm_lo |
| JLT10 | `0x60` | reg | addr_hi | addr_lo |

The 16-bit immediate/address is split big-endian: high byte in byte 2, low byte in byte 3. The `JumpIfLessThan10Instruction` stores the label name as a string; `Encode` looks it up in `resolvedLabels` and throws if it's missing.

#### `Parser.cs`
Takes `List<Token>` plus the `baseAddress`, returns `(List<IInstruction> instructions, Dictionary<string, int> labelToInstructionIndex)`.

- Iterates tokens, matching mnemonic patterns to build instruction objects
- Records which instruction index each label sits before (used in pass 2 to compute addresses)
- Validates register range 0–31 (throws otherwise)
- Validates CSR names exist in `CsrMap` (throws otherwise)
- Throws with line number on syntax errors

---

### 4. Two-Pass Assembly

Both passes are orchestrated inside `Assembler.cs`.

**Pass 1 — label resolution:**
Walk `List<IInstruction>` in order, accumulating `currentAddress = baseAddress`. For each label in the index map, record `labelAddress = currentAddress` at that point. Advance by `instruction.SizeInBytes` (always 4) per instruction. Result: `Dictionary<string, ushort> resolvedLabels`.

**Pass 2 — encoding:**
Call `instruction.Encode(resolvedLabels)` for each instruction in order and concatenate the resulting 4-byte arrays into the final `byte[]`.

---

### 5. `Assembler.cs` — Public Entry Point

```csharp
public class Assembler
{
    public byte[] Assemble(string filePath, ushort baseAddress);
}
```

Internally calls `Lexer → Parser → Pass 1 → Pass 2`. All exceptions propagate out with descriptive messages (line number, what was wrong).

---

### Extensibility Notes
- **New instruction:** add to `OpCodes`, create a new `XInstruction : IInstruction` class, add a matching pattern in `Parser`. Nothing else changes.
- **New CSR:** add one entry to the dictionary in `CsrMap`. No other code changes.
- **Wider addresses or data:** only `IInstruction.Encode` implementations and the label resolver's `ushort` types need updating.