Imports DevExpress.XtraReports
Imports System.Data

Public Class xrCobrancaPIX
    Public Property LogoBanco As String
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub imgLogoBanco_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles imgLogoBanco.BeforePrint
        imgLogoBanco.ImageUrl = LogoBanco
    End Sub
End Class