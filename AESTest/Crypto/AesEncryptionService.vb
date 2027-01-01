Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Password-based AES-256 encryption. Each call derives a fresh key from a random
''' salt and encrypts with a random IV; both are prepended to the output so no
''' secret material needs to be hard-coded or stored separately.
''' </summary>
Public Class AesEncryptionService
    Implements IEncryptionService

    Private Const SaltSize As Integer = 16
    Private Const IvSize As Integer = 16    ' AES block size
    Private Const HeaderSize As Integer = SaltSize + IvSize
    Private Const KeySize As Integer = 32
    Private Const Iterations As Integer = 100000

    ' Payload layout (before Base64): salt | IV | cipher text

    Public Function Encrypt(plainText As String, password As String) As String Implements IEncryptionService.Encrypt
        Dim salt = GenerateRandomBytes(SaltSize)
        Dim iv = GenerateRandomBytes(IvSize)
        Dim plainBytes = Encoding.UTF8.GetBytes(plainText)

        Using aes As Aes = Aes.Create()
            Using encryptor = aes.CreateEncryptor(DeriveKey(password, salt), iv)
                Dim cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length)

                Dim payload(HeaderSize + cipherBytes.Length - 1) As Byte
                Buffer.BlockCopy(salt, 0, payload, 0, SaltSize)
                Buffer.BlockCopy(iv, 0, payload, SaltSize, IvSize)
                Buffer.BlockCopy(cipherBytes, 0, payload, HeaderSize, cipherBytes.Length)
                Return Convert.ToBase64String(payload)
            End Using
        End Using
    End Function

    Public Function Decrypt(encryptedText As String, password As String) As String Implements IEncryptionService.Decrypt
        Dim payload = Convert.FromBase64String(encryptedText)

        ' Array.Copy throws ArgumentException if the payload is shorter than the header.
        Dim salt(SaltSize - 1) As Byte
        Array.Copy(payload, 0, salt, 0, SaltSize)
        Dim iv(IvSize - 1) As Byte
        Array.Copy(payload, SaltSize, iv, 0, IvSize)

        Using aes As Aes = Aes.Create()
            Using decryptor = aes.CreateDecryptor(DeriveKey(password, salt), iv)
                ' Decrypt straight out of the payload; no separate copy of the cipher text.
                Dim plainBytes = decryptor.TransformFinalBlock(payload, HeaderSize, payload.Length - HeaderSize)
                Return Encoding.UTF8.GetString(plainBytes)
            End Using
        End Using
    End Function

    Private Shared Function DeriveKey(password As String, salt As Byte()) As Byte()
        Using deriveBytes As New Rfc2898DeriveBytes(password, salt, Iterations)
            Return deriveBytes.GetBytes(KeySize)
        End Using
    End Function

    Private Shared Function GenerateRandomBytes(size As Integer) As Byte()
        Dim bytes(size - 1) As Byte
        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            rng.GetBytes(bytes)
        End Using
        Return bytes
    End Function

End Class
