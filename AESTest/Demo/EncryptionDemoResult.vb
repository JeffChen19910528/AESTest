Public Class EncryptionDemoResult

    Public ReadOnly Property Source As String
    Public ReadOnly Property Encrypted As String
    Public ReadOnly Property Decrypted As String

    Public Sub New(source As String, encrypted As String, decrypted As String)
        Me.Source = source
        Me.Encrypted = encrypted
        Me.Decrypted = decrypted
    End Sub

End Class
