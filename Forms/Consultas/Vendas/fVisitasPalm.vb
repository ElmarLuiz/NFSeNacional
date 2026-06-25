Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CSText

Public Class fVisitasPalm
    Inherits CEOSoftware.ERP.Forms.CSForm


    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal ObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing)
        Dim woForm As New fVisitasPalm
        Try
            If Not woForm.DesignMode Then
                woForm.cnsVIsitasPalm.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub cnsVIsitasPalm_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles cnsVIsitasPalm.AntesAbrirConsulta
        Dim woBetween As ucBetween = cnsVIsitasPalm.ParametroItem("clnDataVisita").Controle

        If woBetween.Values(0).Trim = "" OrElse woBetween.Values(1).Trim = "" Then
            woBetween.Values(0) = Now
            woBetween.Values(1) = Now.AddDays(7)
        End If
    End Sub

End Class