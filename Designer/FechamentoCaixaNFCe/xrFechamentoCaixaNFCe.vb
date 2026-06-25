Imports System.Data
Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Security.Permissions

Public Class xrFechamentoCaixaNFCe
    Private dtTabelaAberturaCaixa As New DataTable
    Private dtTabelaFormaPagamentoAbertura As New DataTable
    Private dtTabelaNotasEmitidas As New DataTable
    Private dtTabelaNotasCanceladas As New DataTable
    Private dtTabelaNotasOFFLINE As New DataTable
    Private dtTabelaNotasNaoTransmitidas As New DataTable
    Private dtTabelaOperacoesNaoFiscais As New DataTable
    Private dtTabelaFormaPagamento As New DataTable

    Private woFechamentoNotaEmitidas As New xrFechamentoCaixaNFCeNotasEmitidas
    Private woFechamentoCaixaNFCeFormasPagamentosAbertura As New xrFechamentoCaixaNFCeFormasPagamentosAbertura
    Private woFechamentoNotaCanceldas As New xrFechamentoCaixaNFCeNotasCanceladas
    Private woFechamentoNotaEmitidasOFFLINE As New xrFechamentoCaixaNFCeNotasOFFLINE
    Private woFechamentoNotasNaoTransmitidas As New xrFechamentoCaixaNFCeNotasNaoTransmitidas
    Private woFechamentoCaixaNFCeOperacoesNaoFiscais As New xrFechamentoCaixaNFCeOperacoesNaoFiscais
    Private woFechamentoFormasPagamentos As New xrFechamentoCaixaNFCeFormasPagamentos

    Public Sub Imprimir(ByVal pCodEmpresa As String, ByVal pPDVControle As String, ByVal pSerie As String, ByVal pCodConta As String, ByVal pDataHoraAbertura As String, ByVal pDataHoraFechamento As String, Optional ByVal pExibirReport As Boolean = True, Optional ByVal pNomeImpressora As String = "", Optional pEnviarEmail As Boolean = False)
        Dim woSQLBuilder As New System.Text.StringBuilder
        Dim wbInformouValoresFechamento As Boolean = False

        '''''''Reports pricipal dados da abertura e fechamento de caixa
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("PDVCaixa.PDVControle, ")
        woSQLBuilder.AppendLine("PDVCaixa.Serie, ")
        woSQLBuilder.AppendLine("'' as Numero, ")
        woSQLBuilder.AppendLine("(PDVCaixa.DataAbertura + PDVCaixa.HoraAbertura) as DataHoraAbertura, ")
        woSQLBuilder.AppendLine("(PDVCaixa.DataFechamento + PDVCaixa.HoraFechamento) as DataHoraFechamento, ")
        woSQLBuilder.AppendLine("ISNULL(PDVCaixaFormaPagamento.CodFormaPagamento, (SELECT ")
        woSQLBuilder.AppendLine("	CodFormaPagamento ")
        woSQLBuilder.AppendLine("FROM FormaPagamento ")
        woSQLBuilder.AppendLine("WHERE NomeFormaPagamento = 'Dinheiro') ")
        woSQLBuilder.AppendLine(") AS CodFormaPagamento, ")
        woSQLBuilder.AppendLine("ISNULL(FormaPagamento.NomeFormaPagamento, 'Dinheiro') AS NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("ISNULL(PDVCaixaFormaPagamento.ValorAbertura, 0) AS ValorEntrada, ")
        woSQLBuilder.AppendLine("ISNULL(PDVCaixaFormaPagamento.ValorFechamento, 0) AS ValorSaida, ")
        woSQLBuilder.AppendLine("ISNULL(PDVCaixa.SaldoAbertura, 0) AS ValorTotal, ")
        woSQLBuilder.AppendLine("Empresas.CodEmpresa, ")
        woSQLBuilder.AppendLine("Empresas.RazaoSocial, ")
        woSQLBuilder.AppendLine("Empresas.CNPJ, ")
        woSQLBuilder.AppendLine("Empresas.InscricaoEstadual, ")
        woSQLBuilder.AppendLine("Empresas.InscricaoMunicipal, ")
        woSQLBuilder.AppendLine("Empresas.Estado, ")
        woSQLBuilder.AppendLine("Empresas.Cidade, ")
        woSQLBuilder.AppendLine("Empresas.Bairro, ")
        woSQLBuilder.AppendLine("Empresas.Cep, ")
        woSQLBuilder.AppendLine("Empresas.Endereco, ")
        woSQLBuilder.AppendLine("Empresas.NumeroEnd, ")
        woSQLBuilder.AppendLine("SerieNotaFiscal.NumeroCaixaNFCe")
        woSQLBuilder.AppendLine("FROM FormaPagamento with (nolock)  ")
        woSQLBuilder.AppendLine("RIGHT JOIN PDVCaixaFormaPagamento with (nolock) ON PDVCaixaFormaPagamento.CodFormaPagamento = FormaPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("RIGHT JOIN PDVCaixa with (nolock) ON PDVCaixaFormaPagamento.PDVControle = PDVCaixa.PDVControle  ")
        woSQLBuilder.AppendLine("					AND PDVCaixaFormaPagamento.Serie = PDVCaixa.Serie  ")
        woSQLBuilder.AppendLine("					AND PDVCaixaFormaPagamento.CodEmpresa = PDVCaixa.CodEmpresa ")
        woSQLBuilder.AppendLine("RIGHT JOIN Empresas with (nolock) ON Empresas.CodEmpresa =  PDVCaixa.CodEmpresa  ")
        woSQLBuilder.AppendLine("INNER JOIN SerieNotaFiscal with (nolock) ON SerieNotaFiscal.Serie = PDVCaixa.Serie ")
        woSQLBuilder.AppendLine("                           AND SerieNotaFiscal.CodEmpresa=PDVCaixa.CodEmpresa ")
        woSQLBuilder.AppendLine("WHERE PDVCaixa.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND PDVCaixa.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND PDVCaixa.Serie = '" & pSerie & "' ")
        woSQLBuilder.AppendLine("AND PDVCaixa.DataAbertura BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")

        dtTabelaAberturaCaixa = woERP.dbADO.DataTable(woSQLBuilder.ToString)

        ''Preenche os campos do relatório
        lbRazaoSocial.Text = dtTabelaAberturaCaixa.Rows(0).Item("RazaoSocial")
        lbCNPJEmpresa.Text = "CNPJ: " & dtTabelaAberturaCaixa.Rows(0).Item("CNPJ")
        lbInscricaoEstadialEmpresa.Text = "Inscrição Estadual: " & dtTabelaAberturaCaixa.Rows(0).Item("InscricaoEstadual")
        lbEnderecoCompleto.Text = dtTabelaAberturaCaixa.Rows(0).Item("Endereco") & " - " & dtTabelaAberturaCaixa.Rows(0).Item("NumeroEnd") & " - " & dtTabelaAberturaCaixa.Rows(0).Item("Bairro") & " - " & dtTabelaAberturaCaixa.Rows(0).Item("Cep") & " - " & dtTabelaAberturaCaixa.Rows(0).Item("Cidade") & " - " & dtTabelaAberturaCaixa.Rows(0).Item("Estado")

        lbDataAbertura.Text = FormatDateTime(dtTabelaAberturaCaixa.Rows(0).Item("DataHoraAbertura"), DateFormat.LongDate)
        lbNumeroControleCaixa.Text = dtTabelaAberturaCaixa.Rows(0).Item("PDVControle")
        lbNumeroCaixa.Text = dtTabelaAberturaCaixa.Rows(0).Item("NumeroCaixaNFCe")
        lbSerie.Text = dtTabelaAberturaCaixa.Rows(0).Item("Serie")

        lbDataFechamento.Text = FormatDateTime(dtTabelaAberturaCaixa.Rows(0).Item("DataHoraFechamento"), DateFormat.LongDate)

        lbNomeUsuarioCaixa.Text = woERP.Configuracao.Usuario.Nome
        '''''''Reports pricipal dados da abertura e fechamento de caixa

        '''''''Formas de pagamento da abertura
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("ISNULL(PDVCaixaFormaPagamento.CodFormaPagamento, (SELECT ")
        woSQLBuilder.AppendLine("CodFormaPagamento ")
        woSQLBuilder.AppendLine("FROM FormaPagamento ")
        woSQLBuilder.AppendLine("WHERE NomeFormaPagamento = 'Dinheiro') ")
        woSQLBuilder.AppendLine(") AS CodFormaPagamento, ")
        woSQLBuilder.AppendLine("ISNULL(FormaPagamento.NomeFormaPagamento, 'Dinheiro') AS NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("ISNULL(PDVCaixaFormaPagamento.ValorAbertura, 0) AS ValorEntrada, ")
        woSQLBuilder.AppendLine(" 0 AS ValorSaida ")
        woSQLBuilder.AppendLine("FROM FormaPagamento with (nolock)  ")
        woSQLBuilder.AppendLine("RIGHT JOIN PDVCaixaFormaPagamento with (nolock) ON PDVCaixaFormaPagamento.CodFormaPagamento = FormaPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("RIGHT JOIN PDVCaixa with (nolock) ON PDVCaixaFormaPagamento.PDVControle = PDVCaixa.PDVControle  ")
        woSQLBuilder.AppendLine("AND PDVCaixaFormaPagamento.Serie = PDVCaixa.Serie  ")
        woSQLBuilder.AppendLine("AND PDVCaixaFormaPagamento.CodEmpresa = PDVCaixa.CodEmpresa ")
        woSQLBuilder.AppendLine("WHERE PDVCaixa.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND PDVCaixa.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND PDVCaixa.Serie = '" & pSerie & "' ")
        woSQLBuilder.AppendLine("AND PDVCaixa.DataAbertura BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")

        dtTabelaFormaPagamentoAbertura = woERP.dbADO.DataTable(woSQLBuilder.ToString)
        woFechamentoCaixaNFCeFormasPagamentosAbertura.DataSource = dtTabelaFormaPagamentoAbertura
        '''''''Formas de pagamento da abertura

        '''''''NotasEmitidas
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("Count(Distinct(NotaSaida.Numero)) AS NotasEmitidas, ")
        woSQLBuilder.AppendLine("NotaSaida.DataEmissao AS DataEmissao, ")
        woSQLBuilder.AppendLine("SUM(ISNULL(NotaSaidaCondicaoPagamento.ValorCondicao, 0)) AS ValorEntrada, ")
        woSQLBuilder.AppendLine("SUM(0) AS ValorSaida, ")
        woSQLBuilder.AppendLine("SUM(NotaSaida.ValorNota) AS ValorTotal ")
        woSQLBuilder.AppendLine("FROM FormaPagamento ")
        woSQLBuilder.AppendLine("INNER JOIN CondicaoPagamento ON FormaPagamento.CodFormaPagamento = CondicaoPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("RIGHT JOIN NotaSaidaCondicaoPagamento ON CondicaoPagamento.CodCondicao = NotaSaidaCondicaoPagamento.CodCondicao ")
        woSQLBuilder.AppendLine("RIGHT JOIN NotaSaida ON NotaSaidaCondicaoPagamento.Numero = NotaSaida.Numero AND NotaSaidaCondicaoPagamento.CodEmpresa = NotaSaida.CodEmpresa ")
        woSQLBuilder.AppendLine("RIGHT JOIN Empresas with (nolock) ON Empresas.CodEmpresa =  NotaSaida.CodEmpresa  ")
        woSQLBuilder.AppendLine("WHERE NotaSaida.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND NotaSaida.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND NotaSaida.Serie = '" & pSerie & "' ")
        woSQLBuilder.AppendLine("AND NotaSaida.situacao  ")
        woSQLBuilder.AppendLine("NOT IN ('c', 'e', 'n') ")
        woSQLBuilder.AppendLine("AND NotaSaida.DataEmissao BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")
        woSQLBuilder.AppendLine("AND NotaSaida.NFeProtocolo <> '' AND NotaSaida.NFeProtocolo <> dbo.csfContingenciaOfflineProtocoloAutorizacao()")
        woSQLBuilder.AppendLine("GROUP BY NotaSaida.DataEmissao ")

        dtTabelaNotasEmitidas = woERP.dbADO.DataTable(woSQLBuilder.ToString)
        woFechamentoNotaEmitidas.DataSource = dtTabelaNotasEmitidas
        '''''''NotasEmitidas

        '''''''NotasCanceladas
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("Count(Distinct(NotaSaida.Numero)) AS NotasCanceladas, ")
        woSQLBuilder.AppendLine("NotaSaida.DataEmissao AS DataEmissao, ")
        woSQLBuilder.AppendLine("SUM(ISNULL(NotaSaidaCondicaoPagamento.ValorCondicao, 0)) AS ValorEntrada, ")
        woSQLBuilder.AppendLine("SUM(0) AS ValorSaida, ")
        woSQLBuilder.AppendLine("SUM(NotaSaida.ValorNota) AS ValorTotal ")
        woSQLBuilder.AppendLine("FROM FormaPagamento ")
        woSQLBuilder.AppendLine("INNER JOIN CondicaoPagamento ON FormaPagamento.CodFormaPagamento = CondicaoPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("RIGHT JOIN NotaSaidaCondicaoPagamento ON CondicaoPagamento.CodCondicao = NotaSaidaCondicaoPagamento.CodCondicao ")
        woSQLBuilder.AppendLine("RIGHT JOIN NotaSaida ON NotaSaidaCondicaoPagamento.Numero = NotaSaida.Numero AND NotaSaidaCondicaoPagamento.CodEmpresa = NotaSaida.CodEmpresa ")
        woSQLBuilder.AppendLine("WHERE NotaSaida.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND NotaSaida.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND NotaSaida.Serie = '" & pSerie & "' ")
        woSQLBuilder.AppendLine("AND NotaSaida.situacao = 'c' ")
        woSQLBuilder.AppendLine("AND NotaSaida.DataEmissao BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")
        woSQLBuilder.AppendLine("AND NotaSaida.NFeProtocolo <> '' ")
        woSQLBuilder.AppendLine("AND NotaSaida.NFeProtocoloCancelamento <> '' ")
        woSQLBuilder.AppendLine("GROUP BY NotaSaida.DataEmissao ")

        dtTabelaNotasCanceladas = woERP.dbADO.DataTable(woSQLBuilder.ToString)
        woFechamentoNotaCanceldas.DataSource = dtTabelaNotasCanceladas
        '''''''NotasCanceladas

        '''''''NotasOFFLINE
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("NotaSaida.Numero AS Numero, ")
        woSQLBuilder.AppendLine("NotaSaida.DataEmissao AS DataEmissao, ")
        woSQLBuilder.AppendLine("SUM(ISNULL(NotaSaidaCondicaoPagamento.ValorCondicao, 0)) AS ValorEntrada, ")
        woSQLBuilder.AppendLine("sum(0) AS ValorSaida, ")
        woSQLBuilder.AppendLine("sum(NotaSaida.ValorNota) AS ValorTotal ")
        woSQLBuilder.AppendLine("FROM FormaPagamento ")
        woSQLBuilder.AppendLine("INNER JOIN CondicaoPagamento ON FormaPagamento.CodFormaPagamento = CondicaoPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("RIGHT JOIN NotaSaidaCondicaoPagamento ON CondicaoPagamento.CodCondicao = NotaSaidaCondicaoPagamento.CodCondicao ")
        woSQLBuilder.AppendLine("RIGHT JOIN NotaSaida ON NotaSaidaCondicaoPagamento.Numero = NotaSaida.Numero AND NotaSaidaCondicaoPagamento.CodEmpresa = NotaSaida.CodEmpresa ")
        woSQLBuilder.AppendLine("WHERE NotaSaida.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND NotaSaida.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND NotaSaida.Serie = '" & pSerie & "' ")
        woSQLBuilder.AppendLine("AND NotaSaida.situacao NOT IN ('c', 'e', 'n')  ")
        woSQLBuilder.AppendLine("AND NotaSaida.DataEmissao BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")
        woSQLBuilder.AppendLine("AND NotaSaida.NFeProtocolo = dbo.csfContingenciaOfflineProtocoloAutorizacao() ")
        woSQLBuilder.AppendLine("GROUP BY NotaSaida.Numero, NotaSaida.DataEmissao  ")

        dtTabelaNotasOFFLINE = woERP.dbADO.DataTable(woSQLBuilder.ToString)
        woFechamentoNotaEmitidasOFFLINE.DataSource = dtTabelaNotasOFFLINE
        '''''''NotasOFFLINE

        '''''''NotasNaoTransmitidas
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("NotaSaida.Numero AS Numero, ")
        woSQLBuilder.AppendLine("NotaSaida.DataEmissao AS DataEmissao, ")
        woSQLBuilder.AppendLine("SUM(ISNULL(NotaSaidaCondicaoPagamento.ValorCondicao, 0)) AS ValorEntrada, ")
        woSQLBuilder.AppendLine("sum(0) AS ValorSaida, ")
        woSQLBuilder.AppendLine("sum(NotaSaida.ValorNota) AS ValorTotal ")
        woSQLBuilder.AppendLine("FROM FormaPagamento ")
        woSQLBuilder.AppendLine("INNER JOIN CondicaoPagamento ON FormaPagamento.CodFormaPagamento = CondicaoPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("RIGHT JOIN NotaSaidaCondicaoPagamento ON CondicaoPagamento.CodCondicao = NotaSaidaCondicaoPagamento.CodCondicao ")
        woSQLBuilder.AppendLine("RIGHT JOIN NotaSaida ON NotaSaidaCondicaoPagamento.Numero = NotaSaida.Numero AND NotaSaidaCondicaoPagamento.CodEmpresa = NotaSaida.CodEmpresa ")
        woSQLBuilder.AppendLine("WHERE NotaSaida.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND NotaSaida.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND NotaSaida.Serie = '" & pSerie & "' ")
        woSQLBuilder.AppendLine("AND NotaSaida.situacao NOT IN ('c', 'e', 'n')  ")
        woSQLBuilder.AppendLine("AND NotaSaida.DataEmissao BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")
        woSQLBuilder.AppendLine("AND NotaSaida.NFeProtocolo = ''")
        woSQLBuilder.AppendLine("GROUP BY NotaSaida.Numero, NotaSaida.DataEmissao  ")

        dtTabelaNotasNaoTransmitidas = woERP.dbADO.DataTable(woSQLBuilder.ToString)
        woFechamentoNotasNaoTransmitidas.DataSource = dtTabelaNotasNaoTransmitidas
        '''''''NotasNaoTransmitidas

        '''''''Operações não fiscais
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("Count(CnsMovimentoCaixaSangriaSuprimento.DataEmissao) AS QtdDias, ")
        woSQLBuilder.AppendLine("CnsMovimentoCaixaSangriaSuprimento.DataEmissao, ")
        woSQLBuilder.AppendLine("CnsMovimentoCaixaSangriaSuprimento.CodFormaPagamento, ")
        woSQLBuilder.AppendLine("CnsMovimentoCaixaSangriaSuprimento.NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("CnsMovimentoCaixaSangriaSuprimento.TipoMovimento, ")
        woSQLBuilder.AppendLine("CASE ")
        woSQLBuilder.AppendLine("	WHEN CnsMovimentoCaixaSangriaSuprimento.TipoMovimento ='Suprimento' THEN SUM(CnsMovimentoCaixaSangriaSuprimento.ValorEntrada)  ")
        woSQLBuilder.AppendLine("	ELSE SUM(CnsMovimentoCaixaSangriaSuprimento.ValorSaida) ")
        woSQLBuilder.AppendLine("END AS  ValorTotal ")
        woSQLBuilder.AppendLine("FROM ( ")
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("	MovimentoCaixaBanco.DataEmissao, ")
        woSQLBuilder.AppendLine("	MovimentoCaixaBanco.CodFormaPagamento AS CodFormaPagamento, ")
        woSQLBuilder.AppendLine("	FormaPagamento.NomeFormaPagamento AS NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("	CASE ")
        woSQLBuilder.AppendLine("			WHEN TipoMovimento IN ('R', 'D') THEN 'Suprimento' ELSE 'Sangria' ")
        woSQLBuilder.AppendLine("		END AS TipoMovimento, ")
        woSQLBuilder.AppendLine("	CASE ")
        woSQLBuilder.AppendLine("			WHEN TipoMovimento IN ('R', 'D') THEN Valor ELSE 0 ")
        woSQLBuilder.AppendLine("		END AS ValorEntrada, ")
        woSQLBuilder.AppendLine("	CASE ")
        woSQLBuilder.AppendLine("			WHEN TipoMovimento IN ('P', 'S') THEN Valor ELSE 0 ")
        woSQLBuilder.AppendLine("		END AS ValorSaida, ")
        woSQLBuilder.AppendLine("	MovimentoCaixaBanco.OrIntegracao ")
        woSQLBuilder.AppendLine("FROM MovimentoCaixaBanco ")
        woSQLBuilder.AppendLine("INNER JOIN FormaPagamento ")
        woSQLBuilder.AppendLine("	ON MovimentoCaixaBanco.CodFormaPagamento = FormaPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("WHERE MovimentoCaixaBanco.CodConta = " & pCodConta & " ")
        woSQLBuilder.AppendLine("AND MovimentoCaixaBanco.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND MovimentoCaixaBanco.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND MovimentoCaixaBanco.DataEmissao BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")
        woSQLBuilder.AppendLine("AND MovimentoCaixaBanco.Controle <> 0 ")
        woSQLBuilder.AppendLine($"AND MovimentoCaixaBanco.OrIntegracao ='{pSerie}' ")
        woSQLBuilder.AppendLine(") AS CnsMovimentoCaixaSangriaSuprimento ")
        woSQLBuilder.AppendLine("GROUP BY CnsMovimentoCaixaSangriaSuprimento.DataEmissao, ")
        woSQLBuilder.AppendLine("CnsMovimentoCaixaSangriaSuprimento.CodFormaPagamento, ")
        woSQLBuilder.AppendLine("CnsMovimentoCaixaSangriaSuprimento.NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("CnsMovimentoCaixaSangriaSuprimento.TipoMovimento ")

        dtTabelaOperacoesNaoFiscais = woERP.dbADO.DataTable(woSQLBuilder.ToString)
        woFechamentoCaixaNFCeOperacoesNaoFiscais.DataSource = dtTabelaOperacoesNaoFiscais
        '''''''Operações não fiscais

        '''''''FormaPagamento
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT  ")
        woSQLBuilder.AppendLine("CnsFormaPagamento.CodFormaPagamento, ")
        woSQLBuilder.AppendLine("CnsFormaPagamento.NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("sum(CnsFormaPagamento.ValorEntrada) AS ValorEntrada, ")
        woSQLBuilder.AppendLine("sum(CnsFormaPagamento.ValorSaida) AS ValorSaida, ")
        woSQLBuilder.AppendLine("sum(CnsFormaPagamento.ValorEntrada - CnsFormaPagamento.ValorSaida) AS ValorTotal ")
        woSQLBuilder.AppendLine("FROM ( ")
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("ISNULL(PDVCaixaFormaPagamento.CodFormaPagamento, (SELECT ")
        woSQLBuilder.AppendLine("CodFormaPagamento ")
        woSQLBuilder.AppendLine("FROM FormaPagamento ")
        woSQLBuilder.AppendLine("WHERE NomeFormaPagamento = 'Dinheiro') ")
        woSQLBuilder.AppendLine(") AS CodFormaPagamento, ")
        woSQLBuilder.AppendLine("ISNULL(FormaPagamento.NomeFormaPagamento, 'Dinheiro') AS NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("ISNULL(PDVCaixaFormaPagamento.ValorFechamento, 0) AS ValorEntrada, ")
        woSQLBuilder.AppendLine(" 0 AS ValorSaida ")
        woSQLBuilder.AppendLine("FROM FormaPagamento with (nolock)  ")
        woSQLBuilder.AppendLine("RIGHT JOIN PDVCaixaFormaPagamento with (nolock) ON PDVCaixaFormaPagamento.CodFormaPagamento = FormaPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("RIGHT JOIN PDVCaixa with (nolock) ON PDVCaixaFormaPagamento.PDVControle = PDVCaixa.PDVControle  ")
        woSQLBuilder.AppendLine("AND PDVCaixaFormaPagamento.Serie = PDVCaixa.Serie  ")
        woSQLBuilder.AppendLine("AND PDVCaixaFormaPagamento.CodEmpresa = PDVCaixa.CodEmpresa ")
        woSQLBuilder.AppendLine("WHERE PDVCaixa.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND PDVCaixa.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND PDVCaixa.Serie = '" & pSerie & "' ")
        woSQLBuilder.AppendLine("AND PDVCaixa.DataAbertura BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")


        If MFVal(woERP.dbADO.ValorCampoNumerico($"SELECT ISNULL(PDVCaixaFormaPagamento.ValorFechamento, 0) AS ValorFechamento  FROM FormaPagamento with (nolock)  RIGHT JOIN PDVCaixaFormaPagamento with (nolock) ON PDVCaixaFormaPagamento.CodFormaPagamento = FormaPagamento.CodFormaPagamento RIGHT JOIN PDVCaixa with (nolock) ON PDVCaixaFormaPagamento.PDVControle = PDVCaixa.PDVControle  AND PDVCaixaFormaPagamento.Serie = PDVCaixa.Serie  AND PDVCaixaFormaPagamento.CodEmpresa = PDVCaixa.CodEmpresa WHERE PDVCaixa.PDVControle = {pPDVControle} AND PDVCaixa.CodEmpresa = {pCodEmpresa} AND PDVCaixa.Serie = '{pSerie}' AND PDVCaixa.DataAbertura BETWEEN '{MFDataUS(pDataHoraAbertura)}'  AND '{MFDataUS(pDataHoraFechamento)}'Order by  ValorFechamento desc")) = 0 Then
            wbInformouValoresFechamento = False

            woSQLBuilder.AppendLine("UNION ALL ( ")
            woSQLBuilder.AppendLine("SELECT ")
            woSQLBuilder.AppendLine("CondicaoPagamento.CodFormaPagamento AS CodFormaPagamento, ")
            woSQLBuilder.AppendLine("FormaPagamento.NomeFormaPagamento AS NomeFormaPagamento, ")
            woSQLBuilder.AppendLine("(ISNULL(NotaSaidaCondicaoPagamento.ValorCondicao, 0) - ISNULL(NotaSaidaCondicaoPagamento.ValorEntrada, 0)) AS ValorEntrada, ")
            woSQLBuilder.AppendLine("0 AS ValorSaida ")
            woSQLBuilder.AppendLine("FROM FormaPagamento ")
            woSQLBuilder.AppendLine("INNER JOIN CondicaoPagamento ON FormaPagamento.CodFormaPagamento = CondicaoPagamento.CodFormaPagamento ")
            woSQLBuilder.AppendLine("RIGHT JOIN NotaSaidaCondicaoPagamento ON CondicaoPagamento.CodCondicao = NotaSaidaCondicaoPagamento.CodCondicao ")
            woSQLBuilder.AppendLine("RIGHT JOIN NotaSaida ON NotaSaidaCondicaoPagamento.Numero = NotaSaida.Numero AND NotaSaidaCondicaoPagamento.CodEmpresa = NotaSaida.CodEmpresa ")
            woSQLBuilder.AppendLine("WHERE NotaSaida.PDVControle = " & pPDVControle & " ")
            woSQLBuilder.AppendLine("AND NotaSaida.CodEmpresa = " & pCodEmpresa & " ")
            woSQLBuilder.AppendLine("AND NotaSaida.Serie = '" & pSerie & "' ")
            woSQLBuilder.AppendLine("AND NotaSaida.situacao  ")
            woSQLBuilder.AppendLine("NOT IN ('c', 'e', 'n')  ")
            woSQLBuilder.AppendLine("AND NotaSaida.DataEmissao BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")
            woSQLBuilder.AppendLine(") ")

        Else
            wbInformouValoresFechamento = True

            woSQLBuilder.AppendLine("UNION ALL ( ")
            woSQLBuilder.AppendLine("SELECT ")
            woSQLBuilder.AppendLine("CondicaoPagamento.CodFormaPagamento AS CodFormaPagamento, ")
            woSQLBuilder.AppendLine("FormaPagamento.NomeFormaPagamento AS NomeFormaPagamento, ")
            woSQLBuilder.AppendLine("0 AS ValorEntrada, ")
            woSQLBuilder.AppendLine("0 AS ValorSaida ")
            woSQLBuilder.AppendLine("FROM FormaPagamento ")
            woSQLBuilder.AppendLine("INNER JOIN CondicaoPagamento ON FormaPagamento.CodFormaPagamento = CondicaoPagamento.CodFormaPagamento ")
            woSQLBuilder.AppendLine("RIGHT JOIN NotaSaidaCondicaoPagamento ON CondicaoPagamento.CodCondicao = NotaSaidaCondicaoPagamento.CodCondicao ")
            woSQLBuilder.AppendLine("RIGHT JOIN NotaSaida ON NotaSaidaCondicaoPagamento.Numero = NotaSaida.Numero AND NotaSaidaCondicaoPagamento.CodEmpresa = NotaSaida.CodEmpresa ")
            woSQLBuilder.AppendLine("WHERE NotaSaida.PDVControle = " & pPDVControle & " ")
            woSQLBuilder.AppendLine("AND NotaSaida.CodEmpresa = " & pCodEmpresa & " ")
            woSQLBuilder.AppendLine("AND NotaSaida.Serie = '" & pSerie & "' ")
            woSQLBuilder.AppendLine("AND NotaSaida.situacao  ")
            woSQLBuilder.AppendLine("NOT IN ('c', 'e', 'n')  ")
            woSQLBuilder.AppendLine("AND NotaSaida.DataEmissao BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")
            woSQLBuilder.AppendLine("AND NotaSaida.NFeProtocolo <> '' ")
            woSQLBuilder.AppendLine(") ")
        End If
        woSQLBuilder.AppendLine("UNION ALL ( ")
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("MovimentoCaixaBanco.CodFormaPagamento AS CodFormaPagamento, ")
        woSQLBuilder.AppendLine("FormaPagamento.NomeFormaPagamento AS NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("CASE ")

        If wbInformouValoresFechamento Then
            woSQLBuilder.AppendLine("WHEN TipoMovimento IN ('d') THEN Valor ELSE 0 ")
        Else
            woSQLBuilder.AppendLine("WHEN TipoMovimento IN ('d','R') THEN Valor ELSE 0 ")
        End If
        woSQLBuilder.AppendLine("END AS ValorEntrada, ")
        woSQLBuilder.AppendLine("CASE ")
        woSQLBuilder.AppendLine("WHEN TipoMovimento IN ('s') THEN Valor ELSE 0 ")
        woSQLBuilder.AppendLine("END AS ValorSaida ")
        woSQLBuilder.AppendLine("FROM MovimentoCaixaBanco ")
        woSQLBuilder.AppendLine("INNER JOIN FormaPagamento ON MovimentoCaixaBanco.CodFormaPagamento = FormaPagamento.CodFormaPagamento ")
        woSQLBuilder.AppendLine("WHERE MovimentoCaixaBanco.CodConta = " & pCodConta & " ")
        woSQLBuilder.AppendLine("AND MovimentoCaixaBanco.PDVControle = " & pPDVControle & " ")
        woSQLBuilder.AppendLine("AND MovimentoCaixaBanco.CodEmpresa = " & pCodEmpresa & " ")
        woSQLBuilder.AppendLine("AND MovimentoCaixaBanco.DataEmissao BETWEEN '" & MFDataUS(pDataHoraAbertura) & "'  AND '" & MFDataUS(pDataHoraFechamento) & "' ")
        woSQLBuilder.AppendLine("AND (MovimentoCaixaBanco.Controle <> 0 Or MovimentoCaixabanco.ControleMCB<>'') ")

        woSQLBuilder.AppendLine("UNION ALL ( ")
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("(SELECT TOP 1 CodFormaPagamento FROM FormaPagamento WHERE FormaPagamento.CodFormaPagamento = 12) AS CodFormaPagamento, ")
        woSQLBuilder.AppendLine("(SELECT NomeFormaPagamento FROM FormaPagamento WHERE FormaPagamento.CodFormaPagamento = 12) AS NomeFormaPagamento, ")
        woSQLBuilder.AppendLine("aReceberBaixa.ValorCreditoConcedido AS ValorEntrada,")
        woSQLBuilder.AppendLine("0 AS ValorSaida ")
        woSQLBuilder.AppendLine("FROM aReceberBaixa ")
        woSQLBuilder.AppendLine("INNER JOIN aReceber WITH (NOLOCK) ON (aReceberBaixa.CodEmpresa = aReceber.CodEmpresa) AND (aReceberBaixa.Numero = aReceber.Numero) AND (aReceberBaixa.Desdobramento = aReceber.Desdobramento) AND (aReceberBaixa.CodTipoDocumento = aReceber.CodTipoDocumento) ")
        woSQLBuilder.AppendLine($"WHERE aReceberBaixa.PDVControle={pPDVControle}")
        woSQLBuilder.AppendLine($"AND aReceberBaixa.Serie='{pSerie}'")
        woSQLBuilder.AppendLine($"AND aReceber.CodEmpresa = {pCodEmpresa} ")
        woSQLBuilder.AppendLine($"AND aReceberBaixa.ValorCreditoConcedido >0 ")
        woSQLBuilder.AppendLine($"And aReceber.Databaixa BETWEEN '{MFDataUS(pDataHoraAbertura)}'  AND '{MFDataUS(pDataHoraFechamento)}'  ")
        woSQLBuilder.AppendLine($"And aReceber.ControleMCB<>'')")

        woSQLBuilder.AppendLine(") ")
        woSQLBuilder.AppendLine(") AS CnsFormaPagamento ")
        woSQLBuilder.AppendLine("GROUP BY CnsFormaPagamento.CodFormaPagamento, ")
        woSQLBuilder.AppendLine("CnsFormaPagamento.NomeFormaPagamento ")

        dtTabelaFormaPagamento = woERP.dbADO.DataTable(woSQLBuilder.ToString)
        woFechamentoFormasPagamentos.DataSource = dtTabelaFormaPagamento
        '''''''FormaPagamento

        '' Report principal
        Me.xrSubRepFormaPagamentoAbertura.ReportSource = woFechamentoCaixaNFCeFormasPagamentosAbertura
        Me.xrSubRepNotasEmitidas.ReportSource = woFechamentoNotaEmitidas
        Me.xrSubRepNotasCanceladas.ReportSource = woFechamentoNotaCanceldas
        Me.xrSubRepNotasOFFLINE.ReportSource = woFechamentoNotaEmitidasOFFLINE
        Me.xrSubRepFormasPagamentos.ReportSource = woFechamentoFormasPagamentos
        Me.xrSubRepOperacoesNaoFiscais.ReportSource = woFechamentoCaixaNFCeOperacoesNaoFiscais
        Me.xrSubRepNotasNaoTransmitidas.ReportSource = woFechamentoNotasNaoTransmitidas
        Me.lbDataTimeRodape.Text = woERP.dbADO.DataHoraAtualSGBD.ToLongDateString() & " - " & woERP.dbADO.DataHoraAtualSGBD.ToLongTimeString()

        Me.ShowPreviewMarginLines = True
        Dim woPrintTool As ReportPrintTool
        woPrintTool = New ReportPrintTool(Me)

        With woPrintTool.PreviewForm.PrintControl
            .Zoom = 2
            .ScrollPageUp()
        End With

        woPrintTool.PrintingSystem.ShowPrintStatusDialog = False
        woPrintTool.PrintingSystem.ShowMarginsWarning = False

        fProcessandoDev.CloseForm()
        If pExibirReport Then
            Me.ShowPreviewDialog()
        Else
            If Not MFEmpty(pNomeImpressora) Then
                woPrintTool.Print(pNomeImpressora)
            Else
                woPrintTool.Print()
            End If
        End If
        If pEnviarEmail Then
            Dim wsPdfPath As String = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"FechamentoCaixa_{pCodEmpresa}-{pSerie}-{pPDVControle}.pdf")

            Dim woPdfOptions As New DevExpress.XtraPrinting.PdfExportOptions()
            woPdfOptions.ShowPrintDialogOnOpen = False
            woPrintTool.PrintingSystem.ExportToPdf(wsPdfPath, woPdfOptions)
        End If
    End Sub
End Class