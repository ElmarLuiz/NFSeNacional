Imports System.Data
Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Security.Permissions

Public Class xrDemonstrativoCaixa
    Private dtTabelaVendas As New DataTable
    Private dtCaixa As New DataTable
    Private dtBanco As New DataTable
    Private dtOutrasEntradas As New DataTable
    Private dtDuplicatas As New DataTable
    Private dtInativo As New DataTable
    Private dtResumoCaixa As New DataTable
    Private dtObservacao As New DataTable
    Private woVendas As New xrDemonstrativoCaixa_Vendas
    Private woOutrasEntradas As New xrDemonstrativoCaixa_OutrasEntradas
    Private woDuplicatas As New xrDemonstrativoCaixa_Duplicatas
    Private woInativos As New xrDemonstrativoCaixa_Inativos
    Private woCaixaBanco As New xrDemonstrativoCaixa_CaixaBanco
    Private woCaixa As New xrDemonstrativoCaixa_Caixa
    Private woBanco As New xrDemonstrativoCaixa_Banco
    Private woResumoCaixa As New xrDemonstrativoCaixa_ResumoCaixa

    Public Property PrimeiraDescricao As String
    Public Property SegundaDescricao As String
    Public Property PrimeiroValor As Decimal
    Public Property SegundoValor As Decimal
    Public Property SobraCaixa As Decimal
    Public Property Emprestimo As Decimal
    Public Property NaoSelecionartipoDocAreceber As String
    Public Property DocumentoRecebimentoInativo As String
    Public Property TipoDocumentoChequeInativo As String
    Public Property Observacao As String
    Public Property NomeRelatorio As String
    Public Property DescricaoRelatorio As String

    Public Sub Imprimir(ByVal pDataCaixa As String)
        Dim woSQLBuilder As New System.Text.StringBuilder

        Me.lbEmpresa.Text = woERP.Configuracao.Empresa.NomeFantasia
        Me.lbNomeRelatorio.Text = NomeRelatorio
        Me.lbDescricaoRelatorio.Text = DescricaoRelatorio


        '''''''Venda
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT")
        woSQLBuilder.AppendLine("	[dbo].[CnsDemonstrativoCaixa].SerieOrigem AS Serie,")
        woSQLBuilder.AppendLine("	(dbo.CsfNumeroNotaMinMax(CnsDemonstrativoCaixa.CodEmpresa,CnsDemonstrativoCaixa.SerieOrigem, CnsDemonstrativoCaixa.DataMovimento, 'Min') + ' a ' + dbo.CsfNumeroNotaMinMax(CnsDemonstrativoCaixa.CodEmpresa,CnsDemonstrativoCaixa.SerieOrigem, CnsDemonstrativoCaixa.DataMovimento, 'Max')) AS Numero,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(Avista),0) AS Avista,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(Cartao),0) AS Cartao,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(Cheque),0) AS Cheque,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(Prazo),0) AS Prazo,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(DevolucaoAvista),0) AS DevolucaoAvista,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(DevolucaoCartao),0) AS DevolucaoCartao,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(DevolucaoCheque),0) AS DevolucaoCheque,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(DevolucaoPrazo),0) AS DevolucaoPrazo,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(DescAvista),0) AS DescAvista,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(DescCartao),0) AS DescCartao,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(DescCheque),0) AS DescCheque,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(DescPrazo),0) AS DescPrazo")
        woSQLBuilder.AppendLine("FROM [dbo].[CnsDemonstrativoCaixa]")
        woSQLBuilder.AppendLine("WHERE [dbo].[CnsDemonstrativoCaixa].DataMovimento = '" & MFDataUS(pDataCaixa) & "'")
        woSQLBuilder.AppendLine("GROUP BY	[dbo].[CnsDemonstrativoCaixa].SerieOrigem,")
        woSQLBuilder.AppendLine("			[dbo].[CnsDemonstrativoCaixa].DataMovimento,")
        woSQLBuilder.AppendLine("			[dbo].[CnsDemonstrativoCaixa].CodEmpresa")

        dtTabelaVendas = woERP.dbADO.DataTable(woSQLBuilder.ToString)
        woVendas.DataSource = dtTabelaVendas
        '''''''Venda

        ''''''''Outras Entradas
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsOutrasEntradas.Recebimentos),0) AS Recebimentos,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsOutrasEntradas.JurosDuplicata),0) AS JurosDuplicata,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsOutrasEntradas.RecInativos),0) AS RecInativos,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsOutrasEntradas.JurosInativos),0) AS JurosInativos,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsOutrasEntradas.DescInativos),0) AS DescInativos,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsOutrasEntradas.RecebimentosChequeInativos),0) AS RecebimentosChequeInativos,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsOutrasEntradas.SaldoAnterior),0) AS SaldoAnterior")
        woSQLBuilder.AppendLine("FROM (SELECT")
        If Not MFEmpty(NaoSelecionartipoDocAreceber) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("				WHEN TipoDocumento.CodTipoDocumento NOT IN (" & NaoSelecionartipoDocAreceber & ") THEN SUM(Valor)")
            woSQLBuilder.AppendLine("			END, 0) AS Recebimentos,")
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("					WHEN TipoDocumento.CodTipoDocumento NOT IN (" & NaoSelecionartipoDocAreceber & ") THEN SUM(JurosPagto)")
            woSQLBuilder.AppendLine("				END, 0) AS JurosDuplicata,")
        Else
            woSQLBuilder.AppendLine(" ISNULL(SUM(Valor),0)  AS Recebimentos,")
            woSQLBuilder.AppendLine(" ISNULL(SUM(JurosPagto),0) AS JurosDuplicata,")
        End If
        If Not MFEmpty(DocumentoRecebimentoInativo) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("						WHEN TipoDocumento.CodTipoDocumento IN (" & DocumentoRecebimentoInativo & ") THEN SUM(ValorPago - ValorDesconto - ValorDevolvido - JurosPagto)")
            woSQLBuilder.AppendLine("					END, 0) AS RecInativos,")
        Else
            woSQLBuilder.AppendLine(" ISNULL(SUM(ValorPago - ValorDesconto - ValorDevolvido - JurosPagto),0) AS RecInativos,")
        End If
        If Not MFEmpty(TipoDocumentoChequeInativo) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("									WHEN TipoDocumento.CodTipoDocumento IN (" & TipoDocumentoChequeInativo & ") THEN SUM(ValorPago - ValorDesconto - ValorDevolvido - JurosPagto)")
            woSQLBuilder.AppendLine("								END, 0) AS RecebimentosChequeInativos,")
        Else
            woSQLBuilder.AppendLine(" ISNULL(SUM(ValorPago - ValorDesconto - ValorDevolvido - JurosPagto),0) AS RecebimentosChequeInativos,")
        End If
        If Not MFEmpty(DocumentoRecebimentoInativo) AndAlso Not MFEmpty(TipoDocumentoChequeInativo) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("							WHEN TipoDocumento.CodTipoDocumento IN (" & DocumentoRecebimentoInativo & "," & TipoDocumentoChequeInativo & ") THEN SUM(JurosPagto)")
            woSQLBuilder.AppendLine("						END, 0) AS JurosInativos,")
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("								WHEN TipoDocumento.CodTipoDocumento IN (" & DocumentoRecebimentoInativo & "," & TipoDocumentoChequeInativo & ") THEN SUM(DescPagto)")
            woSQLBuilder.AppendLine("							END, 0) AS DescInativos,")
        ElseIf MFEmpty(DocumentoRecebimentoInativo) AndAlso Not MFEmpty(TipoDocumentoChequeInativo) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("							WHEN TipoDocumento.CodTipoDocumento IN (" & TipoDocumentoChequeInativo & ") THEN SUM(JurosPagto)")
            woSQLBuilder.AppendLine("						END, 0) AS JurosInativos,")
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("								WHEN TipoDocumento.CodTipoDocumento IN (" & TipoDocumentoChequeInativo & ") THEN SUM(DescPagto)")
            woSQLBuilder.AppendLine("							END, 0) AS DescInativos,")
        ElseIf Not MFEmpty(DocumentoRecebimentoInativo) AndAlso MFEmpty(TipoDocumentoChequeInativo) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("							WHEN TipoDocumento.CodTipoDocumento IN (" & DocumentoRecebimentoInativo & ") THEN SUM(JurosPagto)")
            woSQLBuilder.AppendLine("						END, 0) AS JurosInativos,")
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("								WHEN TipoDocumento.CodTipoDocumento IN (" & DocumentoRecebimentoInativo & ") THEN SUM(DescPagto)")
            woSQLBuilder.AppendLine("							END, 0) AS DescInativos,")
        ElseIf MFEmpty(DocumentoRecebimentoInativo) AndAlso MFEmpty(TipoDocumentoChequeInativo) Then
            woSQLBuilder.AppendLine(" ISNULL(SUM(JurosPagto),0) AS JurosInativos,")
            woSQLBuilder.AppendLine(" ISNULL(SUM(DescPagto),0) AS DescInativos,")
        End If
        woSQLBuilder.AppendLine("	ISNULL(0, 0) AS SaldoAnterior")
        woSQLBuilder.AppendLine("							FROM aReceber")
        woSQLBuilder.AppendLine("							INNER JOIN TipoDocumento")
        woSQLBuilder.AppendLine("								ON TipoDocumento.CodTipoDocumento = aReceber.CodTipoDocumento")
        woSQLBuilder.AppendLine("							WHERE DataPagamento = '" & MFDataUS(pDataCaixa) & "'")
        woSQLBuilder.AppendLine("							GROUP BY	TipoDocumento.InativoSN,")
        woSQLBuilder.AppendLine("										TipoDocumento.CodTipoDocumento ")
        woSQLBuilder.AppendLine(" UNION ALL (")
        woSQLBuilder.AppendLine("							SELECT")
        woSQLBuilder.AppendLine("								ISNULL(0, 0) AS Recebimentos,")
        woSQLBuilder.AppendLine("								ISNULL(0, 0) AS JurosDuplicata,")
        woSQLBuilder.AppendLine("								ISNULL(0, 0) AS RecInativos,")
        woSQLBuilder.AppendLine("								ISNULL(0, 0) AS JurosInativos,")
        woSQLBuilder.AppendLine("								ISNULL(0, 0) AS DescInativos,")
        woSQLBuilder.AppendLine("								ISNULL(0, 0) AS RecebimentosChequeInativos,")
        woSQLBuilder.AppendLine("								SaldoCaixaGMil.SaldoCaixa AS SaldoAnterior")
        woSQLBuilder.AppendLine("							FROM SaldoCaixaGMil")
        woSQLBuilder.AppendLine("							WHERE DataCaixa = '" & MFDataUS(CDate(pDataCaixa).AddDays(-1)) & "'")
        woSQLBuilder.AppendLine("							)) AS TcnsOutrasEntradas")
        dtOutrasEntradas = woERP.dbADO.DataTable(woSQLBuilder.ToString())
        woOutrasEntradas.DataSource = dtOutrasEntradas

        woOutrasEntradas.lbSobraCaixa.Text = String.Format("{0:N2}", SobraCaixa)
        woOutrasEntradas.lbEmprestimo.Text = String.Format("{0:N2}", Emprestimo)
        woOutrasEntradas.lbPrimeiraDescricao.Text = PrimeiraDescricao
        woOutrasEntradas.lbSegundaDescricao.Text = SegundaDescricao
        woOutrasEntradas.lbPrimeiroValor.Text = String.Format("{0:N2}", PrimeiroValor)
        woOutrasEntradas.lbSegundoValor.Text = String.Format("{0:N2}", SegundoValor)

        'Duplicata
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsDuplicatas.SaldoAnterior), 0) AS SaldoAnterior,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsDuplicatas.Recebimentos), 0) AS Recebimentos,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsDuplicatas.Entradas), 0) AS Entradas,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsDuplicatas.Devolucao), 0) AS Devolucao")
        woSQLBuilder.AppendLine("FROM (SELECT")
        woSQLBuilder.AppendLine(" 0 AS SaldoAnterior,")
        If Not MFEmpty(NaoSelecionartipoDocAreceber) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("				WHEN TipoDocumento.CodTipoDocumento NOT IN (" & NaoSelecionartipoDocAreceber & ") AND aReceber.DataPagamento = '" & MFDataUS(pDataCaixa) & "' THEN SUM(Valor)")
            woSQLBuilder.AppendLine("			END, 0) AS Recebimentos,")
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("					WHEN TipoDocumento.CodTipoDocumento NOT IN (" & NaoSelecionartipoDocAreceber & ") AND aReceber.DataEmissao = '" & MFDataUS(pDataCaixa) & "' THEN SUM(Valor)")
            woSQLBuilder.AppendLine("				END, 0) AS Entradas,")
        Else
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("				WHEN  aReceber.DataPagamento = '" & MFDataUS(pDataCaixa) & "' THEN SUM(Valor)")
            woSQLBuilder.AppendLine("			END, 0) AS Recebimentos,")
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("					WHEN  aReceber.DataEmissao = '" & MFDataUS(pDataCaixa) & "' THEN SUM(Valor)")
            woSQLBuilder.AppendLine("				END, 0) AS Entradas,")
        End If
        woSQLBuilder.AppendLine("	0 AS Devolucao")
        woSQLBuilder.AppendLine("			FROM aReceber")
        woSQLBuilder.AppendLine("			INNER JOIN TipoDocumento")
        woSQLBuilder.AppendLine("				ON TipoDocumento.CodTipoDocumento = aReceber.CodTipoDocumento")
        woSQLBuilder.AppendLine("			GROUP BY	TipoDocumento.InativoSN,")
        woSQLBuilder.AppendLine("						TipoDocumento.CodTipoDocumento,")
        woSQLBuilder.AppendLine("						aReceber.DataPagamento,")
        woSQLBuilder.AppendLine("						aReceber.DataEmissao UNION ALL (SELECT")
        woSQLBuilder.AppendLine("				0 AS SaldoAnterior,")
        woSQLBuilder.AppendLine("				0 AS Recebimentos,")
        woSQLBuilder.AppendLine("				0 AS Entradas,")
        woSQLBuilder.AppendLine("				SUM(Quantidade * PrecoUnitario) AS Devolucao")
        woSQLBuilder.AppendLine("			FROM CnsVendasRefPeriodo")
        woSQLBuilder.AppendLine("			WHERE DataMovimento = '" & MFDataUS(pDataCaixa) & "' AND TipoRegistro = 'D')")
        woSQLBuilder.AppendLine(" UNION ALL (")
        woSQLBuilder.AppendLine("				SELECT")
        woSQLBuilder.AppendLine("					ISNULL(SaldoCaixaGMil.SaldoaReceber, 0) AS SaldoAnterior,")
        woSQLBuilder.AppendLine("					ISNULL(0, 0) AS Recebimentos,")
        woSQLBuilder.AppendLine("					ISNULL(0, 0) AS Entradas,")
        woSQLBuilder.AppendLine("					ISNULL(0, 0) AS Devolucao")
        woSQLBuilder.AppendLine("				FROM SaldoCaixaGMil")
        woSQLBuilder.AppendLine("				WHERE DataCaixa = '" & MFDataUS(CDate(pDataCaixa).AddDays(-1)) & "') ")
        woSQLBuilder.AppendLine("			)AS TcnsDuplicatas")

        dtDuplicatas = woERP.dbADO.DataTable(woSQLBuilder.ToString())
        woDuplicatas.DataSource = dtDuplicatas
        woOutrasEntradas.xrDuplicatas.ReportSource = woDuplicatas

        'inativos
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsInativos.RecInativos),0) AS RecInativos,")
        woSQLBuilder.AppendLine("	ISNULL(SUM(TcnsInativos.RecebimentosChequeInativos),0) AS RecebimentosChequeInativos")
        woSQLBuilder.AppendLine("FROM (SELECT")
        If Not MFEmpty(DocumentoRecebimentoInativo) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("						WHEN TipoDocumento.CodTipoDocumento IN (" & DocumentoRecebimentoInativo & ")  THEN SUM(Valor)")
            woSQLBuilder.AppendLine("					END, 0) AS RecInativos,")
        Else
            woSQLBuilder.AppendLine(" ISNULL(SUM(Valor),0) AS RecInativos,")
        End If
       
        If Not MFEmpty(TipoDocumentoChequeInativo) Then
            woSQLBuilder.AppendLine("	ISNULL(CASE")
            woSQLBuilder.AppendLine("									WHEN TipoDocumento.CodTipoDocumento IN (" & TipoDocumentoChequeInativo & ")  THEN SUM(valor)")
            woSQLBuilder.AppendLine("								END, 0) AS RecebimentosChequeInativos")
        Else
            woSQLBuilder.AppendLine(" ISNULL(SUM(valor),0)  AS RecebimentosChequeInativos")
        End If
        woSQLBuilder.AppendLine("							FROM aReceber")
        woSQLBuilder.AppendLine("							INNER JOIN TipoDocumento")
        woSQLBuilder.AppendLine("								ON TipoDocumento.CodTipoDocumento = aReceber.CodTipoDocumento")
        woSQLBuilder.AppendLine("							WHERE DataPagamento <= '" & MFDataUS(pDataCaixa) & "'")
        woSQLBuilder.AppendLine("							GROUP BY	TipoDocumento.InativoSN,")
        woSQLBuilder.AppendLine("										TipoDocumento.CodTipoDocumento)")
        woSQLBuilder.AppendLine("							AS TcnsInativos")

        dtInativo = woERP.dbADO.DataTable(woSQLBuilder.ToString())
        woInativos.DataSource = dtInativo
        woOutrasEntradas.xrInativos.ReportSource = woInativos
        '''''''Outras Entradas

        '''''''Caixa
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT")
        woSQLBuilder.AppendLine("CASE")
        woSQLBuilder.AppendLine("			WHEN MovimentoCaixaBanco.OrIntegracao = 'rec' THEN MovimentoCaixaBanco.Historico ELSE CASE")
        woSQLBuilder.AppendLine("				WHEN MovimentoCaixaBanco.CodClasse = '' THEN MovimentoCaixaBanco.Historico ELSE ClasseFinanceira.CodContab + ' - ' + ClasseFinanceira.NomeClasse")
        woSQLBuilder.AppendLine("			END")
        woSQLBuilder.AppendLine("		END AS Descricao,")
        woSQLBuilder.AppendLine("		MovimentoCaixaBanco.Valor")
        woSQLBuilder.AppendLine("FROM ClasseFinanceira")
        woSQLBuilder.AppendLine("RIGHT JOIN MovimentoCaixaBanco")
        woSQLBuilder.AppendLine("	ON (ClasseFinanceira.CodClasse = MovimentoCaixaBanco.CodClasse)")
        woSQLBuilder.AppendLine("WHERE MovimentoCaixaBanco.TipoMovimento = 'P' ")
        woSQLBuilder.AppendLine(" AND MovimentoCaixaBanco.DataBaixa = '" & MFDataUS(pDataCaixa) & "'")

        dtCaixa = woERP.dbADO.DataTable(woSQLBuilder.ToString())
        '''''''Caixa

        '''''''Banco
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT")
        woSQLBuilder.AppendLine("CASE")
        woSQLBuilder.AppendLine("			WHEN MovimentoCaixaBanco.OrIntegracao = 'rec' THEN MovimentoCaixaBanco.Historico ELSE CASE")
        woSQLBuilder.AppendLine("				WHEN MovimentoCaixaBanco.CodClasse = '' THEN MovimentoCaixaBanco.Historico ELSE ClasseFinanceira.CodContab + ' - ' + ClasseFinanceira.NomeClasse")
        woSQLBuilder.AppendLine("			END")
        woSQLBuilder.AppendLine("		END AS Descricao,")
        woSQLBuilder.AppendLine("		MovimentoCaixaBanco.Valor")
        woSQLBuilder.AppendLine("FROM ClasseFinanceira")
        woSQLBuilder.AppendLine("RIGHT JOIN MovimentoCaixaBanco")
        woSQLBuilder.AppendLine("	ON (ClasseFinanceira.CodClasse = MovimentoCaixaBanco.CodClasse)")
        woSQLBuilder.AppendLine("WHERE MovimentoCaixaBanco.TipoMovimento = 'S' ")
        woSQLBuilder.AppendLine(" AND MovimentoCaixaBanco.DataBaixa = '" & MFDataUS(pDataCaixa) & "'")

        dtBanco = woERP.dbADO.DataTable(woSQLBuilder.ToString())

        '''''''BANCO

        '''''CAIXABANCO''
        Dim woRow As DataRow
        If dtCaixa.Rows.Count > dtBanco.Rows.Count Then
            For i = 1 To (dtCaixa.Rows.Count - dtBanco.Rows.Count)
                woRow = dtBanco.NewRow()
                dtBanco.Rows.Add(woRow)
            Next
        ElseIf dtBanco.Rows.Count > dtCaixa.Rows.Count Then
            For i = 1 To (dtBanco.Rows.Count - dtCaixa.Rows.Count)
                woRow = dtCaixa.NewRow()
                dtCaixa.Rows.Add(woRow)
            Next
        End If

        woCaixa.DataSource = dtCaixa
        woBanco.DataSource = dtBanco
        woCaixaBanco.xrCaixa.ReportSource = woCaixa
        woCaixaBanco.xrBanco.ReportSource = woBanco
     
        '''''CAIXABANCO''


        '''''''ResumoCaixa
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("ISNULL(SUM(TcnsResumoCaixa.Dinheiro),0) AS Dinheiro,")
        woSQLBuilder.AppendLine("ISNULL(SUM(TcnsResumoCaixa.Cartao),0) AS Cartao,")
        woSQLBuilder.AppendLine("ISNULL(SUM(TcnsResumoCaixa.Cheque),0) AS Cheque,")
        woSQLBuilder.AppendLine("ISNULL(SUM(TcnsResumoCaixa.ChequeDevolvido),0) AS ChequeDevolvido,")
        woSQLBuilder.AppendLine("ISNULL(SUM(TcnsResumoCaixa.ValeFuncionario),0) AS ValeFuncionario")
        woSQLBuilder.AppendLine("FROM (")
        woSQLBuilder.AppendLine("SELECT")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN FechamentoGMil.CodContaClasse ='910.3' THEN FechamentoGMil.ValorFechamento END,0) AS Dinheiro,")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN FechamentoGMil.CodContaClasse ='9.42' THEN FechamentoGMil.ValorFechamento END,0) AS Cartao,")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN FechamentoGMil.CodContaClasse ='9.62' THEN FechamentoGMil.ValorFechamento END,0) AS Cheque,")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN FechamentoGMil.CodContaClasse ='9.72' THEN FechamentoGMil.ValorFechamento END,0) AS ChequeDevolvido,")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN FechamentoGMil.CodContaClasse ='9.82' THEN FechamentoGMil.ValorFechamento END,0) AS ValeFuncionario")
        woSQLBuilder.AppendLine("FROM FechamentoGMil")
        woSQLBuilder.AppendLine("WHERE FechamentoGMil.DataLancamento = '" & MFDataUS(pDataCaixa) & "' AND FechamentoGMil.CodEmpresa = " & woERP.Configuracao.Empresa.Codigo & " AND LEFT(CodContaClasse, 1) = '9'")
        woSQLBuilder.AppendLine("UNION ALL (SELECT")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN ClasseFinanceira.CodAuxiliar ='910.3' THEN aPagar.ValorPago END,0) AS Dinheiro,")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN ClasseFinanceira.CodAuxiliar ='9.42' THEN aPagar.ValorPago END,0) AS Cartao,")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN ClasseFinanceira.CodAuxiliar ='9.62' THEN aPagar.ValorPago END,0) AS Cheque,")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN ClasseFinanceira.CodAuxiliar ='9.72' THEN aPagar.ValorPago END,0) AS ChequeDevolvido,")
        woSQLBuilder.AppendLine("	isnull(CASE WHEN ClasseFinanceira.CodAuxiliar ='9.82' THEN aPagar.ValorPago END,0) AS ValeFuncionario")
        woSQLBuilder.AppendLine("	FROM aPagar")
        woSQLBuilder.AppendLine("INNER JOIN ClasseFinanceira")
        woSQLBuilder.AppendLine("	ON (aPagar.CodClasse = ClasseFinanceira.CodClasse)")
        woSQLBuilder.AppendLine("INNER JOIN TipoDocumento")
        woSQLBuilder.AppendLine("	ON (aPagar.CodTipoDocumento = TipoDocumento.CodTipoDocumento)")
        woSQLBuilder.AppendLine("WHERE aPagar.DataPagamento = '" & MFDataUS(pDataCaixa) & "' AND aPagar.CodEmpresa = " & woERP.Configuracao.Empresa.Codigo & " AND aPagar.Situacao = '2' AND LEFT(ClasseFinanceira.CodAuxiliar, 1) = '9')")
        woSQLBuilder.AppendLine(") AS TcnsResumoCaixa")

        dtResumoCaixa = woERP.dbADO.DataTable(woSQLBuilder.ToString())
        woResumoCaixa.lbTroco.Text = String.Format("{0:N2}", (MFValorTotalOutrasEntradas() - MFValorTotalResumoCaixa()))
        woResumoCaixa.DataSource = dtResumoCaixa
        '''''''ResumoCaixa

        '''''''Observacao
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT")
        woSQLBuilder.AppendLine(" * ")
        woSQLBuilder.AppendLine("FROM CnsNotasDevolvidasNotasDescontos")
        woSQLBuilder.AppendLine("WHERE DataMovimento = '" & MFDataUS(pDataCaixa) & "'")
        dtObservacao = woERP.dbADO.DataTable(woSQLBuilder.ToString())

        MFObservacao()
        '''''''Observacao

        '' Demonstrativo caixa
        Me.xrVendas.ReportSource = woVendas
        Me.xrOutrasEntradas.ReportSource = woOutrasEntradas
        Me.xrCaixaBanco.ReportSource = woCaixaBanco
        Me.xrResumoCaixa.ReportSource = woResumoCaixa



        ''verifica se o caminho existe e pega a imagem.
        'If IO.File.Exists(dtTabelaNotaSaida.Rows(0)("LogoEmpresa")) Then
        'DirectCast(woReportDemonstrativoCaixa.Report.FindControl("imgLogo", True), XRPictureBox).Image = System.Drawing.Image.FromFile(dtTabelaNotaSaida.Rows(0)("LogoEmpresa"))
        'End If

        Me.ShowPreview()
    End Sub

    Private Function MFValorTotalOutrasEntradas() As Decimal
        Dim wdValorTotal As Decimal = 0
        For Each woRow In dtOutrasEntradas.Rows
            wdValorTotal += MFFormatarMoeda((woRow("Recebimentos") + woRow("JurosDuplicata") + woRow("RecInativos") + woRow("JurosInativos") + woRow("RecebimentosChequeInativos") + woRow("SaldoAnterior") + MFVal(PrimeiroValor) + MFVal(SegundoValor) + MFVal(SobraCaixa) + MFVal(Emprestimo)) - woRow("DescInativos"), 2)
        Next
        Return wdValorTotal
    End Function
    Private Function MFValorTotalResumoCaixa() As Decimal
        Dim wdValorTotal As Decimal = 0
        For Each woRow In dtResumoCaixa.Rows
            wdValorTotal += MFFormatarMoeda((woRow("Dinheiro") + woRow("Cartao") + woRow("Cheque") + woRow("ChequeDevolvido") + woRow("ValeFuncionario")), 2)
        Next
        Return wdValorTotal
    End Function

    Private Sub MFObservacao()
        Dim wsNotaDevolucao As String = String.Empty
        Dim wsNotaDesconto As String = String.Empty
        Dim woObservacaoBuilder As New System.Text.StringBuilder

        For Each woRow In dtObservacao.Rows

            If Not MFEmpty(woRow("NotasDevolvidas")) Then
                If Not MFEmpty(wsNotaDevolucao) Then
                    wsNotaDevolucao += wsNotaDevolucao & " - " & woRow("NotasDevolvidas")
                Else
                    wsNotaDevolucao += woRow("NotasDevolvidas")
                End If
            End If

            If Not MFEmpty(woRow("NotasDesconto")) Then
                If Not MFEmpty(wsNotaDesconto) Then
                    wsNotaDesconto += wsNotaDesconto & " - " & woRow("NotasDesconto")
                Else
                    wsNotaDesconto += woRow("NotasDesconto")
                End If
            End If

        Next

        woObservacaoBuilder.AppendLine("Notas devolvidas: " & wsNotaDevolucao)
        woObservacaoBuilder.AppendLine("Notas desconto: " & wsNotaDesconto)
        woObservacaoBuilder.AppendLine(Me.Observacao)

        Me.lbObservacao.Text = woObservacaoBuilder.ToString()
    End Sub

End Class