Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.UI.XRLabel
Imports System.Data

Public Class ImprimirConsultaNFCe
    Public Property RptMovimentoCaixa2 As XtraReport
    Public Property RptResumoCaixa2 As XtraReport

    Public Sub Imprimir(ByVal Table As DataTable, ByVal pNomeImpressora As String, ByVal tpImpressao As MontaConsulta.RelatorioEstado)

        If woERP.Protecao.NSerial = "2015010" OrElse woERP.dbADO.Banco.ToUpper = "CASCATINHA" OrElse woERP.dbADO.Banco.ToUpper = "CASCATINHA01" Then
            RptMovimentoCaixa2 = New xrMovimentoCaixa3(Table)
        Else
            RptMovimentoCaixa2 = New xrMovimentoCaixa2(Table)
        End If

        RptMovimentoCaixa2.DataSource = Table

        If TypeOf (RptMovimentoCaixa2) Is xrMovimentoCaixa2 Then
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa2).lbCodEmpresa.Text = woERP.Configuracao.Empresa.Codigo & "-" & woERP.Configuracao.Empresa.RazaoSocial
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa2).lbData.Text = DateTime.Now
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa2).lbUsuario.Text = woERP.Configuracao.Usuario.Codigo & "-" & woERP.Configuracao.Usuario.Nome
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa2).lbData.Text = DateTime.Now
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa2).lbUsuario.Text = woERP.Configuracao.Usuario.Codigo & "-" & woERP.Configuracao.Usuario.Nome
        Else
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa3).lbCodEmpresa.Text = woERP.Configuracao.Empresa.Codigo & "-" & woERP.Configuracao.Empresa.RazaoSocial
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa3).lbData.Text = DateTime.Now
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa3).lbUsuario.Text = woERP.Configuracao.Usuario.Codigo & "-" & woERP.Configuracao.Usuario.Nome
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa3).lbData.Text = DateTime.Now
            DirectCast(RptMovimentoCaixa2, xrMovimentoCaixa3).lbUsuario.Text = woERP.Configuracao.Usuario.Codigo & "-" & woERP.Configuracao.Usuario.Nome
        End If

        If tpImpressao = MontaConsulta.RelatorioEstado.reImprimir Then
            RptMovimentoCaixa2.Print(pNomeImpressora)
        ElseIf tpImpressao = MontaConsulta.RelatorioEstado.reVisualizar Then
            RptMovimentoCaixa2.ShowPreview()
        End If

    End Sub

    Public Sub ImprimirResumo(ByVal Table As DataTable, ByVal pNomeImpressora As String, ByVal tpImpressao As MontaConsulta.RelatorioEstado)

        If woERP.Protecao.NSerial = "2015010" OrElse woERP.dbADO.Banco.ToUpper = "CASCATINHA" OrElse woERP.dbADO.Banco.ToUpper = "CASCATINHA01" Then
            RptResumoCaixa2 = New xrResumoCaixa3()
        Else
            RptResumoCaixa2 = New xrResumoCaixa2()
        End If

        RptResumoCaixa2.DataSource = Table

        If TypeOf (RptResumoCaixa2) Is xrResumoCaixa2 Then
            DirectCast(RptResumoCaixa2, xrResumoCaixa2).GroupHeader1.GroupFields.Add(New GroupField("TipoMovimento", XRColumnSortOrder.Ascending))
            DirectCast(RptResumoCaixa2, xrResumoCaixa2).GroupHeader2.GroupFields.Add(New GroupField("NomeFormaPagamento", XRColumnSortOrder.Ascending))
            DirectCast(RptResumoCaixa2, xrResumoCaixa2).lbCodEmpresa.Text = woERP.Configuracao.Empresa.Codigo & "-" & woERP.Configuracao.Empresa.RazaoSocial
            DirectCast(RptResumoCaixa2, xrResumoCaixa2).lbData.Text = DateTime.Now
            DirectCast(RptResumoCaixa2, xrResumoCaixa2).lbUsuario2.Text = woERP.Configuracao.Usuario.Codigo & "-" & woERP.Configuracao.Usuario.Nome
        Else
            DirectCast(RptResumoCaixa2, xrResumoCaixa3).GroupHeader1.GroupFields.Add(New GroupField("TipoMovimento", XRColumnSortOrder.Ascending))
            DirectCast(RptResumoCaixa2, xrResumoCaixa3).GroupHeader1.GroupFields.Add(New GroupField("ControleMCB", XRColumnSortOrder.Ascending))
            DirectCast(RptResumoCaixa2, xrResumoCaixa3).GroupHeader2.GroupFields.Add(New GroupField("NomeFormaPagamento", XRColumnSortOrder.Ascending))
            DirectCast(RptResumoCaixa2, xrResumoCaixa3).lbCodEmpresa.Text = woERP.Configuracao.Empresa.Codigo & "-" & woERP.Configuracao.Empresa.RazaoSocial
            DirectCast(RptResumoCaixa2, xrResumoCaixa3).lbData.Text = DateTime.Now
            DirectCast(RptResumoCaixa2, xrResumoCaixa3).lbUsuario2.Text = woERP.Configuracao.Usuario.Codigo & "-" & woERP.Configuracao.Usuario.Nome
        End If
        RptResumoCaixa2.Margins.Top = 0

        If tpImpressao = MontaConsulta.RelatorioEstado.reImprimir Then
            RptResumoCaixa2.Print(pNomeImpressora)
        ElseIf tpImpressao = MontaConsulta.RelatorioEstado.reVisualizar Then
            RptResumoCaixa2.ShowPreview()
        End If
    End Sub
End Class
