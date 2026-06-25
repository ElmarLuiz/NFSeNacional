Imports CEOSoftware.ERP.Cadastros.Dados
Imports System.Data
Imports CEOSoftware.ERP.Tabelas
Imports CEOSoftware.Util
Imports CSText

Public Class fRequisicaoCompras
    Inherits CEOSoftware.ERP.Forms.CSForm

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
        Dim woForm As New fRequisicaoCompras
        Try
            If Not woForm.DesignMode Then
                woForm.cnsRequisicaoCompras.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub cnsProdutos_AntesAbrirConsulta(ByRef sender As System.Object, NomeConsulta As System.String, TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles cnsRequisicaoCompras.AntesAbrirConsulta
        Dim woBetween As ucBetween = cnsRequisicaoCompras.ParametroItem("clnDataPedido").Controle

        If woBetween.Values(0).Trim = "" OrElse woBetween.Values(1).Trim = "" Then
            woBetween.Values(0) = Now.AddDays(-7)
            woBetween.Values(1) = Now
        End If
    End Sub
End Class