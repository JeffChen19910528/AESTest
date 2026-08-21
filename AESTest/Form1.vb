Public Class Form1

    ' Demo-only password; a real caller should collect this from the user or a secrets store.
    Private Const DemoPassword As String = "Demo-P@ssw0rd!"

    Private ReadOnly encryptionService As IEncryptionService = New AesEncryptionService()

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim source As String = "Test"
        Dim encrypted As String = encryptionService.Encrypt(source, DemoPassword)
        Dim decrypted As String = encryptionService.Decrypt(encrypted, DemoPassword)

        showtxt.Text = "Word:" + source + vbCrLf +
                       "Encrypt:" + encrypted + vbCrLf +
                       "Decrypt:" + decrypted
    End Sub

End Class
