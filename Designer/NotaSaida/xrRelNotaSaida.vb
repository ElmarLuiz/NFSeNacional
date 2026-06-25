Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports CEOSoftware.ADO
Imports System.Data
Imports CEOSoftware.ERP.Forms

Public Class xrRelNotaSaida

    Private dtTabelaNotaSaida As New DataTable
    Private dtTabelaMovimentoEstoque As New DataTable
    Private dtTabelaFormaPgamento As New DataTable
    Private dtTabelaTitulos As New DataTable
    Private woRelNotaSaida_Produtos As New xrRelNotaSaida_Produtos
    Private woRelNotaSaida_FormaPagamento As New xrRelNotaSaida_FormaPagamento
    Private woRelNotaSaida_Titulos As New xrRelNotaSaida_Titulos

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        Dim wsTag, wsFormat As String

        For b As Integer = 0 To (Me.Bands.Count - 1)
            If Me.Bands(b).GetType.ToString = "DevExpress.XtraReports.UI.GroupHeaderBand" Then
                Dim GhBand As New GroupHeaderBand()
                Dim groupField As New GroupField()

                wsTag = Me.Bands(b).Tag

                If wsTag.Trim.Length > 0 Then
                    GhBand = Me.Bands(b)
                    ' Set its field name.
                    groupField.FieldName = wsTag
                    GhBand.GroupFields.Add(groupField)

                    Report.Bands.Add(GhBand)
                End If
            End If

            For i As Integer = 0 To (Me.Bands(b).Controls.Count - 1)
                Dim wiInd As Short = Me.Bands(b).Controls(i).Tag.ToString.IndexOf("|")

                wsTag = ""
                wsFormat = ""

                If wiInd < 0 Then
                    If Me.Bands(b).Controls(i).ToString = "DevExpress.XtraReports.UI.XRLabel" Then
                        wsTag = Me.Bands(b).Controls(i).Tag
                    ElseIf Me.Bands(b).Controls(i).ToString = "DevExpress.XtraReports.UI.XRPanel" Then

                        For x As Integer = 0 To (Me.Bands(b).Controls(i).Controls.Count - 1)
                            Dim wiIndc As Short = Me.Bands(b).Controls(i).Controls(x).Tag.ToString.IndexOf("|")

                            If wiIndc < 0 Then
                                wsTag = Me.Bands(b).Controls(i).Controls(x).Tag
                            Else
                                If wiIndc > 0 Then
                                    wsTag = Me.Bands(b).Controls(i).Controls(x).Tag.ToString.Substring(0, wiIndc)
                                    wsFormat = "{0:" & Me.Bands(b).Controls(i).Controls(x).Tag.ToString.Substring(wiIndc + 1, Me.Bands(b).Controls(i).Controls(x).Tag.ToString.Length - wiIndc - 1) & "}"
                                Else
                                    wsFormat = "{0:" & Me.Bands(b).Controls(i).Controls(x).Tag.ToString.Substring(1) & "}"
                                End If
                            End If

                            If wsTag.Trim.Length > 0 Then
                                Me.Bands(b).Controls(i).Controls(x).DataBindings.Add("Text", Me.DataSource, wsTag, wsFormat)
                            End If
                        Next

                    End If
                Else
                    If wiInd > 0 Then
                        wsTag = Me.Bands(b).Controls(i).Tag.ToString.Substring(0, wiInd)
                        wsFormat = "{0:" & Me.Bands(b).Controls(i).Tag.ToString.Substring(wiInd + 1, Me.Bands(b).Controls(i).Tag.ToString.Length - wiInd - 1) & "}"
                    Else
                        wsFormat = "{0:" & Me.Bands(b).Controls(i).Tag.ToString.Substring(1) & "}"
                    End If
                End If

                If wsTag.Trim.Length > 0 Then
                    Me.Bands(b).Controls(i).DataBindings.Add("Text", Me.DataSource, wsTag, wsFormat)
                End If
            Next
        Next


        GroupHeader1.GroupFields.Add(New GroupField("Numero"))
        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Public Sub Imprime(ByVal pSerie As String, ByVal pNumero As String, ByVal DataInicio As String, ByVal DataTermino As String, ByVal CodClientes As String, ByVal pCodEmpresa As Integer)
        Dim woSQLBuilder As New System.Text.StringBuilder

        Dim woSQL As New SQL

        Dim wsFiltro As String = MFFiltro(pSerie, pNumero, DataInicio, DataTermino, CodClientes, pCodEmpresa)

        '*************** Nota Saida ***************
        woSQLBuilder.Clear()
        woSQLBuilder.AppendLine("SELECT ")
        woSQLBuilder.AppendLine("	Empresas.NomeEmpresa AS NomeEmpresa  ")
        woSQLBuilder.AppendLine("   ,Empresas.RazaoSocial AS RazaoSocialEmpresa ")
        woSQLBuilder.AppendLine("   ,(Empresas.Endereco + ' - ' + Empresas.NumeroEnd) AS EnderecoEmpresa ")
        woSQLBuilder.AppendLine("   ,Empresas.Bairro ")
        woSQLBuilder.AppendLine("   ,Empresas.Cidade ")
        woSQLBuilder.AppendLine("   ,Empresas.Estado ")
        woSQLBuilder.AppendLine("   ,Empresas.Cep ")
        woSQLBuilder.AppendLine("   ,Empresas.Telefone1 AS TelEmpresa ")
        woSQLBuilder.AppendLine("   ,Clientes.NomeCliente ")
        woSQLBuilder.AppendLine("   ,Clientes.CGC_CPF ")
        woSQLBuilder.AppendLine("   ,Clientes.Inscricao_RG ")
        woSQLBuilder.AppendLine("   ,Clientes.InscricaoMunicipal ")
        woSQLBuilder.AppendLine("   ,Clientes.Endereco AS EnderecoClientes ")
        woSQLBuilder.AppendLine("   ,Clientes.NumeroEnd AS NumeroEndClientes ")
        woSQLBuilder.AppendLine("   ,Clientes.Complemento AS ComplementoClientes ")
        woSQLBuilder.AppendLine("   ,Clientes.Bairro AS BairroCliente ")
        woSQLBuilder.AppendLine("   ,Clientes.Cep AS CepClientes ")
        woSQLBuilder.AppendLine("   ,Clientes.Cidade AS CidadeClientes ")
        woSQLBuilder.AppendLine("   ,Clientes.Estado AS EstadoClientes ")
        woSQLBuilder.AppendLine("   ,Clientes.Telefone1 AS Telefone1Clientes ")
        woSQLBuilder.AppendLine("   ,Clientes.PontoReferencia ")
        woSQLBuilder.AppendLine("   ,NotaSaida.CodEmpresa ")
        woSQLBuilder.AppendLine("   ,NotaSaida.Numero ")
        woSQLBuilder.AppendLine("   ,NotaSaida.DataEmissao ")
        woSQLBuilder.AppendLine("   ,NotaSaida.ValorNota AS ValorNota ")
        woSQLBuilder.AppendLine("   ,NotaSaida.TotalDesconto ")
        woSQLBuilder.AppendLine("   ,NotaSaida.ValorAcrescimo ")
        woSQLBuilder.AppendLine("   ,NotaSaidaAdicionais.ObservacaoNF ")
        woSQLBuilder.AppendLine("   ,SerieNotaFiscal.ECFMsgPadrao ")
        woSQLBuilder.AppendLine("   ,NaturezaOperacao.NomeNatureza ")
        woSQLBuilder.AppendLine("   ,Vendedores.CodVendedor ")
        woSQLBuilder.AppendLine("   ,Vendedores.NomeVendedor ")
        woSQLBuilder.AppendLine(" FROM NotaSaida ")
        woSQLBuilder.AppendLine(" INNER JOIN NaturezaOperacao ON (NaturezaOperacao.CodFiscal = NotaSaida.CodFiscal)")
        woSQLBuilder.AppendLine(" INNER JOIN NotaSaidaAdicionais ON (NotaSaidaAdicionais.Numero = NotaSaida.Numero and NotaSaidaAdicionais.CodEmpresa = NotaSaida.CodEmpresa)")
        woSQLBuilder.AppendLine(" INNER JOIN Clientes ON (Clientes.CodCliente = NotaSaida.CodCliente)")
        woSQLBuilder.AppendLine(" INNER JOIN Empresas ON (Empresas.CodEmpresa = NotaSaida.CodEmpresa)")
        woSQLBuilder.AppendLine(" INNER JOIN SerieNotaFiscal ON (SerieNotaFiscal.Serie = NotaSaida.Serie and SerieNotaFiscal.CodEmpresa = NotaSaida.CodEmpresa)")
        woSQLBuilder.AppendLine(" INNER JOIN Vendedores ON (Vendedores.CodVendedor = NotaSaida.CodVendedor)")
        woSQLBuilder.AppendLine(" WHERE " & wsFiltro & " ")

        dtTabelaNotaSaida = woERP.dbADO.DataTable(woSQLBuilder.ToString)

        If dtTabelaNotaSaida.Rows.Count = 0 Then
            fMensagens.AddMensagem(msgTipo.msgErro, "Não foram encontradas notas com os filtros informados.")
            Exit Sub
        End If

        Me.DataSource = dtTabelaNotaSaida
        '*************** Nota Saida ***************

        Me.ShowPreviewDialog()
    End Sub

    Private Sub lbAcrescimo_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbAcrescimo.BeforePrint
        lbAcrescimo.Text = If(GetCurrentRow() IsNot Nothing, String.Format("{0:N2}", GetCurrentRow().Row("ValorAcrescimo")), String.Empty)
    End Sub

    Private Sub lbDesconto_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbDesconto.BeforePrint
        lbDesconto.Text = If(GetCurrentRow() IsNot Nothing, String.Format("{0:N2}", GetCurrentRow().Row("TotalDesconto")), String.Empty)
    End Sub

    Private Function MFFiltro(ByVal pSerie As String, ByVal pNumero As String, ByVal DataInicio As String, ByVal DataTermino As String, ByVal CodClientes As String, ByVal pCodEmpresa As Integer) As String

        Dim woFiltro As New System.Text.StringBuilder

        woFiltro.Append(" NotaSaida.Situacao ='F' and NotaSaida.CodEmpresa = " & pCodEmpresa & " And NotaSaida.Serie = '" & pSerie & "' ")

        If Not MFEmpty(DataInicio) And Not MFEmpty(DataTermino) Then
            woFiltro.Append(" And NotaSaida.DataEmissao BETWEEN  '" & MFDataUS(DataInicio) & "' and '" & MFDataUS(DataTermino) & "'")
        End If

        If Not MFEmpty(CodClientes) Then
            woFiltro.Append(" And Clientes.CodCliente in (" & CodClientes & ")")
        End If

        If Not MFEmpty(pNumero) Then
            woFiltro.Append(" And NotaSaida.Numero in (" & pNumero & ")")
        End If

        woFiltro.Append(" order by NotaSaida.DataEmissao, NotaSaida.Numero")

        Return woFiltro.ToString

    End Function

    Private Sub GroupFooter1_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles GroupFooter1.BeforePrint
        If GetCurrentRow() IsNot Nothing Then
            Dim woSQLBuilder As New System.Text.StringBuilder

            '*************** MovimentoEstoque ***************
            woSQLBuilder.Clear()
            woSQLBuilder.AppendLine("SELECT  ")
            woSQLBuilder.AppendLine("	MovimentoEstoque.CodProduto  ")
            woSQLBuilder.AppendLine("   ,MovimentoEstoque.DescricaoProduto  ")
            woSQLBuilder.AppendLine("   ,MovimentoEstoque.PrecoUnitario  ")
            woSQLBuilder.AppendLine("   ,MovimentoEstoque.TotalProduto  ")
            woSQLBuilder.AppendLine("   ,MovimentoEstoque.Quantidade  ")
            woSQLBuilder.AppendLine("   ,MovimentoEstoque.TotalDesconto AS TotalDesconto  ")
            woSQLBuilder.AppendLine("   ,MovimentoEstoque.ValorAcrescimo AS ValorAcrescimo  ")
            woSQLBuilder.AppendLine(" FROM MovimentoEstoque  ")
            woSQLBuilder.AppendLine(" WHERE MovimentoEstoque.Numero = '" & GetCurrentRow().Row("Numero") & "' ")
            woSQLBuilder.AppendLine(" AND MovimentoEstoque.CodEmpresa = " & GetCurrentRow().Row("CodEmpresa"))
            woSQLBuilder.AppendLine(" AND TipoOrigem in ('P', 'S')")

            dtTabelaMovimentoEstoque = woERP.dbADO.DataTable(woSQLBuilder.ToString)
            woRelNotaSaida_Produtos.DataSource = dtTabelaMovimentoEstoque
            Me.xrProdutos.ReportSource = woRelNotaSaida_Produtos
            '*************** MovimentoEstoque ***************

            '*************** Condição Pagamento ***************
            woSQLBuilder.Clear()
            woSQLBuilder.AppendLine("SELECT ")
            woSQLBuilder.AppendLine("	CASE ")
            woSQLBuilder.AppendLine("		WHEN ISNULL(NotaSaidaCondicaoPagamento.CodCondicao, 0) = 0 THEN (SELECT ")
            woSQLBuilder.AppendLine("					NomeCondicao ")
            woSQLBuilder.AppendLine("				FROM condicaopagamento ")
            woSQLBuilder.AppendLine("				WHERE CodCondicao = notasaida.CodCondicao) ")
            woSQLBuilder.AppendLine("		ELSE (SELECT ")
            woSQLBuilder.AppendLine("					NomeCondicao ")
            woSQLBuilder.AppendLine("				FROM condicaopagamento ")
            woSQLBuilder.AppendLine("				WHERE CodCondicao = NotaSaidaCondicaoPagamento.CodCondicao) ")
            woSQLBuilder.AppendLine("	END AS NomeCondicao ")
            woSQLBuilder.AppendLine("   ,CASE ")
            woSQLBuilder.AppendLine("		WHEN ISNULL(NotaSaidaCondicaoPagamento.CodCondicao, 0) = 0 THEN (NotaSaida.ValorNota) ")
            woSQLBuilder.AppendLine("		ELSE (NotaSaidaCondicaoPagamento.ValorCondicao) ")
            woSQLBuilder.AppendLine("	END AS ValorCondicao ")
            woSQLBuilder.AppendLine("FROM NotaSaidaCondicaoPagamento ")
            woSQLBuilder.AppendLine("RIGHT JOIN NotaSaida ")
            woSQLBuilder.AppendLine("	ON (NotaSaidaCondicaoPagamento.Numero = NotaSaida.Numero) ")
            woSQLBuilder.AppendLine("		AND (NotaSaidaCondicaoPagamento.CodEmpresa = NotaSaida.CodEmpresa) ")
            woSQLBuilder.AppendLine("WHERE NotaSaida.CodEmpresa = " & GetCurrentRow().Row("CodEmpresa") & " ")
            woSQLBuilder.AppendLine("AND NotaSaida.Numero = '" & GetCurrentRow().Row("Numero") & "' ")

            dtTabelaFormaPgamento = woERP.dbADO.DataTable(woSQLBuilder.ToString)
            woRelNotaSaida_FormaPagamento.DataSource = dtTabelaFormaPgamento
            Me.xrFormasPagamento.ReportSource = woRelNotaSaida_FormaPagamento
            '*************** Condição Pagamento ***************

            '*************** Titulos ***************
            woSQLBuilder.Clear()
            woSQLBuilder.AppendLine("SELECT  ")
            woSQLBuilder.AppendLine("	CASE  ")
            woSQLBuilder.AppendLine("		WHEN ISNULL(aReceber.Numero, '') = '' THEN   ")
            woSQLBuilder.AppendLine("		(NotaSaida.Numero)  ")
            woSQLBuilder.AppendLine("		ELSE   ")
            woSQLBuilder.AppendLine("		(aReceber.Numero)  ")
            woSQLBuilder.AppendLine("	END AS Numero,  ")
            woSQLBuilder.AppendLine("		CASE  ")
            woSQLBuilder.AppendLine("		WHEN ISNULL(aReceber.Numero, '') = '' THEN  ")
            woSQLBuilder.AppendLine("		(NotaSaida.ValorNota)  ")
            woSQLBuilder.AppendLine("		ELSE   ")
            woSQLBuilder.AppendLine("		(aReceber.Valor)  ")
            woSQLBuilder.AppendLine("	END AS Valor,  ")
            woSQLBuilder.AppendLine("    		CASE  ")
            woSQLBuilder.AppendLine("		WHEN ISNULL(aReceber.Numero, '') = '' THEN  ")
            woSQLBuilder.AppendLine("		(NotaSaida.DataEmissao)  ")
            woSQLBuilder.AppendLine("		ELSE   ")
            woSQLBuilder.AppendLine("		(aReceber.DataVencimento)  ")
            woSQLBuilder.AppendLine("	END AS DataVencimento  ")
            woSQLBuilder.AppendLine("   FROM aReceber  ")
            woSQLBuilder.AppendLine("RIGHT JOIN NotaSaida  ")
            woSQLBuilder.AppendLine("	ON (aReceber.Numero = NotaSaida.Numero)  ")
            woSQLBuilder.AppendLine("		AND (aReceber.CodEmpresa = NotaSaida.CodEmpresa)  ")
            woSQLBuilder.AppendLine("WHERE NotaSaida.CodEmpresa = " & GetCurrentRow().Row("CodEmpresa") & " ")
            woSQLBuilder.AppendLine("AND NotaSaida.Numero = '" & GetCurrentRow().Row("Numero") & "' ")

            dtTabelaTitulos = woERP.dbADO.DataTable(woSQLBuilder.ToString)
            woRelNotaSaida_Titulos.DataSource = dtTabelaTitulos
            Me.xrTitulos.ReportSource = woRelNotaSaida_Titulos
            '*************** Titulos ***************
        End If
    End Sub
End Class