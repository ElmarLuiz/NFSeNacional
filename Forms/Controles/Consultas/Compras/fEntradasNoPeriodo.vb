Imports CEOSoftware.Util

Public Class fEntradasNoPeriodo

    Enum csDataSelecao
        DataDigitacao
        DataEmissao
        DataEntrada
    End Enum

#Region "Evento"
    Private Sub fEntradasNoPeriodo_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        ''If Not DesignMode Then
        ''    ucRelatorioEntrada.ExecutarGravacao()
        ''End If
    End Sub

    Private Sub fEntradasNoPeriodo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not DesignMode AndAlso Not woErp Is Nothing Then
            Me.LookAndFeel.SkinName = woErp.NomeSkin
        End If
    End Sub

    Private Sub ucRelatorioEntrada_ParametroClick(ByVal sender As System.Object) Handles ucRelatorioEntrada.ControlChange

        If sender.Parent.Tag = "DataSelecao" Then
            Select Case DirectCast(ucRelatorioEntrada.Parametros(2).Controle.ListIndex, csDataSelecao)
                Case csDataSelecao.DataDigitacao
                    ucRelatorioEntrada.Parametros(0).NomeCampo = csDataSelecao.DataDigitacao.ToString
                    ucRelatorioEntrada.Parametros(1).NomeCampo = csDataSelecao.DataDigitacao.ToString
                Case csDataSelecao.DataEmissao
                    ucRelatorioEntrada.Parametros(0).NomeCampo = csDataSelecao.DataEmissao.ToString
                    ucRelatorioEntrada.Parametros(1).NomeCampo = csDataSelecao.DataEmissao.ToString
                Case csDataSelecao.DataEntrada
                    ucRelatorioEntrada.Parametros(0).NomeCampo = csDataSelecao.DataEntrada.ToString
                    ucRelatorioEntrada.Parametros(1).NomeCampo = csDataSelecao.DataEntrada.ToString
            End Select
        Else
            ''Somente Compras *********************
            If ucRelatorioEntrada.Parametros(3).Controle.Checked Then
                ucRelatorioEntrada.Parametros(3).Valor = True.ToString
            Else
                ucRelatorioEntrada.Parametros(3).Valor = False.ToString
            End If

            ''Somente Transferências *********************
            If ucRelatorioEntrada.Parametros(4).Controle.Checked Then
                ucRelatorioEntrada.Parametros(4).Valor = True.ToString
            Else
                ucRelatorioEntrada.Parametros(4).Valor = False.ToString
            End If
        End If
    End Sub

#End Region

#Region "Funções  e Métodos"
    Public Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As TipoLayout)
        Dim woForm As New fEntradasNoPeriodo
        If Not woForm.DesignMode Then
            woForm.MFConfigTextBox()
            woForm.ucRelatorioEntrada.AbrirConsulta(pNomeConsulta, pTipoLayout)
        End If
    End Sub

    Private Sub MFConfigTextBox()

        Dim wdInicio As Date = woErp.dbADO.SGBD.Data.AddDays(-7)
        Dim wdTermino As Date = woErp.dbADO.SGBD.Data

        ucRelatorioEntrada.Parametros(0).Controle.Text = wdInicio
        ucRelatorioEntrada.Parametros(1).Controle.Text = wdTermino

    End Sub

#End Region

End Class