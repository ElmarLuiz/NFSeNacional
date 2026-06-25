Imports CSText

Public Class ucAtendimento

    Public Property CodCliente As String = ""
    Private woAtendimento As New CEOSoftware.ERP.Cadastros.Dados.Atendimento

    Public Event AbrirAtendimento(Atendimento As CEOSoftware.ERP.Cadastros.Dados.Atendimento)

    Private Sub ucAtendimento_Disposed(sender As Object, e As System.EventArgs) Handles Me.Disposed
        woAtendimento.Dispose()
    End Sub

    Private Sub ucAtendimento_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ucCnsAtendimentos.PainelVisivel = False
        Me.ucCnsAtendimentos.ExibirTituloGrid = False
        Me.ucCnsAtendimentos.ExibirRodapeGrid = False
        Me.ucCnsAtendimentos.btnInutilizarNumeracao.Visible = False
        Me.ucCnsAtendimentos.btnExportar.Visible = True
        Me.ucCnsAtendimentos.ExibirPainelAgrupamento = False
        Me.ucCnsAtendimentos.ExibirPainelFiltro = False
        Me.ucCnsAtendimentos.FecharVisivel = False
    End Sub

    Public Sub AbrirConsulta()
        ucCnsAtendimentos.AbrirConsultaSemForm("Atendimentos", CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico)
    End Sub

    Private Sub ucCnsAtendimentos_ConsultaCustomColumnDisplayText(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs) Handles ucCnsAtendimentos.ConsultaCustomColumnDisplayText
        If e.Column.Caption = "Situação" Then
            If e.DisplayText.Trim <> "" AndAlso IsNumeric(e.DisplayText.Trim) Then
                e.DisplayText = CEOSoftware.ERP.Cadastros.Dados.Atendimento.NomeSituacaoAtendimento(DirectCast(CInt(e.DisplayText), CEOSoftware.ERP.Cadastros.Dados.Atendimento.SituacaoAtendimento))
            End If
        End If
    End Sub

    Private Sub ucCnsAtendimentos_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles ucCnsAtendimentos.AntesAbrirConsulta
        ucCnsAtendimentos.ParametroItemLabel("lbclnCodCliente").Visible = False
        ucCnsAtendimentos.ParametroItem("clnCodCliente").Controle.Visible = True
        ucCnsAtendimentos.ParametroItem("clnCodCliente").Controle.Text = Me.CodCliente

        Dim wiNumMeses As Integer = woERP.dbADO.ValorCampoNumerico("select coalesce(max(Conteudo), 5) from ConfiguracaoVariavel where NomeVariavel = 'CNT_LIMITE_HISTORICO_REGISTRO_MESES_VARIAVEL'") * (-1)
        CType(ucCnsAtendimentos.ParametroItem("clnDataUltimaIteracao").Controle, ucBetween).Values = New String() {woERP.dbADO.DataAtualSGBD.AddMonths(wiNumMeses).ToString, woERP.dbADO.DataAtualSGBD.ToString}
    End Sub

    Private Sub ucCnsAtendimentos_DepoisAbrirConsulta(ByVal sender As System.Object, ByRef DataTable As System.Data.DataTable, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles ucCnsAtendimentos.DepoisAbrirConsulta
        ucCnsAtendimentos.ParametroItem("clnCodCliente").Controle.Visible = False
    End Sub

    Public Sub ZerarDataSource()
        If ucCnsAtendimentos.DataSource IsNot Nothing Then
            ucCnsAtendimentos.DataSource.Clear()
        End If
    End Sub

    Private Sub ucCnsAtendimentos_ConsultaRowClick(sender As System.Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs) Handles ucCnsAtendimentos.ConsultaRowClick
        If e.Clicks = 2 Then
            Dim woRow As Data.DataRow = ucCnsAtendimentos.gvPrincipal.GetDataRow(ucCnsAtendimentos.gvPrincipal.FocusedRowHandle)

            If Not woRow Is Nothing Then
                woAtendimento.Abrir(New CEOSoftware.ERP.Tabelas.Tabelas.ParametroBusca("NumAtendimento", woRow("NumAtendimento").ToString, Tabelas.PacoteDados.SqlOperador.Igual))
                RaiseEvent AbrirAtendimento(woAtendimento)
            End If

            woRow = Nothing
        End If
    End Sub
End Class
