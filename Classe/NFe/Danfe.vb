Imports CEOSoftware.Util
Imports System.Data
Imports CEOSoftware.ERP.NFe.NFe
Imports CEOSoftware.ERP.Imprime.Base.mdlImprimeBase
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CEOSoftware.ERP.Excecao
Imports DevExpress.XtraReports.UI
Imports System.Drawing

Public Class Danfe
    Implements IDisposable

#Region "Constantes"
    Public Const CNT_CFOP_COBERTURA As String = "5929;6929"
    Public Const CNT_MSG_PIS_COFINS_MODELO3 As String = "(*) Produtos com aliquotas reduzidas a zero conforme decreto nº 6426 de 07 de abril de 2008. Art 1 inciso III. Total R$ "
    Public Const CNT_MSG_PIS_COFINS_MODELO1 As String = "(*) Venda efetuada com suspensão da Contribuição para o PIS/PASEP e da COFINS"
    Public Const CNT_RAZAO_SOCIAL_HOMOLOGACAO As String = "NF-E EMITIDA EM AMBIENTE DE HOMOLOGACAO - SEM VALOR FISCAL"
#End Region

#Region "Enum"
    Public Enum TipoAmbiente
        Producao = 1
        Homologacao = 2
    End Enum
    Public Enum ModeloDanfe
        Modelo1 = 1
        Modelo3 = 3
        Modelo4 = 4
        Modelo5 = 5
    End Enum
    Public Enum TipoEmissao
        Normal = 1
        Contingência_FS = 2
        Contingência_SCAN = 3
        Contingência_DPEC = 4
        Contingência_FS_DA = 5
    End Enum
    Public Enum TipoNota
        Indefinido = -1
        Entrada = 0
        Saida = 1
    End Enum
#End Region

#Region "Variáveis, propriedades e eventos"
    Private txObs As XRLabel = Nothing
    Private xrCodigoM5 As XRLabel = Nothing
    Private xrCodigoM4 As XRLabel = Nothing
    Private txFaturas As XRLabel = Nothing
    Private ConfiguracoesNFe As New EmpresasConfiguracaoVariavel
    Private woRptGeral As xrNovoRelatorio
    Private woNota As New DataTable

    Public Property Numero As String = ""
    Public Property CodEmpresa As Integer
    Public Property CodCredor As String
    Public Property TipoNotaFiscal As TipoNota = TipoNota.Indefinido
    Public Property GerarPDF As Boolean = False
    Public Property ucCnsDanfe As New ucConsultas
    Public Property ArquivoDANFE As String = ""

    Public ReadOnly Property Nota As DataTable
        Get
            Return woNota
        End Get
    End Property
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
    Public ReadOnly Property RptGeral As XtraReport
        Get
            Return woRptGeral
        End Get
    End Property
#End Region

#Region "Eventos"
    Event AntesPreview(ByRef AbortPreview As Boolean)
#End Region

