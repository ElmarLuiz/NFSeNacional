Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Excecao
Imports CEOSoftware.ERP.Cadastros.Dados

Imports System.Data
Imports System.Text
Imports DevExpress.XtraReports.UI
Imports System.Drawing

Public Class DanfeNFe
    Implements IDisposable

    Public Const CNT_CFOP_COBERTURA As String = "5929;6929"
    Public Const CNT_MSG_PIS_COFINS_MODELO3 As String = "(*) Produtos com aliquotas reduzidas a zero conforme decreto nº 6426 de 07 de abril de 2008. Art 1 inciso III. Total R$ "
    Public Const CNT_MSG_PIS_COFINS_MODELO1 As String = "(*) Venda efetuada com suspensão da Contribuição para o PIS/PASEP e da COFINS"
    Public Const CNT_RAZAO_SOCIAL_HOMOLOGACAO As String = "NF-E EMITIDA EM AMBIENTE DE HOMOLOGACAO - SEM VALOR FISCAL"

    Private ConfiguracoesNFe As New EmpresasConfiguracaoVariavel
    Private Property GerarPDF As Boolean = False

    Private Property Numero As String = ""
    Private Property CodEmpresa As Integer
    Private Property TipoNotaFiscal As TipoNota = TipoNota.Indefinido
    Public Property ArquivoDANFE As String = ""
    Public Property Nota As DataTable

    Dim wbImprimirAplicacaoProdutoTaginfAdProd As Boolean = False
    Dim wbImprimirEANDescricaoProduto As Boolean = False

    Private txObs As XRLabel = Nothing
    Private xrCodigoM5 As XRLabel = Nothing
    Private xrCodigoM4 As XRLabel = Nothing
    Private xrCodigoM6 As XRLabel = Nothing

    Private txFaturas As XRLabel = Nothing

    Public Property RptGeral As xrNovoRelatorio
    Public ReadOnly Property ValorIsentoProdutos As Decimal
        Get
            Dim wdcValor As Decimal = 0
            If Nota.Rows(0)("CodProduto").ToString <> "" Then
                For Each drRow As DataRow In Nota.Select("CodFiscalPIS in ('07', '09')")
                    wdcValor += MFVal(drRow("TotalProduto").ToString)
                Next
            End If
            Return wdcValor
        End Get
    End Property
    Private ReadOnly Property DiretorioArquivos As String
        Get
            Return System.IO.Path.Combine(Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString, NFe.Util.UtilNFe.DiretorioEspecifico())
        End Get
    End Property
    Public Enum TipoNota
        Indefinido = -1
        Entrada = 0
        Saida = 1
    End Enum
    Public Enum ModeloDanfe
        Modelo1 = 1
        Modelo3 = 3
        Modelo4 = 4
        Modelo5 = 5
        Modelo6 = 6
        Modelo7 = 7
        Modelo8 = 8
        Modelo9 = 9
    End Enum
    Public Enum TipoEmissao
        Normal = 1
        Contingência_FS = 2
        Contingência_SCAN = 3
        Contingência_DPEC = 4
        Contingência_FS_DA = 5
    End Enum
    Event AntesPreview(ByRef AbortPreview As Boolean)
    Public Shared Sub ImprimirDANFE(pNumero As String, piCodEmpresa As Integer, piTipoNota As TipoNota, ByVal pGerarPDF As Boolean, ByVal pEnviarEmail As Boolean, Optional ByVal pImprimir As Boolean = False)
        If pNumero = "" Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Número da nota não informado.", ErroTipo.etValidacaoRegraNegocio)
        End If
        If piCodEmpresa = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Código da empresa não informado.", ErroTipo.etValidacaoRegraNegocio)
        End If

        If pEnviarEmail AndAlso Not pGerarPDF Then pGerarPDF = True

        Dim woDANFE As New DanfeNFe
        woDANFE.ImprimirDANFE(pNumero, piCodEmpresa, piTipoNota, pGerarPDF, pEnviarEmail, False, pImprimir)
    End Sub
    Public Sub ImprimirDANFE(pNumero As String, piCodEmpresa As Integer, piTipoNota As TipoNota, ByVal pGerarPDF As Boolean, ByVal pEnviarEmail As Boolean, ByVal pNaoAbrirArquivo As Boolean, Optional ByVal pImprimir As Boolean = False)

        If pNumero = "" Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Número da nota não informado.", ErroTipo.etValidacaoRegraNegocio)
        End If
        If piCodEmpresa = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Código da empresa não informado.", ErroTipo.etValidacaoRegraNegocio)
        End If

        If pEnviarEmail AndAlso Not pGerarPDF Then pGerarPDF = True

        Me.Numero = pNumero
        Me.TipoNotaFiscal = piTipoNota
        Me.CodEmpresa = piCodEmpresa
        Me.Nota = woERP.dbADO.DataTable(Me.MFObterComandoSQL())
        Me.GerarPDF = pGerarPDF
        Me.MFConfigurarDados()
        Me.ImprimirDANFE(Not pGerarPDF, pEnviarEmail, pNaoAbrirArquivo, pImprimir)
    End Sub
    Private Function ImprimirDANFE(ByVal pbVisualizarRelatorio As Boolean, pEnviarEmail As Boolean, pNaoAbrirArquivo As Boolean, Optional ByVal pImprimir As Boolean = False) As Boolean
        Dim wsNomeArquivo As String = String.Empty

        RptGeral = New xrNovoRelatorio
        RptGeral.LoadLayout(New System.IO.MemoryStream(My.Resources.Danfe))
        RptGeral.DataSource = Nota
        RptGeral.Parameters("pCanhotoRodape").Value = ConfiguracoesNFe.DANFEImprimirCanhotoRodape
        RptGeral.Parameters("pModeloDanfe").Value = ConfiguracoesNFe.ModeloDANFE
        RptGeral.Parameters("pDenegada").Value = Nota.Rows(0)("Situacao") = "N"

        MFAntesImprimir()

        If GerarPDF AndAlso Not pImprimir Then
            RptGeral.ExportOptions.PrintPreview.ShowOptionsBeforeExport = False
            wsNomeArquivo = CEOSoftware.ERP.NFe.Util.UtilNFe.NomeArquivoPDF(Nota.Rows(0)("Numero").ToString,
                                                                            Nota.Rows(0)("CodEmpresa").ToString,
                                                                            Nota.Rows(0)("NFeChaveAcesso").ToString,
                                                                            If(Nota.Rows(0)("TipoNota").ToString = "1", "S", "E"),
                                                                            False,
                                                                            DiretorioArquivos)
            RptGeral.ExportOptions.PrintPreview.DefaultFileName = wsNomeArquivo
            Me.ArquivoDANFE = wsNomeArquivo

            If Not MFExisteDiretorio(DiretorioArquivos) Then
                MFCriarDiretorio(DiretorioArquivos)
            End If

            If MFExisteDiretorio(DiretorioArquivos) AndAlso Numero.Length > 1 Then
                RptGeral.ExportToPdf(wsNomeArquivo)
                If Not pNaoAbrirArquivo AndAlso MFExisteArquivo(wsNomeArquivo) Then
                    Try
                        Util.OpenArquivo(wsNomeArquivo)
                    Catch ex As Exception
                        Forms.fMensagens.AddMensagem(Forms.msgTipo.msgErro, String.Format("Não foi possível abrir arquivo {0}.", wsNomeArquivo))
                        Forms.fMensagens.AddMensagem(Forms.msgTipo.msgErro, ex.Message)
                    End Try
                End If
            Else
                Throw New CEOSoftware.ERP.Excecao.CEOException("Diretório " & Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString & " para gravação do DANFE não encontrado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
        Else
            Dim AbortPreview As Boolean = False
            RaiseEvent AntesPreview(AbortPreview)
            If Not AbortPreview Then
                If pImprimir Then
                    RptGeral.Print()
                ElseIf pbVisualizarRelatorio Then
                    RptGeral.ShowPreview()
                End If
            End If
        End If

        If (Nota.Rows(0)("TipoNota").ToString = "1" OrElse Nota.Rows(0)("TipoNota").ToString = "0") AndAlso pEnviarEmail AndAlso Not MFEmpty(Nota.Rows(0)("NFeProtocolo")) AndAlso MFFormatarCPFCNPJ(MFSomenteNumero(Nota.Rows(0)("CNPJEmpresa").ToString)) <> If(Not MFEmpty(Nota.Rows(0)("IDEstrangeiro").ToString), MFSomenteNumero(Nota.Rows(0)("CGC_CPF").ToString), MFFormatarCPFCNPJ(MFSomenteNumero(Nota.Rows(0)("CGC_CPF").ToString))) Then ''Removido a configuração (Not pImprimir) RDM 113300-0
            CEOSoftware.ERP.NFe.Util.UtilNFe.GravarEmail(Nota.Rows(0)("Numero").ToString,
                                                         Nota.Rows(0)("NFeChaveAcesso").ToString,
                                                         Nota.Rows(0)("EmailNFe").ToString,
                                                         Nota.Rows(0)("CodEmpresa").ToString,
                                                         GerarPDF,
                                                         Nota.Rows(0)("NomeCliente").ToString,
                                                         Nota.Rows(0)("CGC_CPF").ToString,
                                                         Nota.Rows(0)("NFeProtocolo").ToString,
                                                         Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString,
                                                         If(Nota.Rows(0)("TipoNota").ToString = "1", "S", "E"))
        End If

        Return True
    End Function
#Region "SQL"
    Public Function MFObterComandoSQL() As String
        If TipoNotaFiscal = TipoNota.Saida Then
            Return MFSQLNotaSaida()
        Else
            Return MFSQLNotaEntrada()
        End If
    End Function
    Private Function MFSQLNotaSaida() As String

        Dim woSQL As New CEOSoftware.ADO.SQL

        woSQL.TabelaPrincipal("CnsNotaSaidaDanfe")
        woSQL.CampoRetorno("CASE WHEN CnsNotaSaidaDanfe.PercDescontoComCliente * (1 + (CnsMovimentoEstoqueDanfe.PrecoUnitario/100)) > 0 then (CnsNotaSaidaDanfe.PercDescontoComCliente * (1 + (CnsMovimentoEstoqueDanfe.PrecoUnitario / 100))) else CnsMovimentoEstoqueDanfe.PrecoUnitario END AS PrecoSemDesconto")
        woSQL.CampoRetorno("CASE WHEN ISNULL(CnsNotaSaidaDANFE.NumOrcamento,'') = '' THEN ISNULL(CnsMovimentoEstoqueDANFE.NumOrcamento,'') ELSE CnsNotaSaidaDANFE.NumOrcamento END AS NumOrcamento")
        woSQL.CampoRetorno("CnsMovimentoEstoqueDANFE.Aliquota_ICM", "*", "CnsMovimentoEstoqueDanfe.*")
        woSQL.Relacionar("+CnsMovimentoEstoqueDanfe", "Numero", "+ CnsNotaSaidaDanfe", "Numero")
        woSQL.Relacionar("+CnsMovimentoEstoqueDanfe", "CodEmpresa", "+ CnsNotaSaidaDanfe", "CodEmpresa")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "Numero", Me.Numero.Trim, "in")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", Me.CodEmpresa, "=")

        woSQL.OrdenarPor("CnsMovimentoEstoqueDanfe.OrdemItem")

        Return woSQL.SQLSelecao
    End Function
    Private Function MFSQLNotaEntrada() As String

        Dim woSQL As New CEOSoftware.ADO.SQL

        woSQL.TabelaPrincipal("CnsNotaEntradaDanfe")
        woSQL.CampoRetorno("CASE WHEN CnsNotaEntradaDanfe.PercDescontoComCliente * (1 + (CnsMovimentoEstoqueDanfe.PrecoUnitario/100)) > 0 then (CnsNotaEntradaDanfe.PercDescontoComCliente * (1 + (CnsMovimentoEstoqueDanfe.PrecoUnitario / 100))) else CnsMovimentoEstoqueDanfe.PrecoUnitario END AS PrecoSemDesconto")
        woSQL.CampoRetorno("CnsMovimentoEstoqueDANFE.Aliquota_ICM", "*", "CnsMovimentoEstoqueDanfe.*")
        woSQL.Relacionar("+CnsMovimentoEstoqueDanfe", "Numero", "+ CnsNotaEntradaDanfe", "Numero")
        woSQL.Relacionar("+CnsMovimentoEstoqueDanfe", "CodEmpresa", "+ CnsNotaEntradaDanfe", "CodEmpresa")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "Numero", Me.Numero.Trim, "in")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", Me.CodEmpresa, "=")

        woSQL.OrdenarPor("CnsMovimentoEstoqueDanfe.OrdemItem")

        Return woSQL.SQLSelecao
    End Function
