Public Class Form1

    ' Demo-only password; a real caller should collect this from the user or a secrets store.
    Private Const DemoPassword As String = "Demo-P@ssw0rd!"

    Private ReadOnly demo As EncryptionDemo

    ' Used by the VB application framework and the designer. This is the only
    ' place that names a concrete encryption implementation.
    Public Sub New()
        Me.New(New AesEncryptionService())
    End Sub

    Public Sub New(encryptionService As IEncryptionService)
        InitializeComponent()
        demo = New EncryptionDemo(encryptionService)
    End Sub

    Private Async Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        ' Key derivation is deliberately slow, so keep it off the UI thread.
        btnSubmit.Enabled = False
        Try
            Dim result = Await Task.Run(Function() demo.Run("Test", DemoPassword))
            showtxt.Text = FormatResult(result)
        Finally
            btnSubmit.Enabled = True
        End Try
    End Sub

    Private Shared Function FormatResult(result As EncryptionDemoResult) As String
        Return "Word:" & result.Source & vbCrLf &
               "Encrypt:" & result.Encrypted & vbCrLf &
               "Decrypt:" & result.Decrypted
    End Function

End Class
