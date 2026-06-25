Imports CEOSoftware.Util
Imports System.Data
Imports CSText

Public Class fConsultaCotacoes

    Private Shared Property CodCliente As String = ""
    Private Shared Property TipoCotacao As Integer = CNT_TIPO_COTACAO_TODAS

    Public Const CNT_TIPO_COTACAO_TODAS As Integer = -1
    Public Const CNT_TIPO_COTACAO_NAO_CONSUMADA As Integer = 0
    Public Const CNT_TIPO_COTACAO_CONSUMADA As Integer = 1
    Public Const CNT_TIPO_COTACAO_EM_ABERTO As Integer = 2

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal pCodCliente As String = "", Optional ByVal pTipoCotacao As Integer = CNT_TIPO_COTACAO_TODAS)
        Dim woForm As New fConsultaCotacoes
        Try
            If Not woForm.DesignMode Then
                CodCliente = pCodCliente
                TipoCotacao = pTipoCotacao
                woForm.ucCnsConsultaCotacoes.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub UcConsultaCotacoes_AntesAbrirConsulta(ByRef sender As Object, ByVal NomeConsulta As String, ByVal TipoLayout As Base.mdlImprimeBase.TipoLayout) Handles ucCnsConsultaCotacoes.AntesAbrirConsulta
        If CodCliente.Trim <> "" Then
            CType(ucCnsConsultaCotacoes.ParametroItem("clnCodCliente").Controle, CSText.CSTextBox).Text = CodCliente
            CType(ucCnsConsultaCotacoes.ParametroItem("clnDataUltimaIteracao").Controle, ucBetween).Values() = New String() {"", ""}
            CodCliente = ""
        End If
        If TipoCotacao = CNT_TIPO_COTACAO_NAO_CONSUMADA Then

            CType(ucCnsConsultaCotacoes.ParametroItem("clnCotacao").Controle, CSComboBox.CSComboBox).ListIndex = Array.IndexOf(CType(ucCnsConsultaCotacoes.ParametroItem("clnCotacao").Controle, CSComboBox.CSComboBox).Values, CNT_TIPO_COTACAO_NAO_CONSUMADA.ToString)
            CType(ucCnsConsultaCotacoes.ParametroItem("clnCotacao").Controle, CSComboBox.CSComboBox).Enabled = False
            TipoCotacao = CNT_TIPO_COTACAO_TODAS
        End If
    End Sub

    Private Sub ucCnsConsultaCotacoes_ConsultaCustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs) Handles ucCnsConsultaCotacoes.ConsultaCustomColumnDisplayText
        If e.Value IsNot Nothing Then
            Select Case e.Column.Name.ToUpper
                Case "COLCOTACAO"
                    Select Case e.Value.ToString
                        Case "0"
                            e.DisplayText = "Não consumada"
                        Case "1"
                            e.DisplayText = "Consumada"
                        Case "2"
                            e.DisplayText = "Em aberto"
                    End Select
                    e.Column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
                Case "COLAVISOCLIENTE"
                    Select Case e.Value.ToString
                        Case "0"
                            e.DisplayText = "Não avisar"
                        Case "1"
                            e.DisplayText = "Aguardando aviso"
                        Case "2"
                            e.DisplayText = "Avisado"
                    End Select
                    e.Column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
                Case "COLSITUACAO"
                    Select Case e.Value.ToString
                        Case "0"
                            e.DisplayText = "Liberado"
                        Case "1"
                            e.DisplayText = "Criticado"
                        Case "F"
                            e.DisplayText = "Faturado"
                        Case "C"
                            e.DisplayText = "Cancelado"
                        Case "D"
                            e.DisplayText = "Devolvido"
                    End Select
            End Select
        End If

    End Sub
End Class