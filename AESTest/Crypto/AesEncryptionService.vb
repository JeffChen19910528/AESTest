Imports System.IO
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
    Private Const KeySize As Integer = 32
    Private Const Iterations As Integer = 100000

    Public Function Encrypt(plainText As String, password As String) As String Implements IEncryptionService.Encrypt
        Dim salt = GenerateRandomBytes(SaltSize)
        Dim key = DeriveKey(password, salt)

        Using aes As Aes = Aes.Create()
            aes.Key = key
            aes.GenerateIV()

            Using ms As New MemoryStream()
                ms.Write(salt, 0, salt.Length)
                ms.Write(aes.IV, 0, aes.IV.Length)

                Using cs As New CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write)
                    Dim plainBytes = Encoding.UTF8.GetBytes(plainText)
                    cs.Write(plainBytes, 0, plainBytes.Length)
                    cs.FlushFinalBlock()
                    Return Convert.ToBase64String(ms.ToArray())
                End Using
            End Using
        End Using
    End Function

    Public Function Decrypt(encryptedText As String, password As String) As String Implements IEncryptionService.Decrypt
        Dim payload = Convert.FromBase64String(encryptedText)

        Dim salt(SaltSize - 1) As Byte
        Array.Copy(payload, 0, salt, 0, SaltSize)

        Using aes As Aes = Aes.Create()
            Dim iv(aes.IV.Length - 1) As Byte
            Array.Copy(payload, SaltSize, iv, 0, iv.Length)

            Dim cipherOffset = SaltSize + iv.Length
            Dim cipherBytes(payload.Length - cipherOffset - 1) As Byte
            Array.Copy(payload, cipherOffset, cipherBytes, 0, cipherBytes.Length)

            aes.Key = DeriveKey(password, salt)
            aes.IV = iv

            Using ms As New MemoryStream()
                Using cs As New CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write)
                    cs.Write(cipherBytes, 0, cipherBytes.Length)
                    cs.FlushFinalBlock()
                    Return Encoding.UTF8.GetString(ms.ToArray())
                End Using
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
