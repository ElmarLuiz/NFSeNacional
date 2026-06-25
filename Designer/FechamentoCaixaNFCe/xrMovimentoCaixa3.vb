Imports DevExpress.XtraReports
Imports System.Data

Public Class xrMovimentoCaixa3
    Dim wdMovimentacao As DataTable
    Dim wiPaginas As Integer = -1
    Public Sub New(ByRef pDataTable As DataTable)
        InitializeComponent()
        wdMovimentacao = pDataTable
        If wdMovimentacao.Rows.Count > 200 Then
            Me.RollPaper = False
        End If
    End Sub

    ''' <summary>
    '''Se tiver mais de uma página , o cabeçalho sair só na 1 página
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub Detail_BeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles Detail.BeforePrint
        If PrintingSystem.Document.PageCount <> wiPaginas Then
            Me.PageHeader.Visible = True
            wiPaginas = PrintingSystem.Document.PageCount
        Else
            Me.PageHeader.Visible = False
        End If
    End Sub
End Class