#End Region
#Region "Controle página"
    Private Sub MFControlePagina(sender As Object, e As Drawing.Printing.PrintEventArgs)
        Dim wsValor As String = sender.Text

        If wsValor = "@Pagina" Then
            Dim Paginas As Integer = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA").Length - (RptGeral.Pages.Count + 1)
            Dim Table As DataTable = RptGeral.DataSource

            DirectCast(RptGeral.FindControl("tbModelo5Itens", True), DevExpress.XtraReports.UI.XRTable).Borders = DevExpress.XtraPrinting.BorderSide.None
            DirectCast(RptGeral.FindControl("tbModelo5Itens", True), DevExpress.XtraReports.UI.XRTable).BorderWidth = 0
            DirectCast(RptGeral.FindControl("tbModelo4Itens", True), DevExpress.XtraReports.UI.XRTable).Borders = DevExpress.XtraPrinting.BorderSide.None
            DirectCast(RptGeral.FindControl("tbModelo4Itens", True), DevExpress.XtraReports.UI.XRTable).BorderWidth = 0
            DirectCast(RptGeral.FindControl("tbModelo6Itens", True), DevExpress.XtraReports.UI.XRTable).Borders = DevExpress.XtraPrinting.BorderSide.None
            DirectCast(RptGeral.FindControl("tbModelo6Itens", True), DevExpress.XtraReports.UI.XRTable).BorderWidth = 0

            RptGeral.FindControl("xrCodigoM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrCodigoM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("txNomeOficial1", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("txNomeOficial2", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrNCM_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrNCMM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrCST_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrCSTM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xr_CFOP_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrCFOPM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrUnidadeM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrUnidadeM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrQuantidadeM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrQuantidadeM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None

            ''Coluna de peso pode ser removida da tabela caso confiugração esteja marcada
            Try
                RptGeral.FindControl("xrPesoM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
                RptGeral.FindControl("xrPesoM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            Catch ex As Exception
            End Try

            RptGeral.FindControl("xrValorUnitarioM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrValorUnitarioM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrPrecoSemDescontoM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrValorTotalM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrValorTotalM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrBC_ICMS_M4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrBC_ICMS_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrV_ICMS_M4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrValorICMS_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("XrTableCell30", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xr_ValorIPI_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrPercICMS_M4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrPercICMS_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrPercIPI_M4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            RptGeral.FindControl("xrPercIPI_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None

            sender.Text = ""

            If Paginas > 0 Then
                For i As Integer = 0 To Paginas
                    Table.Rows.RemoveAt(Table.Rows.Count - 1)
                Next
                RptGeral.Detail.PageBreak = PageBreak.BeforeBand
            Else
                Paginas = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA").Length - 1
                For i As Integer = 0 To Paginas
                    Table.Rows.RemoveAt(Table.Rows.Count - 1)
                Next
            End If
        End If
    End Sub
    Private Sub MFVerificaNovaPagina()
        Dim Paginas As Integer = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA").Length

        For i As Integer = 0 To Paginas - 1
            Dim wsObs As String = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA")(i)
            If Not MFEmpty(wsObs) Then
                If Asc(wsObs.Substring(1, 1)) = 10 Then
                    wsObs = Right(wsObs, wsObs.Length - 2)
                End If
            End If
            MFCriarItemNovaPagina()
        Next
    End Sub
    Private Sub MFCriarItemNovaPagina()
        Dim waValues As Object() = New Object() {}

        For i As Integer = 0 To Nota.Columns.Count - 1
            AddItemArray(waValues, Nota.Rows(0)(i))
        Next

        Dim row As DataRow = Nota.Rows.Add(waValues)
        row("NomeOficial") = DBNull.Value
        row("CodProduto") = "@Pagina"
        row("CodDigitado") = "@Pagina"
        row("CodNCM") = DBNull.Value
        row("SituacaoTributaria") = DBNull.Value
        row("DescricaoProduto") = DBNull.Value
        row("UnidadeDANFE") = DBNull.Value
        row("CodFiscal") = DBNull.Value
        row("Unidade") = DBNull.Value
        row("Qtde") = DBNull.Value
        row("Quantidade") = DBNull.Value
        row("PesoLiquido") = DBNull.Value
        row("PrecoUnitario") = DBNull.Value
        row("PrecoSemDesconto") = DBNull.Value
        row("TotalProduto") = DBNull.Value
        row("Base_ICM") = DBNull.Value
        row("Valor_ICM") = DBNull.Value
        row("Base_ICM1") = DBNull.Value
        row("Valor_ICM1") = DBNull.Value
        row("Valor_IPI") = DBNull.Value
        row("Valor_IPI1") = DBNull.Value
        row("Aliquota_ICM") = DBNull.Value
        row("Aliquota_ICM1") = DBNull.Value
        row("Aliquota_IPI") = DBNull.Value
    End Sub
#End Region
#Region "Ajuste dados"
    Private Sub MFConfigurarDados()
        MFCarregarConfiguracoesNFe()
        MFMontarObservacao()
        MFAjustarDados()
        MFDescricaoCanhoto()
        MFVerificaNovaPagina()
        NFe.Util.UtilNFe.Modelo = "55"
        NFe.Util.UtilNFe.Serie = Me.Nota.Rows(0)("Serie")
        NFe.Util.UtilNFe.DataEmissao = Me.Nota.Rows(0)("DataEmissao")
        NFe.Util.UtilNFe.CNPJEmpresa = woERP.Configuracao.Empresa.CNPJ
    End Sub
    Private Sub MFCarregarConfiguracoesNFe()
        ConfiguracoesNFe.Abrir()
    End Sub
    Private Sub MFMontarObservacao()
        Dim wsObs As New System.Text.StringBuilder
        Dim wsVencimentos As String = ""
        Dim wsOrcamentos As String = ""
        Dim wsComprador As String = ""
        Dim waValores As New List(Of String)
        Dim wsNumReferencia = ""

        If Nota.Rows(0)("NUMREFERENCIA").ToString().Trim <> "" Then
            wsNumReferencia = Replace(Nota.Rows(0)("NUMREFERENCIA").ToString(), Nota.Rows(0)("Serie").ToString(), "").Trim
        End If

        If MFAt(DanfeNFe.CNT_CFOP_COBERTURA, Microsoft.VisualBasic.Left(Nota.Rows(0)("CODFISCAL").ToString, 4)) >= 0 AndAlso wsNumReferencia <> "" Then
            Dim wsCFOPCobertura As String = ""
            Dim wsSerie As String = VerNumeroSerie(wsNumReferencia, csTipoRetorno.Serie)
            Dim drSerie As DataRow = woERP.dbADO.DataRow(String.Format("Select Serie, TipoSerie, ECFModelo, ECFNumeroEquipamento, ModeloNota from SerieNotaFiscal WITH (NOLOCK) where Serie = '{0}' and CodEmpresa = {1} and TipoSerie = 4", wsSerie, MFVal(Nota.Rows(0)("CodEmpresa"))))

            If drSerie IsNot Nothing Then
                If Replace(Nota.Rows(0)("NUMREFERENCIA").ToString(), Nota.Rows(0)("Serie").ToString(), "").Trim <> "" Then
                    wsCFOPCobertura = IIf(wsCFOPCobertura <> "", vbCrLf, "") & "COO: " & Replace(Nota.Rows(0)("NUMREFERENCIA").ToString(), Nota.Rows(0)("Serie").ToString(), "")
                End If
                If drSerie("MODELONOTA").ToString().Trim <> "" Then
                    wsCFOPCobertura &= IIf(wsCFOPCobertura <> "", vbCrLf, "") & "Marca: " & drSerie("MODELONOTA").ToString()
                End If
                If drSerie("ECFModelo").ToString().Trim <> "" Then
                    wsCFOPCobertura &= IIf(wsCFOPCobertura <> "", vbCrLf, "") & "Modelo: " & drSerie("ECFModelo").ToString()
                End If
                If drSerie("ECFNUMEROEQUIPAMENTO").ToString.Trim <> "" Then
                    wsCFOPCobertura &= IIf(wsCFOPCobertura <> "", vbCrLf, "") & "Nº de Fabricação: " & drSerie("ECFNUMEROEQUIPAMENTO").ToString
                End If

                wsObs.AppendLine(wsCFOPCobertura)

                If Not MFEmpty(Nota.Rows(0)("NUMEROMD5PDVEMPRESA").ToString) Then
                    wsObs.AppendLine("MD5: " & Nota.Rows(0)("NUMEROMD5PDVEMPRESA").ToString)
                End If
            End If
        End If

        If Not MFEmpty(Nota.Rows(0)("NumeroEF").ToString) Then
            wsObs.AppendLine("Entrega futura: " & Nota.Rows(0)("NumeroEF").ToString)
        End If

        If TipoNotaFiscal = TipoNota.Saida Then
            If Nota.Rows(0)("COMPOEVENDA") AndAlso Not Nota.Rows(0)("NFCOMPLEMENTARSN") Then
                wsObs.Append(vbCrLf & "Tributos Aprox.: R$ " & MFFormatarMoeda(MFVal(Nota.Rows(0)("NFTotalImpostoDestacado").ToString)))
                If MFVal(Nota.Rows(0)("NFTotalImpostoDestacado").ToString) > 0 Then
                    If MFVal(Nota.Rows(0)("ValorNota").ToString) > 0 Then
                        wsObs.Append(" (" & MFFormatarMoeda(MFDividir((MFVal(Nota.Rows(0)("NFTotalImpostoDestacado").ToString) * 100), MFVal(Nota.Rows(0)("ValorNota").ToString))) & "%)")
                    End If
                    If Nota.Rows(0)("FonteIBPT") Then
                        wsObs.Append("  Fonte: IBPT")
                    End If
                End If
                wsObs.Append(vbCrLf)
                If Nota.Rows(0)("ValorICMSFCP") > 0 OrElse Nota.Rows(0)("ValorICMSPartilhaUFDestino") > 0 OrElse Nota.Rows(0)("ValorICMSPartilhaUFOrigem") > 0 Then
                    wsObs.Append(IIf(Nota.Rows(0)("ValorICMSFCP") > 0 AndAlso Not Nota.Rows(0)("OmitirPartilhaXML"), "/Total FCP UF Destino: R$ " & MFFormatarMoeda(Nota.Rows(0)("ValorICMSFCP")), ""))

                    If (Nota.Rows(0)("ValorICMSPartilhaUFDestino") > 0 OrElse Nota.Rows(0)("ValorICMSPartilhaUFOrigem") > 0) AndAlso Not Nota.Rows(0)("OmitirPartilhaXML") Then
                        wsObs.Append(IIf(Nota.Rows(0)("ValorICMSFCP") > 0, "; ", "/"))
                        wsObs.Append("Total ICMS Interest.")
                        If Nota.Rows(0)("ValorICMSPartilhaUFDestino") > 0 Then
                            wsObs.Append(" UF Destino: R$ " & MFFormatarMoeda(Nota.Rows(0)("ValorICMSPartilhaUFDestino") & ""))
                        End If
                        If Nota.Rows(0)("ValorICMSPartilhaUFOrigem") > 0 Then
                            If Nota.Rows(0)("ValorICMSPartilhaUFDestino") > 0 Then wsObs.Append("; ")
                            wsObs.Append(" UF Remetente: R$ " & MFFormatarMoeda(Nota.Rows(0)("ValorICMSPartilhaUFOrigem")) & "")
                        End If
                        wsObs.AppendLine("/ ")
                    End If
                End If
            End If

            If MFVal(Nota.Rows(0)("VALOR_IPI").ToString) > 0 Then
                If Not CBool(Nota.Rows(0)("CONTRIBUINTEIPISNEMPRESA").ToString) Then
                    wsObs.AppendLine("Valor do IPI devolvido: " & MFFormatarMoeda(MFVal(Nota.Rows(0)("VALOR_IPI").ToString), 2 & "" & vbCrLf))
                End If
            End If

            If Not MFEmpty(Nota.Rows(0)("ObservacaoSTEntradaNaSaida")) Then
                wsObs.AppendLine(Nota.Rows(0)("ObservacaoSTEntradaNaSaida") & vbCrLf)
            End If
        End If

        If MFVal(Nota.Rows(0)("ValorFCP_ICMS")) > 0 AndAlso MFVal(Nota.Rows(0)("ValorFCP_Substituicao")) > 0 Then
            If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo4 Then
                wsObs.AppendLine(String.Format("Base FECP ICMS : {0} / Base ICMS_ST: {1}", MFFormatarMoeda(MFVal(Nota.Rows(0)("BaseFCP_ICMS")), 2), MFFormatarMoeda(MFVal(Nota.Rows(0)("BaseFCP_Substituicao")), 2)))
            End If
            wsObs.AppendLine(String.Format("Valor FECP ICMS : {0} / FECP ICMS_ST: {1}", MFFormatarMoeda(MFVal(Nota.Rows(0)("ValorFCP_ICMS")), 2), MFFormatarMoeda(MFVal(Nota.Rows(0)("ValorFCP_Substituicao")), 2)))
        ElseIf MFVal(Nota.Rows(0)("ValorFCP_ICMS")) > 0 Then
            If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo4 Then
                wsObs.AppendLine(String.Format("Base FECP ICMS : {0}", MFFormatarMoeda(MFVal(Nota.Rows(0)("BaseFCP_ICMS")), 2)))
            End If
            wsObs.AppendLine(String.Format("Valor FECP ICMS : {0}", MFFormatarMoeda(MFVal(Nota.Rows(0)("ValorFCP_ICMS")), 2)))
        ElseIf MFVal(Nota.Rows(0)("ValorFCP_Substituicao")) > 0 Then
            If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo4 Then
                wsObs.AppendLine(String.Format("Base FECP ICMS_ST: {0}", MFFormatarMoeda(MFVal(Nota.Rows(0)("BaseFCP_Substituicao")), 2)))
            End If
            wsObs.AppendLine(String.Format("Valor FECP ICMS_ST: {0}", MFFormatarMoeda(MFVal(Nota.Rows(0)("ValorFCP_Substituicao")), 2)))
        End If

        If MFVal(Nota.Rows(0)("ValorICMS_Desonerado")) > 0 Then
            wsObs.AppendLine(String.Format("Valor ICMS Desonerado: {0}", MFFormatarMoeda(MFVal(Nota.Rows(0)("ValorICMS_Desonerado")), 2)))
        End If

        wsObs.Append(IIf(Nota.Rows(0)("NUMPEDIDO").ToString.Trim <> "", "  Pedido: " & Nota.Rows(0)("NUMPEDIDO").ToString, "").ToString)
        wsObs.Append(IIf(MFVal(Nota.Rows(0)("CODCARGA").ToString) > 0, "  Carga: " & Nota.Rows(0)("CODCARGA").ToString, "").ToString)
        wsObs.Append(IIf(Nota.Rows(0)("CODVENDEDOR").ToString.Trim <> "", "  Vendedor: " & Nota.Rows(0)("CODVENDEDOR").ToString, "").ToString)
        wsObs.Append(IIf(Nota.Rows(0)("CODREGIAOCLIENTE").ToString.Trim <> "", "  Região: " & Nota.Rows(0)("CODREGIAOCLIENTE").ToString, "").ToString)

        If Not MFEmpty(Nota.Rows(0)("NUMPEDIDO").ToString) OrElse Not MFEmpty(Nota.Rows(0)("CODCARGA").ToString) OrElse Not MFEmpty(Nota.Rows(0)("CODREGIAOCLIENTE").ToString) OrElse Not MFEmpty(Nota.Rows(0)("CODREGIAOCLIENTE").ToString) Then
            wsObs.Append(vbCrLf)
        End If

        If Nota.Rows(0)("STUFNAODESTACARDANFE").ToString.Contains(Nota.Rows(0)("ESTADO").ToString) AndAlso MFVal(Nota.Rows(0)("BASE_SUBSTITUICAO").ToString) <> 0 AndAlso Nota.Rows(0)("Valor_Substituicao").ToString.Trim <> "" AndAlso Not CBool(Nota.Rows(0)("NaoSomarSubstTotalNF").ToString) Then
            wsObs.Append(vbCrLf)
            wsObs.Append("Base de Cálculo ICMS ST: R$ " & MFFormatarMoeda(MFVal(Nota.Rows(0)("BASE_SUBSTITUICAO").ToString), 2) & vbCrLf)
            wsObs.Append("Valor ICMS ST: R$ " & MFFormatarMoeda(MFVal(Nota.Rows(0)("VALOR_SUBSTITUICAO").ToString), 2) & vbCrLf)
        End If

        If ConfiguracoesNFe.ModeloDANFE <> ModeloDanfe.Modelo7 AndAlso ConfiguracoesNFe.ModeloDANFE <> ModeloDanfe.Modelo8 Then
            If Not CBool(Nota.Rows(0)("NFCOMPLEMENTARSN").ToString) AndAlso Nota.Rows(0)("CODENDERECO").ToString <> "0" AndAlso Nota.Rows(0)("CODIGOCLIENDADICIONAIS").ToString <> "" Then
                wsObs.Append(vbCrLf)
                wsObs.Append("Entrega: ")
                wsObs.Append(Nota.Rows(0)("ENDERECOCLIENDADICIONAIS").ToString & ", " & Nota.Rows(0)("NUMEROCLIENDADICIONAIS").ToString & If(MFEmpty(Nota.Rows(0)("ComplementoCliEndAdicionais").ToString), "", ", " & Nota.Rows(0)("ComplementoCliEndAdicionais").ToString) & ", " & Nota.Rows(0)("BAIRROCLIENDADICIONAIS").ToString & " - " & Nota.Rows(0)("CIDADECLIENDADICIONAIS").ToString & "/" & Nota.Rows(0)("EstadoCliEndAdicionais").ToString & "" & vbCrLf)
            End If
        End If

        If TipoNotaFiscal = TipoNota.Saida Then
            If ConfiguracoesNFe.DANFEImprimirPortador Then
                wsObs.AppendLine("Portador: " & Nota.Rows(0)("NOMEPORTADOR").ToString & "" & vbCrLf)
            End If

            If ConfiguracoesNFe.DANFEImprimirTipoDocumento Then
                wsObs.AppendLine("Tipo Docto: " & Nota.Rows(0)("NOMETIPODOCUMENTO").ToString & "" & vbCrLf)
            End If
        End If

        If ConfiguracoesNFe.DANFEImprimirPontoReferencia Then
            If MFVal(Nota.Rows(0)("CODIGOCLIENDADICIONAIS") & "") > 0 Then
                If Not MFEmpty(Nota.Rows(0)("PONTOREFERENCIACLIENDADICIONAIS") & "") Then
                    wsObs.AppendLine("Referência: " & Nota.Rows(0)("PONTOREFERENCIACLIENDADICIONAIS").ToString)
                End If
            ElseIf Not MFEmpty(Nota.Rows(0)("PONTOREFERENCIA").ToString) Then
                wsObs.AppendLine("Referência: " & Nota.Rows(0)("PONTOREFERENCIA").ToString)
            End If
        End If

        If ConfiguracaoVariavel.LerConfiguracao("ICImprimirCondicaoPagamento", False) Then
            wsObs.Append("Cond. Pagto: " & Nota.Rows(0)("NOMECONDICAO").ToString & vbCrLf)
        End If

        If ConfiguracaoVariavel.LerConfiguracao("ICImprimirVencimento", False) Then
            wsVencimentos = MFObteraReceber(Obs:=True)
            If Not MFEmpty(wsVencimentos) Then
                wsObs.Append(wsVencimentos & vbCrLf)
            End If
        End If

        If ConfiguracaoVariavel.LerConfiguracao("ICImprimirOrcamento", False) AndAlso Not MFEmpty(Orcamentos()) Then
            wsObs.Append("Orçamento(s): " & Orcamentos() & vbCrLf)
        End If

        If ConfiguracaoVariavel.LerConfiguracao("ICImprimirComprador", False) Then
            If Not MFEmpty(Nota.Rows(0)("COMPRADOR").ToString) Then
                wsObs.AppendLine("Comprador: " & Nota.Rows(0)("COMPRADOR").ToString & "" & vbCrLf)
            End If
        End If

        If ConfiguracoesNFe.DANFEImprimirNomeFantasia Then
            If TipoNotaFiscal = TipoNota.Entrada Then
                wsObs.AppendLine("Nome Credor: " & Nota.Rows(0)("NOMECREDOR").ToString & "" & vbCrLf)
            Else
                wsObs.AppendLine("Nome Cliente: " & Nota.Rows(0)("NOMECLIENTECADASTRO").ToString & "" & vbCrLf)
            End If
        End If

        If MFVal(Nota.Rows(0)("CRT").ToString) = 1 Then
            Dim wdlCredICMSSN As Decimal = MFVal(Nota.Rows(0)("Valor_ICM_Original").ToString)
            If wdlCredICMSSN > 0 Then
                Dim wdlAliquota As Decimal = MFVal(Nota.Rows(0)("Aliquota_ICM_Original").ToString)
                If wdlAliquota = 0 Then
                    wdlAliquota = MFFormatarMoeda(MFDividir(MFVal(Nota.Rows(0)("Valor_ICM_Original").ToString), MFVal(Nota.Rows(0)("Base_ICM_Original").ToString)) * 100, 2)
                End If
                wsObs.AppendLine("Permite o aproveitamento do crédito de ICMS no valor de R$ " & MFFormatarMoeda(wdlCredICMSSN, 2) & "; correspondente a alíquota de " & MFFormatarMoeda(wdlAliquota, 2) & "%, nos termos do Art. 23 da LC 123")
            End If
        End If

        If Nota.Rows(0)("OBSERVACAONF").ToString.Trim <> "" Then
            wsObs.AppendLine(vbCrLf & CEOSoftware.Util.RetiraCaracteresEspeciais(Nota.Rows(0)("OBSERVACAONF").ToString.Replace(Chr(13), " ").Replace(Chr(10), " "), "/%$"))
        End If

        Dim MsgPadrao As String = woERP.dbADO.ValorCampoString(String.Format("Select ECFMsgPadrao from SerieNotaFiscal WITH (NOLOCK) where Serie = '{0}' and CodEmpresa = {1}", Nota.Rows(0)("Serie").ToString(), MFVal(Nota.Rows(0)("CodEmpresa"))))

        If Not MFEmpty(MsgPadrao) Then
            wsObs.AppendLine(vbCrLf & MsgPadrao)
        End If

        If Nota.Rows(0)("REFPEDIDOCLIENTE").ToString.Trim <> "" Then
            wsObs.Append("Nº Referência Cliente" & Nota.Rows(0)("REFPEDIDOCLIENTE").ToString)
        End If

        If Not Nota.Rows(0)("FormaEmissao") = TipoEmissao.Normal Then 'Modo de Contingencia
            If ConfiguracoesNFe.DataHoraSCAN <> csDataVazia Then
                wsObs.Append(vbCrLf & "Horário: " & ConfiguracoesNFe.DataHoraSCAN)
            End If
            If Not MFEmpty(ConfiguracoesNFe.ContingenciaMotivo) Then
                wsObs.Append(IIf(ConfiguracoesNFe.DataHoraSCAN <> csDataVazia, " ", vbCrLf) & "Motivo: " & ConfiguracoesNFe.ContingenciaMotivo)
            End If
        End If

        If ConfiguracoesNFe.DANFEMsgPISCOFINS AndAlso (Nota.Select("CodFiscalPIS in ('07', '09')").Length > 0) Then
            If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo3 Then
                wsObs.Append(vbCrLf & CNT_MSG_PIS_COFINS_MODELO3 & ValorIsentoProdutos)
            Else
                wsObs.Append(vbCrLf & CNT_MSG_PIS_COFINS_MODELO1)
            End If
        End If

        If TipoNotaFiscal = TipoNota.Saida AndAlso ConfiguracoesNFe.DANFEImprimirValorCreditoConcedidoObservacao Then
            Dim wsValorCredito As Decimal = woERP.dbADO.ValorCampoNumerico($"Select Sum(ValorCreditoConcedido) from NotaSaidaCondicaoPagamento WITH (NOLOCK) where CodEmpresa={Nota.Rows(0)("CodEmpresa")} and Numero='{Nota.Rows(0)("Numero")}'")
            If MFVal(wsValorCredito) > 0 Then
                wsObs.Append($"{vbCrLf}Crédito concedido: R$ {MFFormatarMoeda(wsValorCredito, 2)}")
            End If
        End If

        MFMensagensNCM(wsObs)
        MFLerMensagensProduto(wsObs)
        If Not MFEmpty(Nota.Rows(0)("TextoMensagem") & "") Then
            wsObs.Append(IIf(Not MFEmpty(wsObs.ToString), vbCrLf, "") & Trim(MFStrTran(MFStrTran(Nota.Rows(0)("TextoMensagem") & "", Chr(13), " "), Chr(10), " ")))
        End If

        For i = 0 To Nota.Rows.Count - 1
            Nota.Rows(i)("OBSERVACAONF") = wsObs.ToString
        Next

        MFFormatarObs()
    End Sub
    Private Sub MFAjustarDados()
        For i = 0 To Nota.Rows.Count - 1
            Dim wsDescricao As String = Nota.Rows(i)("NOMEOFICIAL").ToString
            Dim wdlDesc As Decimal = MFVal(Nota.Rows(i)("TotalDesconto1").ToString)
            Dim wsCodOriginal As String = Nota.Rows(i)("CodOriginal").ToString

            If TipoNotaFiscal = TipoNota.Saida Then ''Não exibi CAMPO valor do IPI no DANFE, quando a empresa não for optante do IPI.
                If Not CBool(Nota.Rows(0)("CONTRIBUINTEIPISNEMPRESA").ToString) Then
                    Nota.Rows(i)("VALOR_IPI") = MFVal("0,00")
                End If
            End If

            If ConfiguracoesNFe.DANFEMsgPISCOFINS Then
                If Nota.Rows(i)("CodFiscalPIS") = "07" OrElse Nota.Rows(i)("CodFiscalPIS") = "09" Then
                    wsDescricao = "(*) " & wsDescricao
                End If
            End If
            If CBool(Cadastros.Dados.EmpresasConfiguracaoVariavel.LerConfiguracao(Nota.Rows(i)("CodEmpresa"), "ImprimirAplicacaoProdutoTaginfAdProd", "0")) AndAlso Not MFEmpty(Nota.Rows(i)("Aplicacao")) Then
                wbImprimirAplicacaoProdutoTaginfAdProd = True
                wsDescricao &= $"{vbCrLf}{Nota.Rows(i)("Aplicacao")}"
            End If

            If CBool(Cadastros.Dados.EmpresasConfiguracaoVariavel.LerConfiguracao(Nota.Rows(i)("CodEmpresa"), "ImprimirEANDescricaoProduto", "0")) AndAlso Not MFEmpty(Nota.Rows(i)("CodEAN")) Then
                wbImprimirEANDescricaoProduto = True
                wsDescricao &= $"{vbCrLf}{Nota.Rows(i)("CodEAN")}"
            End If

            If CBool(ConfiguracaoVariavel.LerConfiguracao("ICImprimirDescontoDescricItem", False)) AndAlso MFVal(wdlDesc) > 0 Then
                wsDescricao &= " - " & "R$ " & MFFormatarMoeda(wdlDesc, 2)
            End If


            If CBool(EmpresasConfiguracaoVariavel.LerConfiguracao(Nota.Rows(i)("CodEmpresa"), "'DANFEImprimirCodOriginal'", False)) Then
                If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo6 OrElse ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo7 Then
                    Nota.Rows(i)("CodProduto") = wsCodOriginal
                Else
                    Nota.Rows(i)("CodDigitado") = wsCodOriginal
                End If
            End If

            If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo6 OrElse ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo7 Then
                Nota.Rows(i)("NomeOficial") = wsDescricao & IIf(ConfiguracoesNFe.DANFELinhaDupla, vbCrLf, "")
            Else
                Nota.Rows(i)("DescricaoProduto") = wsDescricao & IIf(ConfiguracoesNFe.DANFELinhaDupla, vbCrLf, "")
            End If
            Nota.Rows(i)("CNPJEmpresa") = MFFormatarCPFCNPJ(Nota.Rows(i)("CNPJEmpresa").ToString)
            If MFEmpty(Nota.Rows(i)("IDEstrangeiro")) Then
                Nota.Rows(i)("CGC_CPF") = If(MFSomenteNumero(Nota.Rows(i)("CGC_CPF").ToString).Length = 0, Nota.Rows(i)("CGC_CPF").ToString, MFFormatarCPFCNPJ(Nota.Rows(i)("CGC_CPF").ToString))
            Else
                Nota.Rows(i)("CGC_CPF") = Nota.Rows(i)("IDEstrangeiro").ToString
            End If
            Nota.Rows(i)("CGC_CPFTransportador") = MFFormatarCPFCNPJ(Nota.Rows(i)("CGC_CPFTransportador").ToString)
            Nota.Rows(i)("NumeroDANFE") = CInt(MFVal(Nota.Rows(i)("Numero").ToString.Replace(Nota.Rows(i)("Serie").ToString, "")))
            Nota.Rows(i)("EnderecoCliente") = Nota.Rows(i)("EnderecoCliente").ToString & ", " + Nota.Rows(i)("NumeroEndCliente").ToString & ", " & Nota.Rows(i)("ComplementoCliente").ToString

            If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo7 OrElse ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo8 Then
                If Not MFEmpty(Nota.Rows(i)("EnderecoCliEndAdicionais").ToString) Then
                    Nota.Rows(i)("EnderecoCliEndAdicionais") = Nota.Rows(i)("EnderecoCliEndAdicionais").ToString & ", " + Nota.Rows(i)("NumeroCliEndAdicionais").ToString & ", " & Nota.Rows(i)("ComplementoCliEndAdicionais").ToString

                    If MFEmpty(Nota.Rows(i)("CGC_CPFCliEndAdicionais").ToString) Then
                        Nota.Rows(i)("CGC_CPFCliEndAdicionais") = MFFormatarCPFCNPJ(Nota.Rows(i)("CGC_CPFCliente").ToString)
                    Else
                        Nota.Rows(i)("CGC_CPFCliEndAdicionais") = MFFormatarCPFCNPJ(Nota.Rows(i)("CGC_CPFCliEndAdicionais").ToString)
                    End If
                End If
            Else
                Nota.Rows(i)("EnderecoCliEndAdicionais") = Nota.Rows(i)("EnderecoCliEndAdicionais").ToString & ", " + Nota.Rows(i)("NumeroCliEndAdicionais").ToString & ", " & Nota.Rows(i)("ComplementoCliEndAdicionais").ToString
            End If

            Nota.Rows(i)("TotalProduto") = MFTotalProdutoBruto(Nota.Rows(i))
            Nota.Rows(i)("SituacaoTributaria") = If(MFSimplesNacional(), Nota.Rows(i)("CSOSN"), Nota.Rows(i)("SituacaoTributaria"))

            If Nota.Rows(i)("CalculaTotalPorPesoSN") AndAlso MFVal(EmpresasConfiguracaoVariavel.LerConfiguracao(Nota.Rows(i)("CodEmpresa"), "DANFEImprimirUnidadeKg")) > 0 Then
                Nota.Rows(i)("UnidadeDANFe") = "KG"
            End If

            Nota.Rows(i)("Qtde") = MFQuantidade(Nota.Rows(i))

            MFPrecoUnitario(Nota.Rows(i))

            If Nota.Rows(i)("TipoAmbiente") = NFe.EFD.tpTipoAmbiente.Homologação Then
                Nota.Rows(i)("NomeCliente") = "NF-E EMITIDA EM AMBIENTE DE HOMOLOGACAO - SEM VALORFISCAL"
                Nota.Rows(i)("NomeRazao") = "NF-E EMITIDA EM AMBIENTE DE HOMOLOGACAO - SEM VALORFISCAL"
            End If

        Next
    End Sub
    Private Sub MFDescricaoCanhoto()
        Dim wsIdentificacaoCanhoto As New System.Text.StringBuilder
        Dim wsVencimentos As String = ""
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)
        Dim wsMsgRecebemosDe As String = "RECEBEMOS DE @RazaoSocial OS PRODUTOS CONSTANTES DA NOTA FISCAL INDICADA AO LADO"

        If ConfiguracoesNFe.DANFEImprimirIdentificacaoCanhoto Then
            If Nota.Rows(0)("TipoAmbiente") = CEOSoftware.ERP.NFe.EFD.tpTipoAmbiente.Homologação Then
                wsIdentificacaoCanhoto.Append(CNT_RAZAO_SOCIAL_HOMOLOGACAO)
            Else
                If TipoNotaFiscal = TipoNota.Saida Then
                    If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
                        wsIdentificacaoCanhoto.Append(Nota.Rows(0)("NOMECLIENTE"))
                    Else
                        wsIdentificacaoCanhoto.Append(String.Format("{0}{1}", Nota.Rows(0)("NOMECLIENTE"), If(Nota.Rows(0)("NOMECLIENTE") <> Nota.Rows(0)("NomeClienteCadastro"), " (" & Nota.Rows(0)("NomeClienteCadastro") & ")", "")))
                    End If
                Else
                    wsIdentificacaoCanhoto.Append(" (" & Nota.Rows(0)("NOMECREDOR").ToString & ")")
                    wsIdentificacaoCanhoto.Append(" - " & Nota.Rows(0)("CODCREDOR").ToString & "")
                End If
            End If

            wsIdentificacaoCanhoto.Append(" - R$ " & MFFormatarMoeda(MFVal(Nota.Rows(0)("VALORNOTA").ToString)) & "")
            If Not MFEmpty(Nota.Rows(0)("NOMEPORTADOR").ToString) Then
                wsIdentificacaoCanhoto.Append(" - " & Nota.Rows(0)("NOMEPORTADOR").ToString & "")
            End If
            wsVencimentos = MFObteraReceber(True)
            If wsVencimentos.Trim <> "" Then
                wsIdentificacaoCanhoto.Append(" - Vencimento(s): " & wsVencimentos)
            End If
            If Nota.Rows(0)("NOMECONDICAO").ToString.Trim <> "" Then
                wsIdentificacaoCanhoto.Append(" - Cond. pagto. " & Nota.Rows(0)("NOMECONDICAO").ToString)
            End If
        End If

        If ConfiguracoesNFe.DANFEImprimirCodVendedorCanhoto AndAlso ConfiguracoesNFe.DANFEImprimirNomeVendedor Then
            wsIdentificacaoCanhoto.Append(" Vend.: " & Nota.Rows(0)("CODVENDEDOR").ToString & " - " & Nota.Rows(0)("NOMEVENDEDOR").ToString)
        ElseIf ConfiguracoesNFe.DANFEImprimirCodVendedorCanhoto AndAlso Not ConfiguracoesNFe.DANFEImprimirNomeVendedor Then
            wsIdentificacaoCanhoto.Append(" Vend.: " & Nota.Rows(0)("CODVENDEDOR").ToString)
        ElseIf Not ConfiguracoesNFe.DANFEImprimirCodVendedorCanhoto AndAlso ConfiguracoesNFe.DANFEImprimirNomeVendedor Then
            wsIdentificacaoCanhoto.Append(" Vend.: " & Nota.Rows(0)("NOMEVENDEDOR").ToString)
        End If

        If ConfiguracoesNFe.DANFEImprimirCodCargaCanhoto AndAlso MFVal(Nota.Rows(0)("CODCARGA").ToString) > 0 Then
            wsIdentificacaoCanhoto.Append("  Carga: " & Nota.Rows(0)("CODCARGA").ToString)
        End If

        For i = 0 To Nota.Rows.Count - 1
            Nota.Rows(i)("RECEBEMOSDE") = wsMsgRecebemosDe.Replace("@RazaoSocial", Nota.Rows(0)("RazaoSocialEmpresa").ToString)
            Nota.Rows(i)("IDENTIFICACAOCANHOTO") = wsIdentificacaoCanhoto.ToString
        Next

    End Sub
    Private Sub MFFormatarObs()
        Dim wsTexto As String() = Split(Nota.Rows(0)("OBSERVACAONF"), System.Environment.NewLine)
        Dim wsTextoFinal As String() = New String() {}
        Dim wsResultado As String = ""

        ''Criando todas as linhas no array
        For i As Integer = 0 To wsTexto.Length - 1
            Dim waLinha As String() = PixelEmTamanhoString(wsTexto(i), New System.Drawing.Font("Courier New", 6, Drawing.FontStyle.Bold), 456)
            For j As Integer = 0 To waLinha.Length - 1
                Util.AddItemArray(wsTextoFinal, waLinha(j))
            Next
        Next

        '' Página 1 cabe menos linhas por causa do cabeçalho (Tributos, Vendedor, etc.)
        '' Páginas seguintes cabem mais pois começam limpas
        Dim wiLinhasPagina1 As Integer = 11  ' ← ajuste se necessário (testa 10, 11, 12)
        Dim wiLinhasDemais As Integer = 13   ' ← ajuste se necessário

        Dim wiTotal As Integer = wsTextoFinal.Length
        Dim y As Integer = 0

        '' Só quebra se o texto não couber na página 1
        If wiTotal > wiLinhasPagina1 Then

            '' Insere quebra ao final da página 1
            AddItemArrayPos(wsTextoFinal, wiLinhasPagina1 + y, ">> Continua@QUEBRARPAGINA")
            y += 1

            '' Calcula e insere quebras das páginas seguintes
            Dim wiRestante As Integer = wiTotal - wiLinhasPagina1
            Dim wiPaginasExtras As Integer = Math.Truncate(wiRestante / wiLinhasDemais)

            For i As Integer = 1 To wiPaginasExtras
                AddItemArrayPos(wsTextoFinal, wiLinhasPagina1 + (i * wiLinhasDemais) + y, ">> Continua@QUEBRARPAGINA")
                y += 1
            Next

        End If

        ''Após a criação da nova string com as quebras de página incluir novo valor para Obs
        For i As Integer = 0 To wsTextoFinal.Length - 1
            wsResultado &= IIf(wsResultado <> "", System.Environment.NewLine, "") & wsTextoFinal(i)
        Next

        For i As Integer = 0 To Nota.Rows.Count - 1
            Nota.Rows(i)("OBSERVACAONF") = wsResultado
        Next
    End Sub
    Private Function MFQuantidade(ByVal pMovimentoEstoque As DataRow) As String
        pMovimentoEstoque("Quantidade") = MFFormatarMoeda(MFVal(pMovimentoEstoque("Quantidade")), MFVal(pMovimentoEstoque("NumDecimais")))
        If pMovimentoEstoque("TipoNota") = "1" Then
            If UCase(pMovimentoEstoque("UnidadeSaida")) <> UCase(pMovimentoEstoque("UnidadeDANFe")) Then
                If Len(MFVal(pMovimentoEstoque("Quantidade")).ToString) < 5 Then
                    Return MFVal(pMovimentoEstoque("Quantidade")) & " " & Left(pMovimentoEstoque("UnidadeSaida") & "", 2)
                Else
                    Return MFVal(pMovimentoEstoque("Quantidade")) & Left(pMovimentoEstoque("UnidadeSaida") & "", 2)
                End If
            End If
        End If

        If MFVal(pMovimentoEstoque("NumDecimais")) = 0 Then Return MFVal(pMovimentoEstoque("Quantidade"))
        Return pMovimentoEstoque("Quantidade")
    End Function
    Private Sub MFPrecoUnitario(ByVal pMovimentoEstoque As DataRow)

        If MFVal(pMovimentoEstoque("NumDecimaisPreco")) < 2 Then
            pMovimentoEstoque("NumDecimaisPreco") = 2
        ElseIf MFVal(pMovimentoEstoque("NumDecimaisPreco")) > 4 Then
            pMovimentoEstoque("NumDecimaisPreco") = 4
        End If

        Dim wdcQuantidade As Decimal = If(pMovimentoEstoque("CalculaTotalPorPesoSN"), MFVal(pMovimentoEstoque("PESOLIQUIDO").ToString), MFVal(pMovimentoEstoque("Quantidade").ToString))
        If CBool(EmpresasConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Empresa.Codigo, "DANFEImprimirPrecoSemDesconto")) Then
            pMovimentoEstoque("PrecoSemDesconto") = MFFormatarMoeda(MFVal(pMovimentoEstoque("PrecoSemDesconto")), MFVal(pMovimentoEstoque("NumDecimaisPreco")))
            If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo5 AndAlso MFVal(pMovimentoEstoque("PercentualDesconto")) > 0 Then
                pMovimentoEstoque("PrecoUnitario") = MFFormatarMoeda(MFDividir(MFVal(pMovimentoEstoque("TotalTributado").ToString), wdcQuantidade), MFVal(pMovimentoEstoque("NumDecimaisPreco")))
            Else
                pMovimentoEstoque("PrecoUnitario") = MFFormatarMoeda(MFVal(pMovimentoEstoque("PrecoUnitario")), MFVal(pMovimentoEstoque("NumDecimaisPreco")))
            End If
        Else
            pMovimentoEstoque("PrecoUnitario") = MFFormatarMoeda(MFDividir(MFVal(pMovimentoEstoque("TotalTributado")), wdcQuantidade), MFVal(pMovimentoEstoque("NumDecimaisPreco")))
            pMovimentoEstoque("PrecoSemDesconto") = MFFormatarMoeda(MFVal(pMovimentoEstoque("PrecoSemDesconto")), MFVal(pMovimentoEstoque("NumDecimaisPreco")))
        End If
    End Sub
    Private Function MFTotalProdutoBruto(ByVal pMovimentoEstoque As DataRow) As Decimal
        Dim wbTotalporKg As Boolean = pMovimentoEstoque("CalculaTotalPorPesoSN")
        Dim wdcQuantidade As Decimal = IIf(wbTotalporKg, MFVal(pMovimentoEstoque("PESOLIQUIDO").ToString), MFVal(pMovimentoEstoque("Quantidade").ToString))
        Dim wdcPrecoUnitario As Decimal

        If CBool(EmpresasConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Empresa.Codigo, "DANFEImprimirPrecoSemDesconto")) Then
            wdcPrecoUnitario = MFVal(pMovimentoEstoque("PRECOUNITARIO").ToString)
        Else
            wdcPrecoUnitario = MFDividir(MFVal(pMovimentoEstoque("TotalTributado").ToString), wdcQuantidade)
        End If

        If wbTotalporKg Then
            wdcQuantidade = MFVal(pMovimentoEstoque("PESOLIQUIDO").ToString)
        Else
            wdcQuantidade = MFVal(pMovimentoEstoque("QUANTIDADE").ToString)
        End If

        Return MFRound(wdcPrecoUnitario * wdcQuantidade, 2, IIf(pMovimentoEstoque("TIPOARREDONDAMENTO").ToString = "A", Util.CSTipoArredondamento.Arredondar, Util.CSTipoArredondamento.Truncar))
    End Function
    Private Function MFSimplesNacional() As Boolean
        Return woERP.Configuracao.Empresa.TipoTributacao <> 0 AndAlso Not Nota.Rows(0)("ExtrapolouSublimiteSimplesNacional")
    End Function
    Public Sub MFLerMensagensProduto(ByRef pObs As StringBuilder)
        Dim wsMensagem As String = woERP.dbADO.ValorCampoString(String.Format("exec dbo.CsspMensagensProduto '{0}',{1},'{2}','{3}'", Nota.Rows(0)("Numero"), Nota.Rows(0)("CodEmpresa"), If(Nota.Rows(0)("TipoNota") = "1", Nota.Rows(0)("CodCliente"), Nota.Rows(0)("CodCredor")), If(Nota.Rows(0)("TipoNota") = "1", "S", "E")))
        If Not MFEmpty(wsMensagem) Then
            pObs.Append(If(Not MFEmpty(pObs.ToString), vbCrLf, ""))
            pObs.Append(wsMensagem)
        End If
    End Sub
    Private Sub MFMensagensNCM(ByRef pObs As StringBuilder)
        Dim waNCM As New ArrayList

        For Each Produto In Nota.Select("CodNCM <> ''")
            If Array.IndexOf(waNCM.ToArray, Produto("CodNCM")) < 0 Then
                waNCM.Add(Produto("CodNCM"))
            End If
        Next

        Using woSQL As New ADO.SQL
            woSQL.TabelaPrincipal("TabelaNCM")

            woSQL.CampoRetorno("TabelaNCM.CodMensagem", "convert(nvarchar(max), MensagensProduto.Mensagem) as Mensagem")

            woSQL.Relacionar("TabelaNCM", "CodMensagem", "MensagensProduto", "CodMensagem")

            woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "CodNCM", "('" & MFImplode("','", waNCM) & "')", "in")
            woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "convert(nvarchar(max), MensagensProduto.Mensagem)", "''", "<>")
            woSQL.AgruparPor("TabelaNCM.CodMensagem, convert(nvarchar(max), MensagensProduto.Mensagem)")

            Dim wdtMsg As DataTable = woERP.dbADO.DataTable(woSQL.SQLSelecao)
            For Each Msg In wdtMsg.Rows
                pObs.Append(Msg("Mensagem") & vbCrLf)
            Next
        End Using
    End Sub
    Public Function Orcamentos() As String
        Dim wsOrcamentos As String = ""
        Dim wsSerie As String = String.Empty
        Dim wiTipoSerie As Integer = 0

        For Each woRow As DataRow In Nota.Rows
            If woRow("NumOrcamento").ToString.Trim <> "" AndAlso Not wsOrcamentos.Contains(woRow("NumOrcamento").ToString.Trim) Then
                wsSerie = VerNumeroSerie(woRow("NumOrcamento").ToString.Trim, csTipoRetorno.Serie)
                wiTipoSerie = woERP.dbADO.ValorCampoNumerico($"Select TipoSerie from SerieNotaFiscal WITH (NOLOCK) where Serie ='{wsSerie}' and CodEmpresa = {woRow("CodEmpresa").ToString.Trim}")
                If wiTipoSerie <> 1 Then
                    Exit For
                Else
                    If Not MFEmpty(wsOrcamentos) Then
                        wsOrcamentos += "; "
                    End If
                    wsOrcamentos += woRow("NumOrcamento").ToString.Trim
                End If
            End If
        Next

        Return wsOrcamentos
    End Function
    Private Sub MFAmbienteContingencia()

        Dim wsMsg As String = ""

        Select Case Nota.Rows(0)("FormaEmissao")
            Case "2", "3", "5"
                wsMsg = "DANFE em Contingência - Impresso em decorrência de problemas técnicos."
            Case "4"
                wsMsg = "DANFE impresso em contingência - DPEC regularmente recebida pela Receita Federal do Brasil."
        End Select

        RptGeral.Report.FindControl("txtMensagemContingencia", True).Visible = False
        RptGeral.Report.FindControl("txtSemValorFiscal", True).Visible = False

        If Not MFEmpty(wsMsg) Then
            RptGeral.Report.FindControl("txtMensagemContingencia", True).Visible = True
            RptGeral.Report.FindControl("txtMensagemContingencia", True).Text = wsMsg
        End If

        If Nota.Rows(0)("TipoAmbiente") <> "1" OrElse MFEmpty(Nota.Rows(0)("NFeProtocolo")) Then
            RptGeral.Report.FindControl("txtSemValorFiscal", True).Visible = True
        End If
    End Sub
