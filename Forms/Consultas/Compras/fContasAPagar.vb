Imports CEOSoftware.Util

Imports System.Data
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CSText

Public Class fContasAPagar

#Region "Variáveis e Enum"
    Private Enum csDataSelecao
        [DataEmissao]
        [DataEntrada]
        [DataPagamento]
        [DataPrevista]
        [DataVencimento]
    End Enum
#End Region

#Region "Métodos e Funções"
    Public Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
        Dim woForm As New fContasAPagar
        If Not woForm.DesignMode Then
            woForm.CnsContasAPagar.AbrirConsulta(pNomeConsulta, pTipoLayout)
        End If
    End Sub

    Private Sub MFDefineParametros(ByVal sender As Object)

        Dim woReport As DevExpress.XtraReports.UI.XtraReport = CType(sender.RootReport, DevExpress.XtraReports.UI.XtraReport)

        Dim woBetween As ucBetween = CnsContasAPagar.ParametroItem("clnDataBuscar").Controle

        woReport.Parameters("pPeriodo").Value = "Período de " & woBetween.Values(0) & " até " & woBetween.Values(1)
    End Sub
#End Region

#Region "Eventos"

    Private Sub CnsContasAPagar_ControlChange(ByVal sender As System.Object) Handles CnsContasAPagar.ControlChange

        If sender.Parent.Tag = "DataSelecao" Then
            Select Case DirectCast(CnsContasAPagar.ParametroItem("clnDataSelecao").Controle.ListIndex, csDataSelecao)
                Case csDataSelecao.DataEmissao
                    CnsContasAPagar.ParametroItem("clnDataBuscar").NomeCampo = csDataSelecao.DataEmissao.ToString
                Case csDataSelecao.DataEntrada
                    CnsContasAPagar.ParametroItem("clnDataBuscar").NomeCampo = csDataSelecao.DataEmissao.ToString
                Case csDataSelecao.DataPagamento
                    CnsContasAPagar.ParametroItem("clnDataBuscar").NomeCampo = csDataSelecao.DataEmissao.ToString
                Case csDataSelecao.DataPrevista
                    CnsContasAPagar.ParametroItem("clnDataBuscar").NomeCampo = csDataSelecao.DataEmissao.ToString
                Case csDataSelecao.DataVencimento
                    CnsContasAPagar.ParametroItem("clnDataBuscar").NomeCampo = csDataSelecao.DataEmissao.ToString
            End Select
        End If

    End Sub
    Private Sub CnsContasAPagar_PageHeaderBeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles CnsContasAPagar.PageHeaderBeforePrint

        Dim woTable As DataTable = CnsContasAPagar.DataSource

        If woTable Is Nothing OrElse woTable.Rows.Count = 0 Then
            Throw New Exception("Nenhum registro encontrado.")
        End If

        Try
            MFDefineParametros(sender)
        Finally
            woTable = Nothing
        End Try
    End Sub
#End Region

End Class