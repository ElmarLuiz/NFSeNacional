Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports CEOSoftware.Util

Public Class xrCodigoBarrasMoldeBasico

    Private woImagem As Image = Nothing

    Private Sub lblCodigodeBarra_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblCodigodeBarra.TextChanged
        lblNumCodigoBarra.Text = lblCodigodeBarra.Text
        'lblNumCodigoBarra1.Text = lblCodigodeBarra.Text
    End Sub

    Private wiLine As Integer = 0
    Private Sub pnlEtiqueta_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles pnlEtiqueta.BeforePrint
        Dim wiCodigo As Long = CEOSoftware.Util.MFVal(Mid(CType(CType(pnlEtiqueta.Parent.Parent, DevExpress.XtraReports.UI.XtraReport).DataSource, Data.DataTable).Rows(wiLine)(0).ToString, 1, 12))
        Dim wsSerie As String = CType(CType(pnlEtiqueta.Parent.Parent, DevExpress.XtraReports.UI.XtraReport).DataSource, Data.DataTable).Rows(wiLine)(0).ToString
        Dim wsLote As String = CType(CType(pnlEtiqueta.Parent.Parent, DevExpress.XtraReports.UI.XtraReport).DataSource, Data.DataTable).Rows(wiLine)(1).ToString
        Dim wsDataValidade As String = CType(CType(pnlEtiqueta.Parent.Parent, DevExpress.XtraReports.UI.XtraReport).DataSource, Data.DataTable).Rows(wiLine)(2).ToString

        lblCodigodeBarra.Text = Format(wiCodigo, "100000000000")

        lblNumCodigoBarra.Text = lblCodigodeBarra.Text
        wiLine += 1

        lbTelefone.Text = "PABX: " & MFFormatarTelefone(pTelefone.Value)
        lbRespTecnico.Text = "R.T.: " & pRespTecnico.Value
        lbCRF.Text = "CRF: " & pCRFNumero.Value
        lbSerie.Text = "Nº Ctr.Adm.: " & wsSerie
        lbLote.Text = "Lote: " & wsLote & " "
        lbDataValidade.Text = MFFormatarData(wsDataValidade)
        lbRamal.Text = "SAC: Ramal " & pRamal.Value
        lbSite.Text = pSite.Value

        If MFExisteArquivo(pLocalImagem.Value.ToString) Then
            If woImagem Is Nothing Then
                woImagem = New Bitmap(pLocalImagem.Value.ToString)
            End If
            XrPictureBox1.Image = woImagem
        End If

        lblCodigodeBarra1.Text = lblCodigodeBarra.Text
        lbSerie1.Text = wsSerie
        lbLote1.Text = wsLote

        lblCodigodeBarra2.Text = lblCodigodeBarra.Text
        lbSerie2.Text = wsSerie
        lbLote2.Text = wsLote

        lblCodigodeBarra3.Text = lblCodigodeBarra.Text
        lbSerie3.Text = wsSerie
        lbLote3.Text = wsLote

        lblCodigodeBarra4.Text = lblCodigodeBarra.Text
        lbSerie4.Text = wsSerie
        lbLote4.Text = wsLote
    End Sub

End Class