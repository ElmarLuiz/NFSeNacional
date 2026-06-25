Imports CEOSoftware.Util

Imports System.Data
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CSText

Public Class fContasReceber
    Inherits CEOSoftware.ERP.Forms.CSForm

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal ObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing)
        Dim woForm As New fContasReceber
        Try
            If Not woForm.DesignMode Then
                ''woForm.MFConfigTextBox()
                woForm.cnsContasReceber.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub cnsContasReceber_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles cnsContasReceber.AntesAbrirConsulta
        Dim woBetween As ucBetween = cnsContasReceber.ParametroItem("clnDataPrevista").Controle

        If woBetween.Values(0).Trim = "" OrElse woBetween.Values(1).Trim = "" Then
            woBetween.Values(0) = Now.AddDays(-7)
            woBetween.Values(1) = Now
        End If
    End Sub
    Private Sub cnsContasReceber_DepoisMontarWhere(ByRef pWhere As System.String) Handles cnsContasReceber.DepoisMontarWhere
        If pWhere.Trim <> "" Then
            pWhere &= " and aReceber.CodEmpresa = " & woERP.Configuracao.Empresa.Codigo
        End If
    End Sub
    Private Sub cnsContasReceber_PageHeaderBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles cnsContasReceber.PageHeaderBeforePrint

        Dim woTable As DataTable = cnsContasReceber.DataSource

        If woTable Is Nothing OrElse woTable.Rows.Count = 0 Then Throw New Exception("Nenhum registro encontrado.")

        Dim woSaltarFolhaCliente As ParametroTipo = cnsContasReceber.ParametroItem("clnSaltarFolhaPorCliente")

        If Not woSaltarFolhaCliente Is Nothing Then
            cnsContasReceber.GroupHeadPageBreak = CType(woSaltarFolhaCliente.Controle, CSCheckBox.CSCheckBox).Checked
        End If

        Dim woPageFooter As DevExpress.XtraReports.UI.PageHeaderBand = sender

        For Each Band As DevExpress.XtraReports.UI.Band In woPageFooter.RootReport.Bands
            If TypeName(Band) = "GroupFooterBand" AndAlso Band.Name = "gfObsCliente" Then
                Dim woImprimirMensagem As ParametroTipo = cnsContasReceber.ParametroItem("clnImprimirMensagemDoCliente")

                If Not woImprimirMensagem Is Nothing Then
                    CType(Band, DevExpress.XtraReports.UI.GroupFooterBand).Visible = CType(woImprimirMensagem.Controle, CSCheckBox.CSCheckBox).Checked
                End If
            End If
        Next

        'MFDefineParametros(sender)
    End Sub

    'Private Sub MFDefineParametros(ByVal sender As Object)

    '    Dim woReport As DevExpress.XtraReports.UI.XtraReport = CType(sender.RootReport, DevExpress.XtraReports.UI.XtraReport)

    '    For i As Short = 0 To woReport.Parameters.Count - 1
    '        Select Case woReport.Parameters(i).Name
    '            Case "pCodNomeEmpresa" : woReport.Parameters("pCodNomeEmpresa").Value = woERP.Configuracao.Empresa.Codigo & " - " & woERP.Configuracao.Empresa.NomeFantasia ''Empresa
    '            Case "pCodNomeUsuario" : woReport.Parameters("pCodNomeUsuario").Value = woERP.Configuracao.Usuario.Codigo & " - " & woERP.Configuracao.Usuario.Nome ''Usuario
    '            Case "pVersao" : woReport.Parameters("pVersao").Value = woERP.SistemaVersao
    '            Case "pPeriodo" : woReport.Parameters("pPeriodo").Value = "Período de " & cnsContasReceber.ParametroItem("clnDataPrevista").Controle.Values(0) & " até " & cnsContasReceber.ParametroItem("clnDataPrevista").Controle.Values(1)
    '        End Select
    '    Next

    'End Sub
End Class