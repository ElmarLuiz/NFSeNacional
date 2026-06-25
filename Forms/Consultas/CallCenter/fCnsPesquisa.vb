Imports CSText

Public Class fCnsPesquisa
    Inherits CEOSoftware.ERP.Forms.CSForm

    Private Shared Property CodCliente As String = ""

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal pCodCliente As String = "")
        Dim woForm As New fCnsPesquisa
        Try
            If Not woForm.DesignMode Then
                CodCliente = pCodCliente
                woForm.ucCnsPesquisa.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub ucCnsPesquisa_PageFooterBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles ucCnsPesquisa.PageFooterBeforePrint
        Dim woPageFooter As DevExpress.XtraReports.UI.PageFooterBand = sender
        For Each Band As DevExpress.XtraReports.UI.Band In woPageFooter.RootReport.Bands
            If Band.Name.ToUpper = "GFRODAPECAMPANHA" Then
                Dim woSaltarFolhaAtendimento As ParametroTipo = ucCnsPesquisa.ParametroItem("clnSaltarFolhaPorCampanha")

                If Not woSaltarFolhaAtendimento Is Nothing Then
                    If CType(woSaltarFolhaAtendimento.Controle, CSCheckBox.CSCheckBox).Checked Then
                        Band.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand
                    Else
                        Band.PageBreak = DevExpress.XtraReports.UI.PageBreak.None
                    End If
                End If
            End If
        Next
    End Sub

    Private Sub ucCnsPesquisa_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles ucCnsPesquisa.AntesAbrirConsulta
        If CodCliente.Trim <> "" Then
            CType(ucCnsPesquisa.ParametroItem("clnDataInicio").Controle, ucBetween).Values = New String() {"", ""}
            CType(ucCnsPesquisa.ParametroItem("clnCodCliente").Controle, CSText.CSTextBox).Text = CodCliente
            CodCliente = ""
        End If
    End Sub
End Class