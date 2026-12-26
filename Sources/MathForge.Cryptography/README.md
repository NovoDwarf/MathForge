# MathForge.Cryptography

> **Release status:** Deferred from MathForge 1.1.0. This source project is not packaged in that release.

Classical cipher implementations for studying substitution and transposition. The package provides reversible transformations over byte sequences; these historical ciphers do not provide modern confidentiality, integrity or authentication.

> **Security:** Do not use these algorithms to protect application secrets, passwords or sensitive data. Use the .NET cryptographic APIs for production security.

## Selected APIs

- **Cipher contracts** — `Cipher`
- **Monoalphabetic substitution** — `CaesarCipher`, `AtbashCipher`, `AffineCipher`
- **Polyalphabetic substitution** — `VigenereCipher`, `BeaufortCipher`, `AutokeyCipher`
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
