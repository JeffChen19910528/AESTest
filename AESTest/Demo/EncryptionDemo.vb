''' <summary>
''' Runs an encrypt/decrypt round trip. Has no UI dependency.
''' </summary>
Public Class EncryptionDemo

    Private ReadOnly encryptionService As IEncryptionService

    Public Sub New(encryptionService As IEncryptionService)
        If encryptionService Is Nothing Then Throw New ArgumentNullException(NameOf(encryptionService))
        Me.encryptionService = encryptionService
    End Sub

    Public Function Run(source As String, password As String) As EncryptionDemoResult
        Dim encrypted = encryptionService.Encrypt(source, password)
        Dim decrypted = encryptionService.Decrypt(encrypted, password)
        Return New EncryptionDemoResult(source, encrypted, decrypted)
    End Function

End Class
