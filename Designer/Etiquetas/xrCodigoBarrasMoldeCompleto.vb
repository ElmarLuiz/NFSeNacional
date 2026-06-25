Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports CEOSoftware.Util

Public Class xrCodigoBarrasMoldeCompleto

    Private wiLine As Integer = 0

    Private Sub xrCodigoBarrasMoldeCompleto_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles MyBase.BeforePrint
        
    End Sub

    Private Sub Detail_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles Detail.BeforePrint
        Dim wiCodigo As Long = CEOSoftware.Util.MFVal(Mid(CType(DataSource, Data.DataTable).Rows(wiLine)(0).ToString, 1, 12))
        Dim wsSerie As String = CType(DataSource, Data.DataTable).Rows(wiLine)(0).ToString
        Dim wsLote As String = CType(DataSource, Data.DataTable).Rows(wiLine)(1).ToString

        lblCodigodeBarra1.Text = Format(CEOSoftware.Util.MFVal(Mid(CType(DataSource, Data.DataTable).Rows(wiLine)(0).ToString, 1, 12)), "100000000000")
        lbSerie1.Text = CType(DataSource, Data.DataTable).Rows(wiLine)(0).ToString
        lbLote1.Text = wsLote
        wiLine += 1
    End Sub
End Class