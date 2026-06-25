Imports CEOSoftware.ERP.Cadastros.Dados

Public Class fBens
    Inherits CEOSoftware.ERP.Forms.CSForm

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
        Dim woForm As New fBens
        Try
            If Not woForm.DesignMode Then
                woForm.ucBens.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub ucBens_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles ucBens.AntesAbrirConsulta
        Dim woDataInicio As ParametroTipo = ucBens.ParametroItem("txDataInicio")
        Dim woDataFim As ParametroTipo = ucBens.ParametroItem("txDataFim")

        If woDataFim.Controle.Text.ToString.Trim = "" OrElse woDataInicio.Controle.Text.ToString.Trim = "" Then
            woDataFim.Controle.Text = Now
            woDataInicio.Controle.Text = Now.AddDays(-7)
        End If
    End Sub
End Class