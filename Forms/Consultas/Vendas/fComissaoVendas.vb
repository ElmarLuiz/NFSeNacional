Imports System.DateTime
Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CSText

Public Class fComissaoVendas
    Inherits CEOSoftware.ERP.Forms.CSForm

    Private woObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal ObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing)
        Dim woForm As New fComissaoVendas
        Try
            woForm.woObterPercComissao = ObterPercComissao
            If Not woForm.DesignMode Then
                woForm.cnsComissaoVendas.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Function MFPeriodoValido(ByVal DataInicio As String, ByVal DataFim As String) As Boolean
        If DataInicio.Trim = "" Then
            Return False
        ElseIf Not IsDate(DataInicio) Then
            Return False
        End If

        If DataFim.Trim = "" Then
            Return False
        ElseIf Not IsDate(DataFim) Then
            Return False
        End If

        If CDate(DataInicio) > CDate(DataFim) Then
            Return False
        End If

        Return True
    End Function
    Private Sub MFValidarDados()

        Dim woParametroItem As ParametroTipo = cnsComissaoVendas.ParametroItem("clnDataEmissao")

        Dim wdDataInicio As DateTime
        Dim wdDataFim As DateTime
        Try
            If (woParametroItem Is Nothing) OrElse Not MFPeriodoValido(woParametroItem.Controle.Values(0), woParametroItem.Controle.Values(1)) Then
                If Not woParametroItem Is Nothing Then
                    CType(woParametroItem.Controle, ucBetween).Focus()
                End If

                If Not woParametroItem Is Nothing Then
                    Dim woBetween As ucBetween = cnsComissaoVendas.ParametroItem("clnDataEmissao").Controle

                    woBetween.Values(0) = Now.AddDays(-7)
                    woBetween.Values(1) = Now
                End If
            Else
                wdDataInicio = CDate(woParametroItem.Controle.Values(0))
                wdDataFim = CDate(woParametroItem.Controle.Values(1))
            End If
        Finally
            woParametroItem = Nothing
        End Try
    End Sub
    Private Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub cnsComissaoVendas_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles cnsComissaoVendas.AntesAbrirConsulta
        MFValidarDados()
    End Sub
    Private Sub cnsComissaoVendas_PageHeaderBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles cnsComissaoVendas.PageHeaderBeforePrint
        Dim woPageHeader As DevExpress.XtraReports.UI.PageHeaderBand = sender

        For Each Band As DevExpress.XtraReports.UI.Band In woPageHeader.RootReport.Bands
            If TypeName(Band) = "GroupHeaderBand" Then
                Dim woSaltarFolhaVendedor As ParametroTipo = cnsComissaoVendas.ParametroItem("clnSaltarFolhaVendedor")

                If Not woSaltarFolhaVendedor Is Nothing Then
                    cnsComissaoVendas.GroupHeadPageBreak = CType(woSaltarFolhaVendedor.Controle, CSCheckBox.CSCheckBox).Checked
                    'If CType(woSaltarFolhaVendedor.Controle, CSCheckBox.CSCheckBox).Checked Then
                    '    CType(Band, DevExpress.XtraReports.UI.GroupHeaderBand).PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand
                    'Else
                    '    CType(Band, DevExpress.XtraReports.UI.GroupHeaderBand).PageBreak = DevExpress.XtraReports.UI.PageBreak.None
                    'End If
                End If
            End If
        Next
    End Sub
    Private Sub cnsComissaoVendas_ProcessamentoSQL(ByRef ComandoSQL As System.String) Handles cnsComissaoVendas.ProcessamentoSQL
        Dim woParametroItem As ParametroTipo = cnsComissaoVendas.ParametroItem("clnDataEmissao")
        Dim wdDataInicio As DateTime = CDate(woParametroItem.Controle.Values(0))
        Dim wdDataFim As DateTime = CDate(woParametroItem.Controle.Values(1))

        Dim woSaida As New CEOSoftware.ADO.SQL
        Dim woEntrada As New CEOSoftware.ADO.SQL

        woSaida.TabelaPrincipal("CnsNotaSaida")
        woEntrada.TabelaPrincipal("NotaEntrada")

        woSaida.SelecionarStringSQL("(select max(DataMovimento) from MovimentoEstoque where MovimentoEstoque.Numero = CnsNotaSaida.Numero and MovimentoEstoque.CodEmpresa = CnsNotaSaida.CodEmpresa) between '" & MFDataUS(wdDataInicio) & "' and '" & MFDataUS(wdDataFim) & " " & csHoraMax & "'")
        woEntrada.SelecionarStringSQL("(select max(DataMovimento) from MovimentoEstoque where MovimentoEstoque.Numero = NotaEntrada.Numero and MovimentoEstoque.CodEmpresa = NotaEntrada.CodEmpresa) between '" & MFDataUS(wdDataInicio) & "' and '" & MFDataUS(wdDataFim) & " " & csHoraMax & "'")

        woParametroItem = cnsComissaoVendas.ParametroItem("clnIncluirPedido")

        If Not woParametroItem Is Nothing AndAlso Not woParametroItem.Controle Is Nothing AndAlso Not woParametroItem.Controle.Checked Then
            woSaida.SelecionarCampo(ADO.SQL.TipoCampo.csBoolean, "CnsNotaSaida.PedidoSN", False, "=")
        End If

        woParametroItem = cnsComissaoVendas.ParametroItem("clnSomenteEmpAtual")
        If Not woParametroItem Is Nothing AndAlso Not woParametroItem.Controle Is Nothing AndAlso woParametroItem.Controle.Checked Then
            woSaida.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CnsNotaSaida.CodEmpresa", woERP.Configuracao.Empresa.Codigo, "=")
            woEntrada.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "NotaEntrada.CodEmpresa", woERP.Configuracao.Empresa.Codigo, "=")
        End If

        woParametroItem = cnsComissaoVendas.ParametroItem("clnCodVendedor")
        If Not woParametroItem Is Nothing AndAlso Not woParametroItem.Controle Is Nothing AndAlso woParametroItem.Controle.Text.Trim <> "" Then
            woSaida.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CnsNotaSaida.CodVendedor", woParametroItem.Controle.Text.Trim, "=")
            woEntrada.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "NotaEntrada.CodVendedor", woParametroItem.Controle.Text.Trim, "=")
        End If

        ComandoSQL = ComandoSQL.Replace("--@WHEREINICIO", "and" & woSaida.Where).Replace("--@WHEREFINAL", "and" & woEntrada.Where)
    End Sub
    Private Sub btCalcularComissao_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btCalcularComissao.Click

        Try

            Dim woTable As System.Data.DataTable = cnsComissaoVendas.DataSource

            If woTable Is Nothing OrElse woTable.Rows.Count = 0 Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("Nenhum registro selecionado.", Excecao.ErroTipo.etValidacaoTela)
            End If

            Dim woParametroItem As ParametroTipo = cnsComissaoVendas.ParametroItem("clnDataEmissao")
            Dim wdDataInicio As DateTime = CDate(woParametroItem.Controle.Values(0))
            Dim wdDataFim As DateTime = CDate(woParametroItem.Controle.Values(1))
            Dim woCalculoComissao As New CEOSoftware.ERP.Calculos.Comissao

            Try
                Dim woCodVendedor As ParametroTipo = cnsComissaoVendas.ParametroItem("clnCodVendedor")
                Dim wdDataConciliacao As DateTime = CEOSoftware.ERP.Cadastros.Dados.Vendedores.FechamentoComissao(woCodVendedor.Controle.Text)

                If ((wdDataConciliacao >= wdDataInicio AndAlso wdDataConciliacao < wdDataFim) OrElse (wdDataConciliacao >= wdDataFim)) AndAlso wdDataConciliacao <> csDataVazia Then
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Conciliação efetuada até '" & Format(wdDataConciliacao, "dd/MM/yyyy") & "'. Usar datas posteriores a data de conciliação.", Excecao.ErroTipo.etValidacaoTela)
                End If

                cnsComissaoVendas.Enabled = False
                btCalcularComissao.Enabled = False
                MFProcessando(True)
                woCalculoComissao.DataInicio = wdDataInicio
                woCalculoComissao.DataFim = wdDataFim
                woCalculoComissao.CodVendedor = woCodVendedor.Controle.Text 'cnsComissaoVendas.ParametroItem("txCodVendedor").Controle.Text
                woCalculoComissao.CalcularSomenteEmpresaAtual = cnsComissaoVendas.ParametroItem("clnSomenteEmpAtual").Controle.Checked
                woCalculoComissao.RefazerPercentuais = True

                gcStatus.Visible = True
                woCalculoComissao.ProgressoGeral = pbGerral
                woCalculoComissao.ProgressoIndividual = pbIndividual
                woCalculoComissao.LabelInfoGeral = lbInfoGeral
                woCalculoComissao.LabelInfoParcial = lbInfoParcial
                woCalculoComissao.Executar(woObterPercComissao)

                Dim woConciliarComissao As CSCheckBox.CSCheckBox = CType(cnsComissaoVendas.ParametroItem("clnConciliarComissao").Controle, CSCheckBox.CSCheckBox)

                If woConciliarComissao.Checked Then
                    woCalculoComissao.ConciliarComissao(woCalculoComissao.CodVendedor, wdDataFim)
                End If

                lbInfoGeral.Text = "Gravando dados"
                lbInfoGeral.Refresh()
                cnsComissaoVendas.RefreshData()
            Finally
                gcStatus.Visible = False
                woCalculoComissao = Nothing
                cnsComissaoVendas.Enabled = True
                btCalcularComissao.Enabled = True
                MFProcessando(False)
            End Try
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
End Class