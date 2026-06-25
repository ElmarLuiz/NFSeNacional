Imports CSText

Public Class fConsultaPedidos

    Public Const CNT_PEDIDO_TODOS As Integer = 0
    Public Const CNT_PEDIDO_FATURADOS As Integer = 1
    Public Const CNT_PEDIDO_CANCELADO As Integer = 2
    Public Const CNT_PEDIDO_PENDENTES As Integer = 3

    Protected Shared Property CodCliente As String = ""

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal pCodCliente As String = "")
        Dim woForm As New fConsultaPedidos
        Try
            If Not woForm.DesignMode Then
                CodCliente = pCodCliente
                woForm.ucConsultaPedidos.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub ucConsultaPedidos_AntesAbrirConsulta(ByRef sender As Object, ByVal NomeConsulta As String, ByVal TipoLayout As Base.mdlImprimeBase.TipoLayout) Handles ucConsultaPedidos.AntesAbrirConsulta
        If CodCliente.Trim <> "" Then
            CType(ucConsultaPedidos.ParametroItem("clnCodCliente").Controle, CSText.CSTextBox).Text = CodCliente
            CType(ucConsultaPedidos.ParametroItem("clnDataEmissao").Controle, ucBetween).Values = New String() {"", ""}
            CodCliente = ""
        End If
    End Sub
End Class