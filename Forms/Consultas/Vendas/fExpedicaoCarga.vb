Imports CEOSoftware.ERP.Cadastros.Dados
Imports System.Drawing
Imports CSText

Public Class fExpedicaoCarga
    Inherits CEOSoftware.ERP.Forms.CSForm

    Private Shared Property ImgLogoAnterior As System.Drawing.Image

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
        Dim woForm As New fExpedicaoCarga
        Try
            If Not woForm.DesignMode Then
                ''Este formulario abre Dialog pois a logo do relatorio é diferente
                woForm.cnsExpedicaoCarga.AbrirConsulta(pNomeConsulta, pTipoLayout)

            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub fExpedicaoCarga_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles cnsExpedicaoCarga.AntesAbrirConsulta
        Dim woBetween As ucBetween = cnsExpedicaoCarga.ParametroItem("clnDataEmissao").Controle

        If woBetween.Values(0).Trim = "" OrElse woBetween.Values(1).Trim = "" Then
            woBetween.Values(0) = Now.AddDays(-7)
            woBetween.Values(1) = Now
        End If
    End Sub

    Private Sub cnsExpedicaoCarga_AntesExecutarComandoSQL(ByRef pComandoSQL As System.Object) Handles cnsExpedicaoCarga.AntesExecutarComandoSQL
        If CType(cnsExpedicaoCarga.ParametroItem("clnIncluirPedidosFaturados").Controle, CSCheckBox.CSCheckBox).Checked Then
            pComandoSQL = pComandoSQL.Replace("NotaSaida.Situacao in ('0', '1')", "NotaSaida.Situacao in ('0', '1', 'F')")
        End If
        pComandoSQL &= " And NotaSaida.CodEmpresa = " & woERP.Configuracao.Empresa.Codigo
    End Sub
End Class