#End Region
#Region "aReceber"
    Private Function MFObteraReceber(Optional Canhoto As Boolean = False, Optional Obs As Boolean = False) As String
        Dim woSQL As New CEOSoftware.ADO.SQL
        Dim woDuplicatas As DataTable = Nothing
        Dim wsVencimentos As String = ""

        woSQL.TabelaPrincipal("aReceber")
        woSQL.CampoRetorno("NUMERO", "(VALOR - (VALORDESCONTO + VALORRETIDO)) as VALOR", "DATAVENCIMENTO")

        woSQL.Relacionar("+aReceber", "CodTipoDocumento", "TipoDocumento", "CodTipoDocumento")

        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "NumeroNFOrigem", Me.Numero, "=")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", Me.CodEmpresa, "=")
        woSQL.SelecionarStringSQL("IsNull(TipoDocumento.NaoMostrarDANFESN,cast(0 as bit)) = 0")

        woDuplicatas = woERP.dbADO.DataTable(woSQL.SQLSelecao)

        If woDuplicatas IsNot Nothing Then
            For Each woRow As DataRow In woDuplicatas.Rows
                If Obs Then
                    wsVencimentos &= IIf(wsVencimentos = "", "Vencimento(s): ", "; ") & MFFormatarData(CDate(woRow("DATAVENCIMENTO").ToString))
                Else
                    wsVencimentos &= "Nº: " & woRow("NUMERO") & ", Venc: " & MFFormatarData(CDate(woRow("DATAVENCIMENTO").ToString)) & IIf(Not Canhoto, ", R$: " & MFVal(woRow("Valor").ToString).ToString("0.00"), "") & "; "
                End If
            Next
        End If

        Return wsVencimentos
    End Function
