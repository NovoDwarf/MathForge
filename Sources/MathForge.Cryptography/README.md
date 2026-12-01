# MathForge.Cryptography

## Overview

Classical byte-oriented ciphers for learning and experimentation.

## Features

- `Cipher` defines encryption and decryption.
- `CaesarCipher` shifts bytes; `SimpleSubstitutionCipher` uses a bijective byte mapping.
- Classical ciphers are not suitable for protecting sensitive data.

## Usage

```csharp
using MathForge.Cryptography.Classical.Monoalphabetic;

var cipher = new CaesarCipher(3);
byte[] encrypted = cipher.Encrypt(new byte[] { 1, 2, 3 });
byte[] original = cipher.Decrypt(encrypted);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
