Imports CSText

Public Class fConsultaAtendimento
    Private Shared Property CodCliente As String = ""
    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal pCodCliente As String = "")
        Dim woForm As New fConsultaAtendimento
        Try
            If Not woForm.DesignMode Then
                CodCliente = pCodCliente
                woForm.ucCnsAtendimento.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub ucCnsAtendimento_AntesAbrirConsulta(ByRef sender As Object, ByVal NomeConsulta As String, ByVal TipoLayout As Base.mdlImprimeBase.TipoLayout) Handles ucCnsAtendimento.AntesAbrirConsulta
        If CodCliente.Trim <> "" Then
            CType(ucCnsAtendimento.ParametroItem("clnCodCliente").Controle, CSText.CSTextBox).Text = CodCliente
            CodCliente = ""
        Else
            CType(ucCnsAtendimento.ParametroItem("clnCodCliente").Controle, CSText.CSTextBox).Text = Bean.Cliente.FormatarCodigo(CType(ucCnsAtendimento.ParametroItem("clnCodCliente").Controle, CSText.CSTextBox).Text, woERP.Configuracao.FormatoCodCliente, woERP.Configuracao.Empresa.Codigo)
        End If
    End Sub
    Private Sub ucCnsAtendimento_ParametrosAdicionais(ByVal pNomeRelatorio As System.String, ByRef pParametrosNome() As System.String, ByRef pParametrosValor() As System.String) Handles ucCnsAtendimento.ParametrosAdicionais
        Try
            Dim woBetween As ucBetween = CType(ucCnsAtendimento.ParametroItem("clnDataAtendimento").Controle, ucBetween)
            Util.AddItemArray(pParametrosNome, "pPeriodo")
            Util.AddItemArray(pParametrosValor, "Período: " & woBetween.Values(0) & " a " & woBetween.Values(1))
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub ucCnsAtendimento_PageFooterBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles ucCnsAtendimento.PageFooterBeforePrint
        Dim woPageFooter As DevExpress.XtraReports.UI.PageFooterBand = sender
        For Each Band As DevExpress.XtraReports.UI.Band In woPageFooter.RootReport.Bands
            If Band.Name.ToUpper = "GFRODAPEATENDIMENTO" Then
                Dim woSaltarFolhaAtendimento As ParametroTipo = ucCnsAtendimento.ParametroItem("clnSaltarFolhaPorAtendimento")

                If Not woSaltarFolhaAtendimento Is Nothing Then
                    If CType(woSaltarFolhaAtendimento.Controle, CSCheckBox.CSCheckBox).Checked Then
                        Band.PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand
                    Else
                        Band.PageBreak = DevExpress.XtraReports.UI.PageBreak.None
                    End If
                End If
            End If
        Next
    End Sub
End Class