#End Region
#Region "Controle impressão"
    Private Sub MFAntesImprimir()

        If txObs Is Nothing Then
            txObs = RptGeral.FindControl("txObsPrint", True)

            xrCodigoM5 = RptGeral.FindControl("xrCodigoM5", True)
            xrCodigoM4 = RptGeral.FindControl("xrCodigoM4", True)
            xrCodigoM6 = RptGeral.FindControl("xrCodigoM6", True)

            txFaturas = RptGeral.FindControl("txFaturas", True)

            RemoveHandler txObs.BeforePrint, AddressOf MFBeforePrintObs
            AddHandler txObs.BeforePrint, AddressOf MFBeforePrintObs

            RemoveHandler txFaturas.BeforePrint, AddressOf MFBeforePrinttxFaturas
            AddHandler txFaturas.BeforePrint, AddressOf MFBeforePrinttxFaturas

            AddHandler xrCodigoM5.BeforePrint, AddressOf MFControlePagina
            AddHandler xrCodigoM4.BeforePrint, AddressOf MFControlePagina
            AddHandler xrCodigoM6.BeforePrint, AddressOf MFControlePagina

            MFConfiguraModelo()
            MFAmbienteContingencia()

            ''Quando desenvolvido no windows 8, a linha abaixo não executa quando depurando o sistema
            If IO.File.Exists(Nota.Rows(0)("NomeLogotipoDANFE")) Then
                DirectCast(RptGeral.Report.FindControl("pbLogoDanfe", True), XRPictureBox).Image = System.Drawing.Image.FromFile(Nota.Rows(0)("NomeLogotipoDANFE"))
            End If
        End If

        If Not woERP.ModoProjeto Then
            RptGeral.CreateDocument()
        End If
    End Sub
    Private Sub MFBeforePrinttxFaturas(sender As Object, e As Drawing.Printing.PrintEventArgs)
        If sender.Text = "" Then
            sender.Text = MFObteraReceber()
        End If
    End Sub
    Private Sub MFBeforePrintObs(sender As Object, e As Drawing.Printing.PrintEventArgs)
        If RptGeral.Pages.Count < Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA").Length Then
            Dim wsObs As String = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA")(DirectCast(sender.Report, xrNovoRelatorio).Pages.Count)
            If Not MFEmpty(wsObs) Then
                If Asc(wsObs.Substring(1, 1)) = 10 Then
                    wsObs = Right(wsObs, wsObs.Length - 2)
                End If
            End If
            txObs.Text = wsObs
        Else
            txObs.Text = ""
        End If
    End Sub
    Private Sub MFConfiguraModelo()
        If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo6 Then
            MFPreencherItensModelo6()
        ElseIf ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo1 OrElse ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo3 OrElse ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo4 Then
            MFPreencherItensModelo4()
        ElseIf ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo5 Then
            MFPreencherItensModelo5()
        ElseIf ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo7 Then
            MFPreencherItensModelo7()
        ElseIf ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo8 Then
            MFPreencherItensModelo8()
        Else
            MFPreencherItensModelo9()
        End If
    End Sub
    Private Sub MFPreencherItensModelo4()
        If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = True
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo4", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 525)
            RptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 0)
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5", True).Location = New Point(3.96, 540.88)
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
        Else
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = True
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo4", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 525)
            RptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 0)
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345

            RptGeral.Report.FindControl("lnCanhoto2", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("bottMargem", True).HeightF = 220
        End If

        If woERP.Configuracao.TamanhoCodProduto > 7 Then
            RptGeral.Report.FindControl("tableCell1", True).SizeF = New SizeF(50, 13.54173)
            RptGeral.Report.FindControl("xrCodigoM4", True).SizeF = New SizeF(50, 13.54173)
        End If

        RptGeral.Report.FindControl("pnLocalEntrega", True).Visible = False

        If MFSimplesNacional() Then
            RptGeral.Report.FindControl("tableCell4", True).Text = "CSOSN"
        End If

        AjustarLinhaDupla()

        If ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla OrElse wbImprimirAplicacaoProdutoTaginfAdProd OrElse wbImprimirEANDescricaoProduto Then

            If wbImprimirAplicacaoProdutoTaginfAdProd Then
                DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = False
            Else
                DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = True
            End If
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).WordWrap = True
            RptGeral.Report.FindControl("bottMargem", True).Height = 210
        Else
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = False
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).WordWrap = False
        End If

        If ConfiguracoesNFe.DANFENaoImprimirPeso Then
            Dim woTableItem As XRTable = RptGeral.Report.FindControl("tbModelo4Itens", True)
            Dim woTableCellItem As XRTableCell = RptGeral.Report.FindControl("xrPesoM4", True)

            Dim woTable As XRTable = RptGeral.Report.FindControl("tbModelo4", True)
            Dim woTableCell As XRTableCell = RptGeral.Report.FindControl("tcPesoM4", True)

            woTable.DeleteColumn(woTableCell)
            woTableItem.DeleteColumn(woTableCellItem)
        End If
    End Sub
    Private Sub MFPreencherItensModelo5()
        If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
            RptGeral.Report.FindControl("tbModelo4", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).Visible = False
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = True

            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 301.19)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo5", True).Location = New Point(RptGeral.Report.FindControl("tbModelo5", True).Location.X, 525)
            RptGeral.Report.FindControl("tbModelo5Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo5Itens", True).Location.X, 0)

            RptGeral.Report.FindControl("tbModelo6", True).Location = New Point(3.22, 623.99)
            RptGeral.Report.FindControl("tbModelo6Itens", True).Location = New Point(0.57, 0)
            RptGeral.Report.FindControl("tbModelo6", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).Visible = False

            RptGeral.Report.FindControl("pnCabecalho", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("tbModelo4", True).Location = New Point(3.96, 540.88)
            RptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(3.96, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
        Else
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = True
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("tbModelo4Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("tbModelo6Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 301.19)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo5", True).Location = New Point(RptGeral.Report.FindControl("tbModelo5", True).Location.X, 525)
            RptGeral.Report.FindControl("tbModelo5Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo5Itens", True).Location.X, 0)
            RptGeral.Report.FindControl("tbModelo6", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).Visible = False
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345

            RptGeral.Report.FindControl("lnCanhoto2", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("bottMargem", True).HeightF = 220
        End If

        If woERP.Configuracao.TamanhoCodProduto > 7 Then
            RptGeral.Report.FindControl("tableCell31", True).SizeF = New SizeF(50, 13.54173)
            RptGeral.Report.FindControl("xrCodigoM5", True).SizeF = New SizeF(50, 13.54173)
        End If

        If MFSimplesNacional() Then
            RptGeral.Report.FindControl("tableCell34", True).Text = "CSOSN"
        End If

        RptGeral.Report.FindControl("pnLocalEntrega", True).Visible = False

        AjustarLinhaDupla()

        If ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla OrElse wbImprimirAplicacaoProdutoTaginfAdProd OrElse wbImprimirEANDescricaoProduto Then
            If wbImprimirAplicacaoProdutoTaginfAdProd Then
                DirectCast(RptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).Multiline = False
            Else
                DirectCast(RptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).Multiline = True
            End If
            DirectCast(RptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).WordWrap = True
            RptGeral.Report.FindControl("bottMargem", True).Height = 210
        Else
            DirectCast(RptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).Multiline = False
            DirectCast(RptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).WordWrap = False
        End If

        If ConfiguracoesNFe.DANFENaoImprimirPeso Then
            Dim woTable As XRTable = RptGeral.Report.FindControl("tbModelo5", True)
            Dim woTableCell As XRTableCell = RptGeral.Report.FindControl("tcPesoM5", True)
            Dim woTableItem As XRTable = RptGeral.Report.FindControl("tbModelo5Itens", True)
            Dim woTableCellItem As XRTableCell = RptGeral.Report.FindControl("xrPesoM5", True)

            woTable.DeleteColumn(woTableCell)
            woTableItem.DeleteColumn(woTableCellItem)
        End If
    End Sub
    Private Sub MFPreencherItensModelo6()
        If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = True
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo6", True).Location = New Point(RptGeral.Report.FindControl("tbModelo6", True).Location.X, 525)
            RptGeral.Report.FindControl("tbModelo6Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo6Itens", True).Location.X, 0)
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5", True).Location = New Point(3.96, 540.88)
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
        Else
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = True
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo6", True).Location = New Point(RptGeral.Report.FindControl("tbModelo6", True).Location.X, 525)
            RptGeral.Report.FindControl("tbModelo6Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo6Itens", True).Location.X, 0)
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345

            RptGeral.Report.FindControl("lnCanhoto2", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("bottMargem", True).HeightF = 220
        End If

        If woERP.Configuracao.TamanhoCodProduto > 7 Then
            RptGeral.Report.FindControl("tableCell22", True).SizeF = New SizeF(50, 13.54173)
            RptGeral.Report.FindControl("xrCodigoM6", True).SizeF = New SizeF(50, 13.54173)
        End If

        If MFSimplesNacional() Then
            RptGeral.Report.FindControl("tableCell47", True).Text = "CSOSN"
        End If

        RptGeral.Report.FindControl("pnLocalEntrega", True).Visible = False

        AjustarLinhaDupla()

        If ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla OrElse wbImprimirAplicacaoProdutoTaginfAdProd OrElse wbImprimirEANDescricaoProduto Then
            If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
                MFAjustarMargem()
            End If
            DirectCast(RptGeral.Report.FindControl("tableCell16", True), XRLabel).Multiline = True
            DirectCast(RptGeral.Report.FindControl("tableCell16", True), XRLabel).WordWrap = True
            RptGeral.Report.FindControl("bottMargem", True).Height = 210
        Else
            DirectCast(RptGeral.Report.FindControl("tableCell16", True), XRLabel).Multiline = False
            DirectCast(RptGeral.Report.FindControl("tableCell16", True), XRLabel).WordWrap = False
        End If
    End Sub
    Private Sub MFPreencherItensModelo7()
        If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = True
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5", True).Location = New Point(3.96, 540.88)
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
        Else
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = True
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo4Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345

            RptGeral.Report.FindControl("lnCanhoto2", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("bottMargem", True).HeightF = 220
        End If

        If woERP.Configuracao.TamanhoCodProduto > 7 Then
            RptGeral.Report.FindControl("tableCell22", True).SizeF = New SizeF(50, 13.54173)
            RptGeral.Report.FindControl("xrCodigoM6", True).SizeF = New SizeF(50, 13.54173)
        End If

        If MFSimplesNacional() Then
            RptGeral.Report.FindControl("tableCell47", True).Text = "CSOSN"
        End If


        If Not MFEmpty(Nota.Rows(0)("EnderecoCliEndAdicionais").ToString) AndAlso (Nota.Rows(0)("EnderecoCliEndAdicionais").ToString <> Nota.Rows(0)("EnderecoCliente").ToString) Then
            RptGeral.Report.FindControl("tbModelo6", True).Location = New Point(RptGeral.Report.FindControl("tbModelo6", True).Location.X, 632)
        Else
            RptGeral.Report.FindControl("pnLocalEntrega", True).Visible = False
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo6", True).Location = New Point(RptGeral.Report.FindControl("tbModelo6", True).Location.X, 525)
        End If
        RptGeral.Report.FindControl("tbModelo6Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo6", True).Location.X, 0)


        AjustarLinhaDupla()

        If ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla OrElse wbImprimirAplicacaoProdutoTaginfAdProd OrElse wbImprimirEANDescricaoProduto Then
            If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
                MFAjustarMargem()
            End If
            DirectCast(RptGeral.Report.FindControl("tableCell16", True), XRLabel).Multiline = True
            DirectCast(RptGeral.Report.FindControl("tableCell16", True), XRLabel).WordWrap = True
            RptGeral.Report.FindControl("bottMargem", True).Height = 210
        Else
            DirectCast(RptGeral.Report.FindControl("tableCell16", True), XRLabel).Multiline = False
            DirectCast(RptGeral.Report.FindControl("tableCell16", True), XRLabel).WordWrap = False
        End If
    End Sub
    Private Sub MFPreencherItensModelo8()
        If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = True
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5", True).Location = New Point(3.96, 540.88)
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
        Else
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = True
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
            RptGeral.Report.FindControl("lnCanhoto2", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("bottMargem", True).HeightF = 220
        End If

        If woERP.Configuracao.TamanhoCodProduto > 7 Then
            RptGeral.Report.FindControl("tableCell1", True).SizeF = New SizeF(50, 13.54173)
            RptGeral.Report.FindControl("xrCodigoM4", True).SizeF = New SizeF(50, 13.54173)
        End If

        If MFSimplesNacional() Then
            RptGeral.Report.FindControl("tableCell4", True).Text = "CSOSN"
        End If

        RptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 0)

        If Not MFEmpty(Nota.Rows(0)("EnderecoCliEndAdicionais").ToString) AndAlso (Nota.Rows(0)("EnderecoCliEndAdicionais").ToString <> Nota.Rows(0)("EnderecoCliente").ToString) Then
            RptGeral.Report.FindControl("tbModelo4", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 632)
        Else
            RptGeral.Report.FindControl("pnLocalEntrega", True).Visible = False
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo4", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 525)
        End If

        AjustarLinhaDupla()

        If ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla OrElse wbImprimirAplicacaoProdutoTaginfAdProd OrElse wbImprimirEANDescricaoProduto Then
            If wbImprimirAplicacaoProdutoTaginfAdProd Then
                DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = False
            Else
                DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = True
            End If
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).WordWrap = True
            RptGeral.Report.FindControl("bottMargem", True).Height = 210
        Else
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = False
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).WordWrap = False
        End If

        If ConfiguracoesNFe.DANFENaoImprimirPeso Then
            Dim woTableItem As XRTable = RptGeral.Report.FindControl("tbModelo4Itens", True)
            Dim woTableCellItem As XRTableCell = RptGeral.Report.FindControl("xrPesoM4", True)

            Dim woTable As XRTable = RptGeral.Report.FindControl("tbModelo4", True)
            Dim woTableCell As XRTableCell = RptGeral.Report.FindControl("tcPesoM4", True)

            woTable.DeleteColumn(woTableCell)
            woTableItem.DeleteColumn(woTableCellItem)
        End If
    End Sub
    Private Sub MFPreencherItensModelo9()
        If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = True
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = True
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo4", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 525)
            RptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 0)
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5", True).Location = New Point(3.96, 540.88)
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
        Else
            RptGeral.Report.FindControl("rhCanhoto", True).Visible = True
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Visible = False
            RptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            RptGeral.Report.FindControl("lnCanhoto2", True).Visible = False
            RptGeral.Report.FindControl("pnCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(RptGeral.Report.FindControl("lbDadosProdutos", True).Location.X, 515.8)
            RptGeral.Report.FindControl("tbModelo4", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 525)
            RptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(RptGeral.Report.FindControl("tbModelo4", True).Location.X, 0)
            RptGeral.Report.FindControl("tbModelo5", True).Visible = False
            RptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).Visible = False
            RptGeral.Report.FindControl("tbModelo6Itens", True).LocationF = New Point(0, 0)
            RptGeral.Report.FindControl("GroupPage", True).Height = 555.7345

            RptGeral.Report.FindControl("lnCanhoto2", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("lbIdentificacaoCanhotoRodape", True).Location = New Point(0, 0)
            RptGeral.Report.FindControl("bottMargem", True).HeightF = 220
        End If

        If woERP.Configuracao.TamanhoCodProduto > 7 Then
            RptGeral.Report.FindControl("tableCell1", True).SizeF = New SizeF(50, 13.54173)
            RptGeral.Report.FindControl("xrCodigoM4", True).SizeF = New SizeF(50, 13.54173)
        End If

        RptGeral.Report.FindControl("pnLocalEntrega", True).Visible = False

        If MFSimplesNacional() Then
            RptGeral.Report.FindControl("tableCell4", True).Text = "CSOSN"
        End If

        AjustarLinhaDupla()

        MFAjustarFontesModelo9("Times New Roman", 8.5)


        If ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla OrElse wbImprimirAplicacaoProdutoTaginfAdProd OrElse wbImprimirEANDescricaoProduto Then

            If wbImprimirAplicacaoProdutoTaginfAdProd Then
                DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = False
                If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
                    RptGeral.Report.FindControl("topMargem", True).HeightF = 10
                Else
                    RptGeral.Report.FindControl("bottMargem", True).HeightF = 300
                End If
            Else
                DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = True
            End If
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).WordWrap = True
            RptGeral.Report.FindControl("bottMargem", True).Height = 210
        Else
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = False
            DirectCast(RptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).WordWrap = False
        End If

        If ConfiguracoesNFe.DANFENaoImprimirPeso Then
            Dim woTableItem As XRTable = RptGeral.Report.FindControl("tbModelo4Itens", True)
            Dim woTableCellItem As XRTableCell = RptGeral.Report.FindControl("xrPesoM4", True)

            Dim woTable As XRTable = RptGeral.Report.FindControl("tbModelo4", True)
            Dim woTableCell As XRTableCell = RptGeral.Report.FindControl("tcPesoM4", True)

            woTable.DeleteColumn(woTableCell)
            woTableItem.DeleteColumn(woTableCellItem)
        End If
    End Sub
    Private Sub MFAjustarFontesModelo9(ByVal pNome As String, ByVal pTamanho As Single)
        RptGeral.Report.FindControl("txNomeOficial2", True).Font = New System.Drawing.Font(pNome, 9.5)
        RptGeral.Report.FindControl("xrNCMM4", True).Font = New System.Drawing.Font(pNome, 7.5)

        RptGeral.Report.FindControl("xrCSTM4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrCSTM4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrCSTM4", True).WidthF = 23
        RptGeral.Report.FindControl("tableCell4", True).WidthF = 23

        RptGeral.Report.FindControl("xrCFOPM4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrCFOPM4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell5", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrCFOPM4", True).WidthF = 32
        RptGeral.Report.FindControl("tableCell5", True).WidthF = 32

        RptGeral.Report.FindControl("xrUnidadeM4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrUnidadeM4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell6", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrUnidadeM4", True).WidthF = 32
        RptGeral.Report.FindControl("tableCell6", True).WidthF = 32

        RptGeral.Report.FindControl("xrQuantidadeM4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrQuantidadeM4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell7", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrQuantidadeM4", True).WidthF = 48
        RptGeral.Report.FindControl("tableCell7", True).WidthF = 48

        RptGeral.Report.FindControl("xrPesoM4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrPesoM4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tcPesoM4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrPesoM4", True).WidthF = 51
        RptGeral.Report.FindControl("tcPesoM4", True).WidthF = 51

        RptGeral.Report.FindControl("xrValorUnitarioM4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrValorUnitarioM4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell9", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrValorUnitarioM4", True).WidthF = 55
        RptGeral.Report.FindControl("tableCell9", True).WidthF = 55

        RptGeral.Report.FindControl("xrValorTotalM4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrValorTotalM4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell10", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter

        RptGeral.Report.FindControl("xrBC_ICMS_M4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrBC_ICMS_M4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell11", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrBC_ICMS_M4", True).WidthF = 50
        RptGeral.Report.FindControl("tableCell11", True).WidthF = 50

        RptGeral.Report.FindControl("xrV_ICMS_M4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrV_ICMS_M4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell12", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrV_ICMS_M4", True).WidthF = 49
        RptGeral.Report.FindControl("tableCell12", True).WidthF = 49

        RptGeral.Report.FindControl("XrTableCell30", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("XrTableCell30", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell13", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("XrTableCell30", True).WidthF = 38
        RptGeral.Report.FindControl("tableCell13", True).WidthF = 38

        RptGeral.Report.FindControl("xrPercICMS_M4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrPercICMS_M4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell14", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrPercICMS_M4", True).WidthF = 32
        RptGeral.Report.FindControl("tableCell14", True).WidthF = 32

        RptGeral.Report.FindControl("xrPercIPI_M4", True).Font = New System.Drawing.Font(pNome, pTamanho)
        RptGeral.Report.FindControl("xrPercIPI_M4", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("tableCell15", True).TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        RptGeral.Report.FindControl("xrPercIPI_M4", True).WidthF = 24
        RptGeral.Report.FindControl("tableCell15", True).WidthF = 24
    End Sub
    Private Sub AjustarLinhaDupla()
        RptGeral.Report.FindControl("Detail", True).Height = 13.54166
    End Sub
    Private Sub MFAjustarMargem()
        RptGeral.Report.FindControl("topMargem", True).HeightF = 20
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' To detect redundant calls

    ' IDisposable
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not disposedValue Then
            If disposing Then
                ' TODO: dispose managed state (managed objects).
            End If

            ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
            ' TODO: set large fields to null.
        End If
        disposedValue = True
    End Sub

    ' TODO: override Finalize() only if Dispose(disposing As Boolean) above has code to free unmanaged resources.
    'Protected Overrides Sub Finalize()
    '    ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
    '    Dispose(False)
    '    MyBase.Finalize()
    'End Sub

    ' This code added by Visual Basic to correctly implement the disposable pattern.
    Public Sub Dispose() Implements IDisposable.Dispose
        ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
        Dispose(True)
        ' TODO: uncomment the following line if Finalize() is overridden above.
        ' GC.SuppressFinalize(Me)
    End Sub
#End Region
#End Region
End Class