#Region "Funções e Métodos"

    Public Sub New()

    End Sub
    Private Sub MFCarregarConfiguracoesNFe()
        ConfiguracoesNFe.Abrir()
    End Sub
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
        woSQL.CampoRetorno("CASE WHEN CnsNotaSaidaDanfe.PercDescontoComCliente * (1 + (CnsMovimentoEstoqueDanfe.PrecoUnitario/100)) > 0 then (CnsNotaSaidaDanfe.PercDescontoComCliente * (1 + (CnsMovimentoEstoqueDanfe.PrecoUnitario / 100))) else 0 END AS PrecoSemDesconto", "CnsMovimentoEstoqueDanfe.*", "*")
        woSQL.Relacionar("+CnsMovimentoEstoqueDanfe", "Numero", "+ CnsNotaSaidaDanfe", "Numero")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "Numero", Me.Numero.Trim, "in")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", Me.CodEmpresa, "=")

        Return woSQL.SQLSelecao

    End Function
    Private Function MFSQLNotaEntrada() As String

        Dim woSQL As New CEOSoftware.ADO.SQL

        woSQL.TabelaPrincipal("CnsNotaEntradaDanfe")
        woSQL.CampoRetorno("CASE WHEN CnsNotaEntradaDanfe.PercDescontoComCliente * (1 + (CnsMovimentoEstoqueDanfe.PrecoUnitario/100)) > 0 then (CnsNotaEntradaDanfe.PercDescontoComCliente * (1 + (CnsMovimentoEstoqueDanfe.PrecoUnitario / 100))) else 0 END AS PrecoSemDesconto", "CnsMovimentoEstoqueDanfe.*", "*")
        woSQL.Relacionar("+CnsMovimentoEstoqueDanfe", "Numero", "+ CnsNotaEntradaDanfe", "Numero")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "Numero", Me.Numero.Trim, "in")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", Me.CodEmpresa, "=")

        Return woSQL.SQLSelecao

    End Function
    Public Sub AbrirDANFE()
        Dim ComandoSQL As String = ""

        If Numero = "" Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Número da nota não informado.", ErroTipo.etValidacaoRegraNegocio)
        End If

        If Me.CodEmpresa = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Código da empresa não informado.", ErroTipo.etValidacaoRegraNegocio)
        End If

        If TipoNotaFiscal = TipoNota.Entrada AndAlso CodCredor.Length = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Código do credor não informado.", ErroTipo.etValidacaoRegraNegocio)
        End If

        MFCarregarConfiguracoesNFe()
        ComandoSQL = MFObterComandoSQL()
        woNota = woERP.dbADO.DataTable(ComandoSQL)

        If Nota.Rows.Count = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Nota '" & Me.Numero & "' não foi encontrada na base de dados.", ErroTipo.etProcessameto)
        End If

        MFConfigurarDados()

        RemoveHandler ucCnsDanfe.DepoisAbrirConsulta, AddressOf ucCnsDanfe_DepoisAbrirConsulta
        AddHandler ucCnsDanfe.DepoisAbrirConsulta, AddressOf ucCnsDanfe_DepoisAbrirConsulta

        ucCnsDanfe.AbrirConsulta("ImprimirDanfe", TipoLayout.tlPublico)
    End Sub
    Public Function ImprimirDANFE(Optional ByVal pbVisualizarRelatorio As Boolean = True) As Boolean

        Dim waParametros As ParametroTipo() = New ParametroTipo() {}
        Dim waParamName As String() = New String() {"pModelo", "pAmbiente", "pTipoEmissao", "pCanhotoRodape", "pDescricLinhaDupla", "pImprimirRegMapa", "pNaoImprimirColunaPeso", "pImprimirItemLinhaDupla"}
        Dim waParamControl As String() = New String() {Me.ConfiguracoesNFe.ModeloDANFE, Me.ConfiguracoesNFe.ModeloDANFE, CInt(MFVal(Nota.Rows(0)("FormaEnvio").ToString)), Me.ConfiguracoesNFe.DANFEImprimirCanhotoRodape, Me.ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla, Me.ConfiguracoesNFe.DANFEImprimirRegMAPA, Me.ConfiguracoesNFe.DANFENaoImprimirPeso, Me.ConfiguracoesNFe.DANFELinhaDupla}
        Dim waParamValor As String() = New String() {}
        Dim wsNomeArquivo As String = String.Empty

        RemoveHandler ucCnsDanfe.AntesImprimir, AddressOf MFAntesImprimir
        AddHandler ucCnsDanfe.AntesImprimir, AddressOf MFAntesImprimir

        For i = 0 To waParamName.Length - 1
            Util.AddItemArray(waParametros, New ParametroTipo)
            waParametros(i).NomeCampo = waParamName(i)
            waParametros(i).Controle = New CSText.CSTextBox
            waParametros(i).Controle.Text = waParamControl(i).ToString
            waParametros(i).NaoCompoeFiltro = True
            waParametros(i).VisivelNoFiltro = True
            Util.AddItemArray(waParamValor, waParamControl(i).ToString)
        Next

        ucCnsDanfe.Parametros = waParametros

        If woERP Is Nothing Then
            CEOSoftware.ERP.Tabelas.woERP = New CEOSoftware.ERP.Padrao()
            woERP.Localizer()
        End If

        MFFinal(woRptGeral, Nothing)

        ucCnsDanfe.PreVisualizar("DANFE", waParamName, waParamValor)

        If GerarPDF Then
            woRptGeral.CreateDocument()
            woRptGeral.ExportOptions.PrintPreview.ShowOptionsBeforeExport = False
            wsNomeArquivo = "@chaveacesso-nfe-@codempresa-@tiponota"
            wsNomeArquivo = wsNomeArquivo.Replace("@chaveacesso", Nota.Rows(0)("NFECHAVEACESSO").ToString)
            wsNomeArquivo = wsNomeArquivo.Replace("@codempresa", CodEmpresa)
            wsNomeArquivo = wsNomeArquivo.Replace("@tiponota", IIf(TipoNotaFiscal = TipoNota.Saida, "S", "E").ToString)

            woRptGeral.ExportOptions.PrintPreview.DefaultFileName = wsNomeArquivo

            wsNomeArquivo = System.IO.Path.Combine(Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString, wsNomeArquivo & ".pdf")
            Me.ArquivoDANFE = wsNomeArquivo

            If MFExisteDiretorio(Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString) AndAlso Numero.Length > 1 Then
                woRptGeral.ExportToPdf(wsNomeArquivo)
            Else
                Throw New CEOSoftware.ERP.Excecao.CEOException("Diretório " & Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString & " para gravação do DANFE não encontrado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
        End If

        Dim AbortPreview As Boolean = False

        RaiseEvent AntesPreview(AbortPreview)

        If Not AbortPreview AndAlso pbVisualizarRelatorio Then
            woRptGeral.ShowPreview()
        End If

        Return True
    End Function
    Public Sub GerarPDFDANFE()
        Dim wsNomeArquivo As String = String.Empty

        MFFinal(woRptGeral, Nothing)

        woRptGeral.CreateDocument()
        woRptGeral.ExportOptions.PrintPreview.ShowOptionsBeforeExport = False
        wsNomeArquivo = "@chaveacesso-nfe-@codempresa-@tiponota"
        wsNomeArquivo = wsNomeArquivo.Replace("@chaveacesso", Nota.Rows(0)("NFECHAVEACESSO").ToString)
        wsNomeArquivo = wsNomeArquivo.Replace("@codempresa", CodEmpresa)
        wsNomeArquivo = wsNomeArquivo.Replace("@tiponota", IIf(TipoNotaFiscal = TipoNota.Saida, "S", "E").ToString)

        woRptGeral.ExportOptions.PrintPreview.DefaultFileName = wsNomeArquivo

        wsNomeArquivo = System.IO.Path.Combine(Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString, wsNomeArquivo & ".pdf")

        If MFExisteDiretorio(Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString) AndAlso Numero.Length > 1 Then
            woRptGeral.ExportToPdf(wsNomeArquivo)
        Else
            Throw New CEOSoftware.ERP.Excecao.CEOException("Diretório " & Nota.Rows(0)("DIRETORIOARQUIVOSXML").ToString & " para gravação do DANFE não encontrado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If
    End Sub
    Public Shared Sub ImprimirDANFE(paNumero As String, piCodEmpresa As Integer, piTipoNota As Integer)
        Dim woDanfe = New Danfe
        Dim wsNomeArquivo As String = String.Empty
        woDanfe.Numero = paNumero
        woDanfe.TipoNotaFiscal = piTipoNota
        woDanfe.CodEmpresa = piCodEmpresa
        woDanfe.AbrirDANFE()
        woDanfe.GerarPDF = False 'verificar de onde recebo esse valo

        wsNomeArquivo = "@ChaveAcesso-nfe-@CodEmpresa-@TipoNota-@Numero"
        wsNomeArquivo = wsNomeArquivo.Replace("@ChaveAcesso", woDanfe.Nota.Rows(0)("NFECHAVEACESSO").ToString)
        wsNomeArquivo = wsNomeArquivo.Replace("@CodEmpresa", woDanfe.CodEmpresa)
        wsNomeArquivo = wsNomeArquivo.Replace("@TipoNota", IIf(piTipoNota = TipoNota.Saida, "S", "E").ToString)
        wsNomeArquivo = wsNomeArquivo.Replace("@Numero", woDanfe.Numero)
        woDanfe.ImprimirDANFE()
    End Sub
    Private Function MFObteraReceber(Optional Canhoto As Boolean = False, Optional Obs As Boolean = False) As String
        Dim woSQL As New CEOSoftware.ADO.SQL
        Dim woDuplicatas As DataTable = Nothing
        Dim wsVencimentos As String = ""

        woSQL.TabelaPrincipal("aReceber")
        woSQL.CampoRetorno("NUMERO", "VALOR", "DATAVENCIMENTO")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "NumeroNFOrigem", Me.Numero, "=")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", Me.CodEmpresa, "=")
        woDuplicatas = woERP.dbADO.DataTable(woSQL.SQLSelecao)

        If woDuplicatas IsNot Nothing Then
            For Each woRow As DataRow In woDuplicatas.Rows
                If Obs Then
                    wsVencimentos &= IIf(wsVencimentos = "", "Vencto.(s): ", "; ") & MFFormatarData(CDate(woRow("DATAVENCIMENTO").ToString))
                Else
                    wsVencimentos &= "Nº: " & woRow("NUMERO") & ", Venc: " & MFFormatarData(CDate(woRow("DATAVENCIMENTO").ToString)) & IIf(Not Canhoto, ", R$: " & MFVal(woRow("Valor").ToString).ToString("0.00"), "") & "; "
                End If
            Next
        End If

        Return wsVencimentos
    End Function
    Private Function MFTotalProdutoBruto(pbTotalporKg As Boolean) As Double
        Dim wdcQuantidade As Double = 0
        wdcQuantidade = IIf(pbTotalporKg, MFVal(Nota.Rows(0)("PESOLIQUIDO").ToString), MFVal(Nota.Rows(0)("QUANTIDADE").ToString))
        If pbTotalporKg Then
            wdcQuantidade = MFVal(Nota.Rows(0)("PESOLIQUIDO").ToString)
        Else
            wdcQuantidade = MFVal(Nota.Rows(0)("QUANTIDADE").ToString)
        End If
        Return MFRound(MFVal(Nota.Rows(0)("PRECOUNITARIO").ToString) * wdcQuantidade, 2, IIf(Nota.Rows(0)("TIPOARREDONDAMENTO").ToString = "A", Util.CSTipoArredondamento.Arredondar, Util.CSTipoArredondamento.Truncar))
    End Function
    Private Sub ucCnsDanfe_DepoisAbrirConsulta(sender As Object, ByRef DataTable As DataTable, NomeConsulta As String, TipoLayout As TipoLayout)
        DataTable = Nota
    End Sub
    Private Sub MFDescricaoCanhoto()
        Dim wsIdentificacaoCanhoto As New System.Text.StringBuilder
        Dim wsVencimentos As String = ""
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)
        Dim wsMsgRecebemosDe As String = "RECEBEMOS DE @RazaoSocial OS PRODUTOS CONSTANTES DA NOTA FISCAL INDICADA AO LADO"


        If ConfiguracoesNFe.DANFEImprimirIdentificacaoCanhoto Then
            If Nota.Rows(0)("TipoAmbiente") = Imprime.Danfe.TipoAmbiente.Homologacao Then
                wsIdentificacaoCanhoto.Append(CNT_RAZAO_SOCIAL_HOMOLOGACAO)
            Else
	            If TipoNotaFiscal = TipoNota.Saida Then
	                wsIdentificacaoCanhoto.Append(" (" & Nota.Rows(0)("NOMECLIENTE").ToString & ")")
	                wsIdentificacaoCanhoto.Append(" - " & Nota.Rows(0)("CODCLIENTE").ToString & "")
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

        If MFAt(Danfe.CNT_CFOP_COBERTURA, Microsoft.VisualBasic.Left(Nota.Rows(0)("CODFISCAL").ToString, 4)) >= 0 AndAlso wsNumReferencia <> "" Then
            Dim wsCFOPCobertura As String = ""

            If Replace(Nota.Rows(0)("NUMREFERENCIA").ToString(), Nota.Rows(0)("Serie").ToString(), "").Trim <> "" Then
                wsCFOPCobertura = IIf(wsCFOPCobertura <> "", vbCrLf, "") & "COO: " & Replace(Nota.Rows(0)("NUMREFERENCIA").ToString(), Nota.Rows(0)("Serie").ToString(), "")
            End If
            If Nota.Rows(0)("MODELONOTA").ToString().Trim <> "" Then
                wsCFOPCobertura &= IIf(wsCFOPCobertura <> "", vbCrLf, "") & "Marca: " & Nota.Rows(0)("MODELONOTA").ToString()
            End If
            If Nota.Rows(0)("ECFModelo").ToString().Trim <> "" Then
                wsCFOPCobertura &= IIf(wsCFOPCobertura <> "", vbCrLf, "") & "Modelo: " & Nota.Rows(0)("ECFModelo").ToString()
            End If
            If Nota.Rows(0)("ECFNUMEROEQUIPAMENTO").ToString.Trim <> "" Then
                wsCFOPCobertura &= IIf(wsCFOPCobertura <> "", vbCrLf, "") & "Nº de Fabricação: " & Nota.Rows(0)("ECFNUMEROEQUIPAMENTO").ToString
            End If

            wsObs.AppendLine(wsCFOPCobertura)

            If Not MFEmpty(Nota.Rows(0)("NUMEROMD5PDVEMPRESA").ToString) Then
                wsObs.AppendLine("MD5: " & Nota.Rows(0)("NUMEROMD5PDVEMPRESA").ToString & " \ ")
            End If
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
            End If
        End If

        If CBool(Nota.Rows(0)("CONTRIBUINTEIPISNEMPRESA").ToString) AndAlso MFVal(Nota.Rows(0)("VALOR_IPI").ToString) > 0 Then
            wsObs.AppendLine("Valor do IPI: " & MFFormatarMoeda(MFVal(Nota.Rows(0)("VALOR_IPI").ToString), 2 & "" & vbCrLf))
        End If

        wsObs.Append(IIf(Nota.Rows(0)("NUMPEDIDO").ToString.Trim <> "", "Pedido: " & Nota.Rows(0)("NUMPEDIDO").ToString & vbCrLf, "").ToString)
        wsObs.Append(IIf(MFVal(Nota.Rows(0)("CODCARGA").ToString) > 0, "Carga: " & Nota.Rows(0)("CODCARGA").ToString & vbCrLf, "").ToString)
        wsObs.Append(IIf(Nota.Rows(0)("CODVENDEDOR").ToString.Trim <> "", "Vendedor: " & Nota.Rows(0)("CODVENDEDOR").ToString & vbCrLf, "").ToString)
        wsObs.Append(IIf(Nota.Rows(0)("CODREGIAOCLIENTE").ToString.Trim <> "", "Região: " & Nota.Rows(0)("CODREGIAOCLIENTE").ToString & vbCrLf, "").ToString)

        If Nota.Rows(0)("STUFNAODESTACARDANFE").ToString.Contains(Nota.Rows(0)("ESTADO").ToString) AndAlso MFVal(Nota.Rows(0)("BASE_SUBSTITUICAO").ToString) <> 0 AndAlso Nota.Rows(0)("Valor_Substituicao").ToString.Trim <> "" AndAlso Not CBool(Nota.Rows(0)("NaoSomarSubstTotalNF").ToString) Then
            wsObs.Append(vbCrLf)
            wsObs.Append("Base de Cálculo ICMS ST: R$ " & MFFormatarMoeda(MFVal(Nota.Rows(0)("BASE_SUBSTITUICAO").ToString), 2) & vbCrLf)
            wsObs.Append("Valor ICMS ST: R$ " & MFFormatarMoeda(MFVal(Nota.Rows(0)("VALOR_SUBSTITUICAO").ToString), 2) & vbCrLf)
        End If

        If Not CBool(Nota.Rows(0)("NFCOMPLEMENTARSN").ToString) AndAlso Nota.Rows(0)("CODENDERECO").ToString <> "0" AndAlso Nota.Rows(0)("CODIGOCLIENDADICIONAIS").ToString <> "" Then
            wsObs.Append(vbCrLf)
            wsObs.Append("Entrega: ")
            wsObs.Append(Nota.Rows(0)("ENDERECOCLIENDADICIONAIS").ToString & ", " & Nota.Rows(0)("NUMEROCLIENDADICIONAIS").ToString & ", " & Nota.Rows(0)("BAIRROCLIENDADICIONAIS").ToString & " - " & Nota.Rows(0)("CIDADECLIENDADICIONAIS").ToString & "/" & Nota.Rows(0)("EstadoCliEndAdicionais").ToString)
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
            If Nota.Rows(0)("CODENDERECO").ToString <> "0" AndAlso Nota.Rows(0)("CODIGOCLIENDADICIONAIS").ToString <> "" Then
                wsObs.AppendLine("Referência: " & Nota.Rows(0)("PONTOREFERENCIACLIENTE").ToString)
            ElseIf Not MFEmpty(Nota.Rows(0)("PONTOREFERENCIACLIENTE").ToString) Then
                wsObs.AppendLine("Referência: " & Nota.Rows(0)("PONTOREFERENCIACLIENTE").ToString)
            End If
        End If

        If ConfiguracaoVariavel.LerConfiguracao("ICImprimirCondicaoPagamento", False) Then
            wsObs.Append("Cond. Pagto: " & Nota.Rows(0)("NOMECONDICAO").ToString & vbCrLf)
        End If

        wsVencimentos = MFObteraReceber(Obs:=True)
        If Not MFEmpty(wsVencimentos) Then
            wsObs.Append(wsVencimentos & vbCrLf)
        End If

        If ConfiguracaoVariavel.LerConfiguracao("ICImprimirOrcamento", False) AndAlso Not MFEmpty(Orcamentos()) Then
            wsObs.Append("Orçamento(s): " & Orcamentos() & vbCrLf)
        End If

        If ConfiguracaoVariavel.LerConfiguracao("ICImprimirComprador", False) Then
            If Not MFEmpty(Nota.Rows(0)("COMPRADOR").ToString) Then
                wsObs.AppendLine("Comprador: " & Nota.Rows(0)("COMPRADOR").ToString & "" & vbCrLf)
            End If
        End If

        If ConfiguracoesNFe.DANFEImprimirNomeFantasia AndAlso Nota.Rows(0)("TIPOPESSOACLIENTE").ToString = "J" Then
            If TipoNotaFiscal = TipoNota.Entrada Then
                wsObs.AppendLine("Nome Credor: " & Nota.Rows(0)("NOMECREDOR").ToString & "" & vbCrLf)
            Else
                wsObs.AppendLine("Nome Cliente: " & Nota.Rows(0)("NOMECLIENTE").ToString & "" & vbCrLf)
            End If
        End If

        If MFVal(Nota.Rows(0)("AliqICMReceitaAnualEmpresa").ToString) > 0 Then
            Dim wbPossuiInscEstatual As Boolean = False
            Dim wdlValorProdsMsgCredito As Double
            If Not MFEmpty(Nota.Rows(0)("CODCLIENTE").ToString) AndAlso Nota.Rows(0)("TIPOPESSOACLIENTE").ToString = "J" AndAlso Nota.Rows(0)("INSCRICAO_RGCLIENTE").ToString <> "" AndAlso Not Nota.Rows(0)("INSCRICAO_RGCLIENTE").ToString.Contains("ISEN") Then
                wbPossuiInscEstatual = True
            End If
            If Nota.Rows(0)("SITUACAOTRIBUTARIA").ToString = "0" AndAlso Nota.Rows(0)("TIPOORIGEM").ToString = "S" Then

                If Nota.Rows(0)("CALCULATOTALPORPESOSN") Then
                    wdlValorProdsMsgCredito = MFRound((MFVal(Nota.Rows(0)("PESOLIQUIDO").ToString) * MFVal(Nota.Rows(0)("PRECOUNITARIO").ToString)) - ((MFVal(Nota.Rows(0)("PESOLIQUIDO").ToString) * MFVal(Nota.Rows(0)("PRECOUNITARIO").ToString) * MFVal(Nota.Rows(0)("PERCENTUALDESCONTO").ToString) / 100)), 2)
                Else
                    wdlValorProdsMsgCredito = MFRound((MFVal(Nota.Rows(0)("QUANTIDADE").ToString) * MFVal(Nota.Rows(0)("PRECOUNITARIO").ToString)) - ((MFVal(Nota.Rows(0)("QUANTIDADE").ToString) * MFVal(Nota.Rows(0)("PRECOUNITARIO").ToString) * MFVal(Nota.Rows(0)("PERCENTUALDESCONTO").ToString) / 100)), 2)
                End If

            End If
            Dim wdlCredICMSSN As Double = (MFVal(Nota.Rows(0)("ALIQICMRECEITAANUALEMPRESA").ToString) / 100) * wdlValorProdsMsgCredito
            wsObs.AppendLine("Permite o aproveitamento do crédito de ICM no valor de R$ " & MFFormatarMoeda(wdlCredICMSSN, 2) & "; correspondente a alíquota de " & MFFormatarMoeda(MFVal(Nota.Rows(0)("ALIQICMRECEITAANUALEMPRESA").ToString), 2) & "%, nos termos do Art. 23 da LC 123")
        End If

        If Nota.Rows(0)("OBSERVACAONF").ToString.Trim <> "" Then
            wsObs.AppendLine(vbCrLf & Nota.Rows(0)("OBSERVACAONF").ToString.Replace(Chr(13), " ").Replace(Chr(10), " "))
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

        For i = 0 To Nota.Rows.Count - 1
            Nota.Rows(i)("OBSERVACAONF") = wsObs.ToString
        Next

        MFFormatarObs()
    End Sub
    Public Function ObterXrControleTabela(poTabela As DevExpress.XtraReports.UI.XRTable, pTag As String) As DevExpress.XtraReports.UI.XRTableCell
        For Each woRow As DevExpress.XtraReports.UI.XRTableRow In poTabela
            For Each woCel As DevExpress.XtraReports.UI.XRTableCell In woRow
                If woCel.Tag.ToString.Trim.ToUpper = pTag.ToUpper Then
                    Return woCel
                End If
            Next
        Next
        Return Nothing
    End Function
    Private Sub AjustarLinhaDupla(pImpItemLinhaDupla As Boolean)
        If Not pImpItemLinhaDupla Then
            woRptGeral.Report.FindControl("tbLinhaExtra", True).Visible = False
            woRptGeral.Report.FindControl("tbLinhaExtra", True).Location = New Point(3.96, 0)
            woRptGeral.Report.FindControl("Detail", True).Height = 13.54166
        Else
            woRptGeral.Report.FindControl("tbLinhaExtra", True).Visible = True
            woRptGeral.Report.FindControl("tbLinhaExtra", True).Location = New Point(3.96, 13.54)
            woRptGeral.Report.FindControl("Detail", True).Height = 27.08333
        End If
    End Sub
    Private Sub MFPreencherItensModelo4()
        If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
            woRptGeral.Report.FindControl("pnCanhotoCabecalho", True).Visible = False
            woRptGeral.Report.FindControl("pnCabecalho", True).Location = New Point(0, 0)
            woRptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(0, 303.19)
            woRptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(1.89, 525.88)
            woRptGeral.Report.FindControl("tbModelo4", True).Location = New Point(3.96, 540.88)
            woRptGeral.Report.FindControl("tbModelo5", True).Location = New Point(3.96, 540.88)
            woRptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(3.96, 0)
            woRptGeral.Report.FindControl("tbModelo5", True).Visible = False
            woRptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            woRptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
        Else
            woRptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = False
            woRptGeral.Report.FindControl("pnCanhotoRodape", True).Location = New Point(0, 0)
            woRptGeral.Report.FindControl(" bottMargem", True).Height = 189.916687
            woRptGeral.Report.FindControl("Pagefooter", True).Height = 14
            woRptGeral.Report.FindControl("tbModelo4", True).Location = New Point(3.96, 623.99)
            woRptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(3.96, 0)
            woRptGeral.Report.FindControl("tbModelo5", True).Visible = False
            woRptGeral.Report.FindControl("tbModelo5Itens", True).Visible = False
            woRptGeral.Report.FindControl("GroupPage", True).Height = 638.49
        End If

        AjustarLinhaDupla(ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla)

        If ConfiguracoesNFe.DANFELinhaDupla Then
            DirectCast(woRptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = True
            DirectCast(woRptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).WordWrap = True
        Else
            DirectCast(woRptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).Multiline = False
            DirectCast(woRptGeral.Report.FindControl("txNomeOficial2", True), XRLabel).WordWrap = False
        End If

        If ConfiguracoesNFe.DANFENaoImprimirPeso Then
            woRptGeral.Report.FindControl("tcPesoM4", True).Width = 0.0
            woRptGeral.Report.FindControl("xrPesoM4", True).Width = 0.0
        End If
    End Sub
    Private Sub MFPreencherItensModelo5()
        If ConfiguracoesNFe.DANFEImprimirCanhotoRodape Then
            woRptGeral.Report.FindControl("pnCanhotoCabecalho", True).Visible = False
            woRptGeral.Report.FindControl("pnCabecalho", True).Location = New Point(0, 0)
            woRptGeral.Report.FindControl("lbDadosProdutos", True).Location = New Point(1.89, 525.88)
            woRptGeral.Report.FindControl("pnFaturaDuplicata", True).Location = New Point(3.96, 303.19)
            woRptGeral.Report.FindControl("tbModelo4", True).Location = New Point(3.96, 540.88)
            woRptGeral.Report.FindControl("tbModelo5", True).Location = New Point(3.96, 540.88)
            woRptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(3.96, 0)
            woRptGeral.Report.FindControl("tbModelo4", True).Visible = False
            woRptGeral.Report.FindControl("tbModelo4Itens", True).Visible = False
            woRptGeral.Report.FindControl("GroupPage", True).Height = 555.7345
        Else
            woRptGeral.Report.FindControl("pnCanhotoRodape", True).Visible = False
            woRptGeral.Report.FindControl("pnCanhotoRodape", True).Location = New Point(0, 0)
            woRptGeral.Report.FindControl("Pagefooter", True).Height = 14
            woRptGeral.Report.FindControl("bottMargem", True).Height = 189.916687

            woRptGeral.Report.FindControl("tbModelo4", True).Location = New Point(3.22, 623.99)
            woRptGeral.Report.FindControl("tbModelo4Itens", True).Location = New Point(0.57, 0)
            woRptGeral.Report.FindControl("tbModelo4", True).Visible = False
            woRptGeral.Report.FindControl("tbModelo4Itens", True).Visible = False
            woRptGeral.Report.FindControl("GroupPage", True).Height = 638.49
        End If

        AjustarLinhaDupla(ConfiguracoesNFe.DANFEImprimirDescricaoLinhaDupla)

        If ConfiguracoesNFe.DANFELinhaDupla Then
            DirectCast(woRptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).Multiline = True
            DirectCast(woRptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).WordWrap = True
        Else
            DirectCast(woRptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).Multiline = False
            DirectCast(woRptGeral.Report.FindControl("txNomeOficial1", True), XRLabel).WordWrap = False
        End If

        If ConfiguracoesNFe.DANFENaoImprimirPeso Then
            woRptGeral.Report.FindControl("tcPesoM4", True).Width = 0.0
            woRptGeral.Report.FindControl("xrPesoM4", True).Width = 0.0
        End If
    End Sub
    Private Sub MFConfiguraModelo()
        If ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo1 OrElse ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo3 OrElse ConfiguracoesNFe.ModeloDANFE = ModeloDanfe.Modelo4 Then
            MFPreencherItensModelo4()
        Else
            MFPreencherItensModelo5()
        End If
    End Sub
    Private Sub MFAntesImprimir(sender As Object, ByRef AbortAction As Boolean)
        AbortAction = True
        woRptGeral = sender

        If txObs Is Nothing Then
            txObs = woRptGeral.FindControl("txObsPrint", True)
            xrCodigoM5 = woRptGeral.FindControl("xrCodigoM5", True)
            xrCodigoM4 = woRptGeral.FindControl("xrCodigoM4", True)
            txFaturas = woRptGeral.FindControl("txFaturas", True)

            RemoveHandler txObs.BeforePrint, AddressOf MFBeforePrintObs
            AddHandler txObs.BeforePrint, AddressOf MFBeforePrintObs

            RemoveHandler txFaturas.BeforePrint, AddressOf MFBeforePrinttxFaturas
            AddHandler txFaturas.BeforePrint, AddressOf MFBeforePrinttxFaturas

            RemoveHandler xrCodigoM5.BeforePrint, AddressOf MFControlePagina
            AddHandler xrCodigoM5.BeforePrint, AddressOf MFControlePagina
            RemoveHandler xrCodigoM4.BeforePrint, AddressOf MFControlePagina
            AddHandler xrCodigoM4.BeforePrint, AddressOf MFControlePagina

            MFConfiguraModelo()

            ''Quando desenvolvido no widows8 a linha abaixo não executa quando depurando o sistema
            If IO.File.Exists(Nota.Rows(0)("NomeLogotipoDANFE")) Then
                DirectCast(woRptGeral.Report.FindControl("pbLogoDanfe", True), XRPictureBox).Image = System.Drawing.Image.FromFile(Nota.Rows(0)("NomeLogotipoDANFE"))
            End If
        End If

        woRptGeral.CreateDocument()
    End Sub
    Public Function Orcamentos() As String
        Dim wsOrcamentos As String = ""

        For Each woRow As DataRow In Nota.Rows
            If woRow("NumOrcamento").ToString.Trim <> "" AndAlso Not wsOrcamentos.Contains(woRow("NumOrcamento").ToString.Trim) Then
                If Not MFEmpty(wsOrcamentos) Then
                    wsOrcamentos += "; "
                End If
                wsOrcamentos += woRow("NumOrcamento").ToString.Trim
            End If
        Next

        Return wsOrcamentos
    End Function
    Private Sub MFAjustarDados()
        For i = 0 To Nota.Rows.Count - 1
            Dim wsDescricao As String = Nota.Rows(i)("NOMEOFICIAL").ToString
            Dim wdlPercDesc As Decimal = MFVal(Nota.Rows(i)("ValorDesconto").ToString)

            If ConfiguracoesNFe.DANFEMsgPISCOFINS Then
                If Nota.Rows(i)("CodFiscalPIS") = "07" OrElse Nota.Rows(i)("CodFiscalPIS") = "09" Then
                    wsDescricao = "(*) " & wsDescricao
                End If
            End If

            If CBool(ConfiguracaoVariavel.LerConfiguracao("ICImprimirDescontoDescricItem", False)) AndAlso MFVal(wdlPercDesc) > 0 Then
                wsDescricao &= " - " & MFFormatarMoeda(wdlPercDesc, 2) & "%"
            End If

            Nota.Rows(i)("NomeOficial") = wsDescricao & IIf(ConfiguracoesNFe.DANFELinhaDupla, vbCrLf, "")

            Nota.Rows(i)("CNPJEmpresa") = MFFormatarCPFCNPJ(Nota.Rows(i)("CNPJEmpresa").ToString)
            Nota.Rows(i)("CGC_CPF") = MFFormatarCPFCNPJ(Nota.Rows(i)("CGC_CPF").ToString)
            Nota.Rows(i)("Numero") = CInt(MFVal(Nota.Rows(i)("Numero").ToString.Replace(Nota.Rows(i)("Serie").ToString, "")))
            Nota.Rows(i)("EnderecoCliente") = Nota.Rows(i)("EnderecoCliente").ToString & ", " + Nota.Rows(i)("NumeroEndCliente").ToString & ", " & Nota.Rows(i)("ComplementoCliente").ToString
            Nota.Rows(i)("TotalProduto") = MFTotalProdutoBruto(Nota.Rows(i)("CalculaTotalPorPesoSN"))
            If Nota.Rows(i)("TipoAmbiente") = TipoAmbiente.Homologacao Then
                Nota.Rows(i)("NomeRazao") = "NF-E EMITIDA EM AMBIENTE DE HOMOLOGACAO - SEM VALORFISCAL"
            End If
        Next
    End Sub
    Private Sub MFFormatarObs()
        Dim wsTexto As String() = Split(Nota.Rows(0)("OBSERVACAONF"), System.Environment.NewLine)
        Dim wsTextoFinal As String() = New String() {}
        Dim wsResultado As String = ""
        Dim wiPaginas As Integer = 0

        ''Criando todas as linhas no array
        For i As Integer = 0 To wsTexto.Length - 1
            Dim waLinha As String() = PixelEmTamanhoString(wsTexto(i), New System.Drawing.Font("Times New Roman", 8, Drawing.FontStyle.Regular), 427)

            For j As Integer = 0 To waLinha.Length - 1
                Util.AddItemArray(wsTextoFinal, waLinha(j))
            Next
        Next

        If wsTextoFinal.Length / 6 > Math.Truncate(wsTextoFinal.Length / 6) Then
            wiPaginas = Math.Truncate(wsTextoFinal.Length / 6) + 1
        Else
            wiPaginas = Math.Truncate(wsTextoFinal.Length / 6)
        End If

        Dim y As Integer = 0
        For i As Integer = 1 To wiPaginas - 1
            ''atenção a sequencia @QUEBRARPAGINA é flag para separar a página
            AddItemArrayPos(wsTextoFinal, i * 6 + y, ">> Continua@QUEBRARPAGINA")
            y += 1
        Next

        ''Após a criação da nova string com as quebras de página incluir novo valor para Obs
        For i As Integer = 0 To wsTextoFinal.Length - 1
            wsResultado &= IIf(wsResultado <> "", System.Environment.NewLine, "") & wsTextoFinal(i)
        Next

        For i = 0 To Nota.Rows.Count - 1
            Nota.Rows(i)("OBSERVACAONF") = wsResultado
        Next
    End Sub
    Private Sub MFControlePagina(sender As Object, e As Drawing.Printing.PrintEventArgs)
        Dim wsValor As String = sender.Text

        If wsValor = "@Pagina" Then
            Dim Paginas As Integer = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA").Length - (woRptGeral.Pages.Count + 1)
            Dim Table As DataTable = woRptGeral.DataSource

            DirectCast(woRptGeral.FindControl("tbModelo5Itens", True), DevExpress.XtraReports.UI.XRTable).Borders = DevExpress.XtraPrinting.BorderSide.None
            DirectCast(woRptGeral.FindControl("tbModelo5Itens", True), DevExpress.XtraReports.UI.XRTable).BorderWidth = 0
            DirectCast(woRptGeral.FindControl("tbModelo4Itens", True), DevExpress.XtraReports.UI.XRTable).Borders = DevExpress.XtraPrinting.BorderSide.None
            DirectCast(woRptGeral.FindControl("tbModelo4Itens", True), DevExpress.XtraReports.UI.XRTable).BorderWidth = 0
            DirectCast(woRptGeral.FindControl("tbLinhaExtra", True), DevExpress.XtraReports.UI.XRTable).Borders = DevExpress.XtraPrinting.BorderSide.None
            DirectCast(woRptGeral.FindControl("tbLinhaExtra", True), DevExpress.XtraReports.UI.XRTable).BorderWidth = 0

            woRptGeral.FindControl("txLinhaExtra", True).Borders = DevExpress.XtraPrinting.BorderSide.None

            woRptGeral.FindControl("xrCodigoM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrCodigoM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("txNomeOficial1", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("txNomeOficial2", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrNCM_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrNCMM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrCST_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrCSTM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xr_CFOP_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrCFOPM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrUnidadeM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrUnidadeM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrQuantidadeM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrQuantidadeM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrPesoM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrPesoM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrValorUnitarioM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrValorUnitarioM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrPrecoSemDescontoM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrValorTotalM4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrValorTotalM5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrBC_ICMS_M4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrBC_ICMS_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrV_ICMS_M4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrValorICMS_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("XrTableCell30", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xr_ValorIPI_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrPercICMS_M4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrPercICMS_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrPercIPI_M4", True).Borders = DevExpress.XtraPrinting.BorderSide.None
            woRptGeral.FindControl("xrPercIPI_M5", True).Borders = DevExpress.XtraPrinting.BorderSide.None

            sender.Text = ""

            If Paginas > 0 Then
                For i As Integer = 0 To Paginas
                    Table.Rows.RemoveAt(Table.Rows.Count - 1)
                Next
                woRptGeral.Detail.PageBreak = PageBreak.BeforeBand
            Else
                Paginas = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA").Length - 1
                For i As Integer = 0 To Paginas
                    Table.Rows.RemoveAt(Table.Rows.Count - 1)
                Next
            End If
        End If
    End Sub
    Private Sub MFBeforePrintObs(sender As Object, e As Drawing.Printing.PrintEventArgs)
        If woRptGeral.Pages.Count < Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA").Length Then
            Dim wsObs As String = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA")(DirectCast(sender.Report, xrNovoRelatorio).Pages.Count)
            If Asc(wsObs.Substring(1, 1)) = 10 Then
                wsObs = Right(wsObs, wsObs.Length - 2)
            End If
            txObs.Text = wsObs
        Else
            txObs.Text = ""
        End If
    End Sub
    Private Sub ObterDataSource(NewObs As String, Pagina As Integer)
        Dim waValues As Object() = New Object() {}

        For i As Integer = 0 To Nota.Columns.Count - 1
            AddItemArray(waValues, Nota.Rows(0)(i))
        Next

        Dim row As DataRow = Nota.Rows.Add(waValues)
        row("NomeOficial") = DBNull.Value
        row("CodProduto") = "@Pagina"
        row("CodNCM") = DBNull.Value
        row("SituacaoTributaria") = DBNull.Value
        row("CodFiscal") = DBNull.Value
        row("Unidade") = DBNull.Value
        row("Quantidade") = DBNull.Value
        row("PesoLiquido") = DBNull.Value
        row("PrecoUnitario") = DBNull.Value
        row("PrecoSemDesconto") = DBNull.Value
        row("TotalProduto") = DBNull.Value
        row("Base_ICM") = DBNull.Value
        row("Valor_ICM") = DBNull.Value
        row("Valor_IPI") = DBNull.Value
        row("Aliquota_ICM") = DBNull.Value
        row("Aliquota_IPI") = DBNull.Value

    End Sub
    Private Sub MFFinal(sender As Object, e As EventArgs)
        Dim Paginas As Integer = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA").Length

        For i As Integer = 0 To Paginas - 1
            Dim wsObs As String = Split(Nota.Rows(0)("OBSERVACAONF"), "@QUEBRARPAGINA")(i)
            If Asc(wsObs.Substring(1, 1)) = 10 Then
                wsObs = Right(wsObs, wsObs.Length - 2)
            End If
            ObterDataSource(wsObs, i)
        Next
    End Sub
    Private Sub MFConfigurarDados()
        MFMontarObservacao()
        MFAjustarDados()
        MFDescricaoCanhoto()
        MFTotalProdutoBruto(CBool(IIf(Nota.Rows(0)("CALCULATOTALPORPESOSN").ToString = "", False, Nota.Rows(0)("CALCULATOTALPORPESOSN").ToString)))
    End Sub
    Public Function CreateNewReport() As xrNovoRelatorio
        Return ucCnsDanfe.MontaConsulta.ObterRelatorio(Nota, "Danfe", "")
    End Function
    Private Sub MFBeforePrinttxFaturas(sender As Object, e As Drawing.Printing.PrintEventArgs)
        If sender.Text = "" Then
            sender.Text = MFObteraReceber()
        End If
    End Sub
#End Region

#Region "IDisposable Support"
    Private disposedValue As Boolean ' To detect redundant calls

    ' IDisposable
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ConfiguracoesNFe.Dispose()
                woNota.Dispose()
                ucCnsDanfe.Dispose()
            End If

            ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
            ' TODO: set large fields to null.
        End If
        Me.disposedValue = True
    End Sub

    ' TODO: override Finalize() only if Dispose(ByVal disposing As Boolean) above has code to free unmanaged resources.
    'Protected Overrides Sub Finalize()
    '    ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
    '    Dispose(False)
    '    MyBase.Finalize()
    'End Sub

    ' This code added by Visual Basic to correctly implement the disposable pattern.
    Public Sub Dispose() Implements IDisposable.Dispose
        ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

End Class