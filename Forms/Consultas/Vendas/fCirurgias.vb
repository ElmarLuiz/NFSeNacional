Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CSText

Public Class fCirurgias
    Inherits CEOSoftware.ERP.Forms.CSForm

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal ObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing)
        Dim woForm As New fCirurgias
        Try
            If Not woForm.DesignMode Then
                woForm.cnsCirurgias.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub cnsCirurgias_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles cnsCirurgias.AntesAbrirConsulta
        Dim woBetween As ucBetween = cnsCirurgias.ParametroItem("clnRegInclusao").Controle

        If woBetween.Values(0).Trim = "" OrElse woBetween.Values(1).Trim = "" Then
            woBetween.Values(0) = Now.AddDays(-7)
            woBetween.Values(1) = Now
        End If
    End Sub
End Class