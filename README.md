# AESTest

A minimal Windows Forms (VB.NET, .NET Framework 4.6.1) demo app that encrypts and
decrypts a string using AES and displays the result.

## Structure

- `AESTest/Crypto/IEncryptionService.vb` — encryption abstraction (`Encrypt` / `Decrypt`).
- `AESTest/Crypto/AesEncryptionService.vb` — AES-256 implementation. Derives the key
  from a password via PBKDF2 (`Rfc2898DeriveBytes`) with a random salt, and encrypts
  with a random IV. The salt and IV are prepended to the ciphertext and the whole
  payload is Base64-encoded, so no key material needs to be stored or hard-coded.
- `AESTest/Demo/EncryptionDemo.vb` — runs the encrypt/decrypt round trip through
  `IEncryptionService` and returns an `EncryptionDemoResult`. No UI dependency.
- `AESTest/Form1.vb` — UI layer. Runs the demo off the UI thread and formats the
  result. The service is injected through the constructor; only the parameterless
  constructor names the concrete `AesEncryptionService`.

## Running

Open `AESTest.sln` in Visual Studio (or run `dotnet build AESTest.sln`) and start
the `AESTest` project. Click **submit** to encrypt and decrypt the sample string
`"Test"` and view the result.

## Notes

- The demo password in `Form1.vb` is for demonstration only; a real application
  should collect it from the user or a secrets store rather than hard-coding it.
- Earlier versions of this project used DES with a hard-coded key/IV, which is
  insecure. It has been replaced with password-derived AES-256 as described above.
