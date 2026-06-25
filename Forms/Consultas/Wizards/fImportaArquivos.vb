Imports CEOSoftware.Util

Public Class fImportaArquivos
    Inherits DevExpress.XtraEditors.XtraForm

    Public Property NomeConsulta As String
    Public Property Relatorios As New List(Of String)

    Private wsPath As String = ""

    Private Sub fImportaArquivos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        wpConfiguracao.AllowNext = False
    End Sub

    Private Sub btAbrirArquivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btAbrirArquivo.Click
        If opdLayout.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            Dim waFiles As String() = opdLayout.FileNames

            lbcRelatorios.Items.Clear()
            wsPath = MFNomeDiretorio(waFiles(0))
            txFileName.Text = wsPath

            For Each FileName As String In waFiles
                Relatorios.Add(FileName)
                lbcRelatorios.Items.Add(MFNomeArquivo(FileName), 0)
            Next
            If Relatorios.Count > 0 Then
                wpConfiguracao.AllowNext = True
            End If
        End If
    End Sub

End Class