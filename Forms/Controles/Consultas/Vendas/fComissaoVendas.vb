Imports System.DateTime
Imports CEOSoftware.Util

Public Class fComissaoVendas
    Private woObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing

    Public Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As TipoLayout, Optional ByVal ObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing)
        Dim woForm As New fComissaoVendas
        Try
            woForm.woObterPercComissao = ObterPercComissao
            If Not woForm.DesignMode Then
                ''woForm.MFConfigTextBox()
                woForm.cnsComissaoVendas.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            MFMsgErro(ex.Message)
        End Try
    End Sub
    Private Function MFPeriodoValido(ByVal DataInicio As String, ByVal DataFim As String) As Boolean
        ''MFValidaPeriodo(woParametroItemA.Controle.Text, woParametroItemA.Controle.Text, False, False)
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

        Dim woParametroItemA As ParametroTipo = cnsComissaoVendas.ParametroItem("txDataInicio")
        Dim woParametroItemB As ParametroTipo = cnsComissaoVendas.ParametroItem("txDataFim")
        Dim wdDataInicio As DateTime
        Dim wdDataFim As DateTime
        Try
            If (woParametroItemA Is Nothing AndAlso woParametroItemB Is Nothing) OrElse Not MFPeriodoValido(woParametroItemA.Controle.Text, woParametroItemA.Controle.Text) Then
                If Not woParametroItemA Is Nothing Then
                    CType(woParametroItemA.Controle, CSText.CSTextBox).Focus()
                End If
                ''Throw New Exception("Valor para período inválido.")
                If Not (woParametroItemA Is Nothing AndAlso woParametroItemB Is Nothing) Then
                    Dim woDataInicio As CSText.CSTextBox = woParametroItemA.Controle
                    Dim woDataFim As CSText.CSTextBox = woParametroItemB.Controle

                    woDataInicio.Text = Now.AddDays(-7).ToString
                    woDataFim.Text = Now.ToString
                End If
            Else
                wdDataInicio = CDate(woParametroItemA.Controle.Text)
                wdDataFim = CDate(woParametroItemA.Controle.Text)
            End If
        Finally
            woParametroItemA = Nothing
            woParametroItemB = Nothing
        End Try
    End Sub
    Private Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub cnsComissaoVendas_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.mdlImprime.TipoLayout) Handles cnsComissaoVendas.AntesAbrirConsulta
        MFValidarDados()
    End Sub
    Private Sub fComissaoVendas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim woCodVendedor As CSText.CSTextBox = cnsComissaoVendas.ParametroItem("txCodVendedor").Controle
        woCodVendedor.ConnectionString = woErp.dbADO.ConnectionString
    End Sub
    Private Sub cnsComissaoVendas_PageHeaderBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles cnsComissaoVendas.PageHeaderBeforePrint
        Dim woPageHeader As DevExpress.XtraReports.UI.PageHeaderBand = sender

        For Each Band As DevExpress.XtraReports.UI.Band In woPageHeader.RootReport.Bands
            If TypeName(Band) = "GroupHeaderBand" Then
                Dim woSaltarFolhaVendedor As ParametroTipo = cnsComissaoVendas.ParametroItem("ckSaltarFolhaVendedor")

                If Not woSaltarFolhaVendedor Is Nothing Then
                    If CType(woSaltarFolhaVendedor.Controle, CSCheckBox.CSCheckBox).Checked Then
                        CType(Band, DevExpress.XtraReports.UI.GroupHeaderBand).PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand
                    Else
                        CType(Band, DevExpress.XtraReports.UI.GroupHeaderBand).PageBreak = DevExpress.XtraReports.UI.PageBreak.None
                    End If
                End If
            End If
        Next
    End Sub
    Private Sub cnsComissaoVendas_ProcessamentoSQL(ByRef ComandoSQL As System.String) Handles cnsComissaoVendas.ProcessamentoSQL
        Dim woParametroItem As ParametroTipo = cnsComissaoVendas.ParametroItem("txDataInicio")
        Dim wdDataInicio As DateTime = CDate(woParametroItem.Controle.Text)
        woParametroItem = cnsComissaoVendas.ParametroItem("txDataFim")
        Dim wdDataFim As DateTime = CDate(woParametroItem.Controle.Text)

        Dim woSaida As New CEOSoftware.ADO.SQL
        Dim woEntrada As New CEOSoftware.ADO.SQL

        woSaida.TabelaPrincipal("CnsNotaSaida")
        woEntrada.TabelaPrincipal("NotaEntrada")

        woSaida.SelecionarStringSQL("(select max(DataMovimento) from MovimentoEstoque where MovimentoEstoque.Numero = CnsNotaSaida.Numero and MovimentoEstoque.CodEmpresa = CnsNotaSaida.CodEmpresa) between '" & MFDataUS(wdDataInicio) & "' and '" & MFDataUS(wdDataFim) & " " & csHoraMax & "'")
        woEntrada.SelecionarStringSQL("(select max(DataMovimento) from MovimentoEstoque where MovimentoEstoque.Numero = NotaEntrada.Numero and MovimentoEstoque.CodEmpresa = NotaEntrada.CodEmpresa) between '" & MFDataUS(wdDataInicio) & "' and '" & MFDataUS(wdDataFim) & " " & csHoraMax & "'")

        woParametroItem = cnsComissaoVendas.ParametroItem("ckIncluirPedido")

        If Not woParametroItem Is Nothing AndAlso Not woParametroItem.Controle Is Nothing AndAlso Not woParametroItem.Controle.Checked Then
            woSaida.SelecionarCampo(ADO.SQL.TipoCampo.csBoolean, "CnsNotaSaida.PedidoSN", False, "=")
        End If

        woParametroItem = cnsComissaoVendas.ParametroItem("ckSomenteEmpAtual")
        If Not woParametroItem Is Nothing AndAlso Not woParametroItem.Controle Is Nothing AndAlso woParametroItem.Controle.Checked Then
            woSaida.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CnsNotaSaida.CodEmpresa", woErp.Configuracao.Empresa.Codigo, "=")
            woEntrada.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "NotaEntrada.CodEmpresa", woErp.Configuracao.Empresa.Codigo, "=")
        End If

        woParametroItem = cnsComissaoVendas.ParametroItem("txCodVendedor")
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
                Throw New Exception("Nenhum registro selecionado.")
            End If

            CEOSoftware.ERP.Calculos.woERP = woErp

            Dim woParametroItemA As ParametroTipo = cnsComissaoVendas.ParametroItem("txDataInicio")
            Dim woParametroItemB As ParametroTipo = cnsComissaoVendas.ParametroItem("txDataFim")
            Dim wdDataInicio As DateTime = CDate(woParametroItemA.Controle.Text)
            Dim wdDataFim As DateTime = CDate(woParametroItemB.Controle.Text)
            Dim woCalculoComissao As New CEOSoftware.ERP.Calculos.Comissao

            Try
                Dim woCodVendedor As ParametroTipo = cnsComissaoVendas.ParametroItem("txCodVendedor")
                Dim wdDataConciliacao As DateTime = CEOSoftware.ERP.Cadastros.Dados.Vendedores.FechamentoComissao(woCodVendedor.Controle.Text)

                If ((wdDataConciliacao >= wdDataInicio AndAlso wdDataConciliacao < wdDataFim) OrElse (wdDataConciliacao >= wdDataFim)) AndAlso wdDataConciliacao <> csDataVazia Then
                    Throw New Exception("Conciliação efetuada até '" & Format(wdDataConciliacao, "dd/MM/yyyy") & "'. Usar datas posteriores a data de conciliação.")
                End If

                cnsComissaoVendas.Enabled = False
                btCalcularComissao.Enabled = False
                MFProcessando(True)
                woCalculoComissao.DataInicio = wdDataInicio
                woCalculoComissao.DataFim = wdDataFim
                woCalculoComissao.CodVendedor = cnsComissaoVendas.ParametroItem("txCodVendedor").Controle.Text
                woCalculoComissao.CalcularSomenteEmpresaAtual = cnsComissaoVendas.ParametroItem("ckSomenteEmpAtual").Controle.Checked
                woCalculoComissao.RefazerPercentuais = True

                gcStatus.Visible = True
                woCalculoComissao.ProgressoGeral = pbGerral
                woCalculoComissao.ProgressoIndividual = pbIndividual
                woCalculoComissao.LabelInfoGeral = lbInfoGeral
                woCalculoComissao.LabelInfoParcial = lbInfoParcial
                woCalculoComissao.Executar(woObterPercComissao)
                woCalculoComissao.ConciliarComissao(woCalculoComissao.CodVendedor, wdDataFim)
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
            MFMsgErro(ex.Message)
        End Try
    End Sub
End Class