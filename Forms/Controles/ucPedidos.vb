Imports CSText

Public Class ucPedidos

    Public Event AbrirPedido(Numero As String, CodEmpresa As Integer)

    Public Property CodCliente As String = ""

    Private Sub ucConsultaPedidos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ucConsultaPedidos.PainelVisivel = False
        Me.ucConsultaPedidos.ExibirTituloGrid = False
        Me.ucConsultaPedidos.ExibirRodapeGrid = False
        Me.ucConsultaPedidos.btnInutilizarNumeracao.Visible = False
        Me.ucConsultaPedidos.btnExportar.Visible = True
        Me.ucConsultaPedidos.ExibirPainelAgrupamento = False
        Me.ucConsultaPedidos.ExibirPainelFiltro = False
        Me.ucConsultaPedidos.FecharVisivel = False
    End Sub

    Public Sub AbrirConsulta()
        ucConsultaPedidos.AbrirConsultaSemForm("Consulta Pedidos", CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico)
    End Sub

    Private Sub ucCnsAtendimentos_ConsultaCustomColumnDisplayText(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs) Handles ucConsultaPedidos.ConsultaCustomColumnDisplayText
        If e.Column.Caption = "Situação" Then
            If e.DisplayText.Trim <> "" AndAlso IsNumeric(e.DisplayText.Trim) Then
                Select Case e.Value
                    Case "C"
                        e.DisplayText = "Cancelado"
                    Case "F"
                        e.DisplayText = "Faturado"
                    Case Else
                        e.DisplayText = "Pendente"
                End Select
            End If
        End If
    End Sub

    Private Sub ucConsultaPedidos_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles ucConsultaPedidos.AntesAbrirConsulta


        ucConsultaPedidos.ParametroItemLabel("lbclnCodCliente").Visible = False
        ucConsultaPedidos.ParametroItem("clnCodCliente").Controle.Visible = True
        ucConsultaPedidos.ParametroItem("clnCodCliente").Controle.Text = Me.CodCliente

        Dim wiNumMeses As Integer = woERP.dbADO.ValorCampoNumerico("select coalesce(max(Conteudo), 5) from ConfiguracaoVariavel where NomeVariavel = 'CNT_LIMITE_HISTORICO_REGISTRO_MESES_VARIAVEL'") * (-1)

        CType(ucConsultaPedidos.ParametroItem("clnDataEmissao").Controle, ucBetween).Values = New String() {woERP.dbADO.DataAtualSGBD.AddMonths(wiNumMeses).ToString, woERP.dbADO.DataAtualSGBD.ToString}
    End Sub

    Private Sub ucConsultaPedidos_DepoisAbrirConsulta(ByVal sender As System.Object, ByRef DataTable As System.Data.DataTable, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles ucConsultaPedidos.DepoisAbrirConsulta
        ucConsultaPedidos.ParametroItem("clnCodCliente").Controle.Visible = False
    End Sub

    Public Sub ZerarDataSource()
        If ucConsultaPedidos.DataSource IsNot Nothing Then
            ucConsultaPedidos.DataSource.Clear()
        End If
    End Sub

    Private Sub ucConsultaPedidos_ConsultaRowClick(sender As System.Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs) Handles ucConsultaPedidos.ConsultaRowClick
        If e.Clicks = 2 Then
            Dim woRow As Data.DataRow = ucConsultaPedidos.gvPrincipal.GetDataRow(ucConsultaPedidos.gvPrincipal.FocusedRowHandle)

            If Not woRow Is Nothing Then
                RaiseEvent AbrirPedido(woRow("Numero"), woRow("CodEmpresa"))
            End If

            woRow = Nothing
        End If
    End Sub
End Class
