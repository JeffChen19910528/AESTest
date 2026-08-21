Public Interface IEncryptionService

    ''' <summary>Encrypts plain text using the given password, returning a Base64-encoded payload.</summary>
    Function Encrypt(plainText As String, password As String) As String

    ''' <summary>Decrypts a Base64-encoded payload produced by Encrypt using the given password.</summary>
    Function Decrypt(encryptedText As String, password As String) As String

End Interface
