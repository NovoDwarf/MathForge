# MathForge.Cryptography

## Overview

MathForge.Cryptography explores the mathematics of protecting information and establishing trust between communicating parties. Central questions include how to keep a message private, detect changes to it and verify who produced it.

The field connects individual primitives, such as ciphers and signatures, with the ways keys and messages are used in a protocol.

## API

- **Cipher contracts** — `Cipher`
- **Monoalphabetic substitution** — `CaesarCipher`, `AtbashCipher`, `AffineCipher`, ...
- **Polyalphabetic substitution** — `VigenereCipher`, `BeaufortCipher`, `AutokeyCipher`, ...
- **Transposition** — `ColumnarTranspositionCipher`

## Round-trip three bytes

```csharp
using MathForge.Cryptography.Classical.Monoalphabetic;

var cipher = new CaesarCipher(3);
byte[] source = [1, 2, 3];

var encrypted = new byte[source.Length];
var restored = new byte[source.Length];

cipher.Encrypt(source, encrypted);
cipher.Decrypt(encrypted, restored);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
