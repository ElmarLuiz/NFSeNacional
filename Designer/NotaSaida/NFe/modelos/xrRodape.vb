Imports CEOSoftware.Util

Public Class xrRodape

    Public Property Danfe As Danfe

    Public Const CNT_MSG_PIS_COFINS_MODELO3 As String = "(*) PRODUTOS COM ALIQUOTAS REDUZIDAS A ZERO CONFORME DECRETO Nº 6426 DE 07 DE ABRIL DE 2008. ART 1 INCISO III. TOTAL R$ "
    Public Const CNT_MSG_PIS_COFINS_MODELO1 As String = "(*) Venda efetuada com suspensão da Contribuição para o PIS/PASEP e da COFINS"

    Public Function PreencherRodape() As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("InscricaoMunicipal")
        waCampos.Add("ValorServicos")
        waCampos.Add("Base_ISS")
        waCampos.Add("Valor_ISS")
        waCampos.Add("Observacao")

        waValores.Add(Danfe.Empresa("InscricaoMunicipal"))
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("ValorServicos").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("ValorServicos").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Base_ISS").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("Base_ISS").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Valor_ISS").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("Valor_ISS").ToString), 2)).ToString)
        waValores.Add(MFObservacaoNota())

        Danfe.PreencherControle(gfRodape.Controls, waCampos, waValores)


        If Danfe.TipoAmbienteNFe = Imprime.Danfe.TipoAmbiente.Homologacao OrElse Danfe.NotaSaida("NFeProtocolo").ToString.Trim = "" Then
            txtSemValorFiscal.Visible = True
        End If

        If Danfe.FormaEmissaoNFe <> Imprime.Danfe.TipoEmissao.Normal Then
            txtMensagemContingencia.Visible = True
            txtMensagemContingencia.Text = Danfe.MensagemContingencia(Danfe.FormaEmissaoNFe)
        End If

        Return True
    End Function

    Private Function MFObservacaoNota() As String
        Dim wsObs As New System.Text.StringBuilder
        Dim wsVencimentos As String = ""
        Dim wsOrcamentos As String = ""
        Dim wsComprador As String = ""

        If MFAt(Danfe.CNT_CFOP_COBERTURA, Microsoft.VisualBasic.Left(Danfe.NotaSaida("CodFiscal").ToString, 4)) >= 0 Then
            wsObs.AppendLine(Danfe.ObterDadosCupomNotaCobertura())
        End If

        If Not MFEmpty(Danfe.Empresa("NumeroMD5PDV").ToString) Then
            wsObs.AppendLine("MD5: " & Danfe.Empresa("NumeroMD5PDV").ToString & " \ ")
        End If

        If Danfe.NaoDestacarIPI AndAlso MFVal(Danfe.NotaSaida("Valor_IPI").ToString) > 0 Then
            wsObs.Append("Valor do IPI: " & MFFormatarMoeda(MFVal(Danfe.NotaSaida("Valor_IPI").ToString), 2) & "    ")
        End If

        wsObs.Append(IIf(Danfe.NotaSaida("NumPedido").ToString.Trim <> "", "Pedido: " & Danfe.NotaSaida("NumPedido").ToString & Space(10), "").ToString)
        wsObs.Append(IIf(MFVal(Danfe.NotaSaida("CodCarga").ToString) > 0, "Carga: " & Danfe.NotaSaida("CodCarga").ToString & Space(10), "").ToString)
        wsObs.Append(IIf(Danfe.NotaSaida("CodVendedor").ToString.Trim <> "", "Vendedor: " & Danfe.NotaSaida("CodVendedor").ToString & Space(10), "").ToString)
        wsObs.Append(IIf(Danfe.NotaSaida("CodRegiao").ToString.Trim <> "", "Região: " & Danfe.NotaSaida("CodRegiao").ToString & Space(10), "").ToString)

        If Danfe.NotaSaida("STUFNaoDestacarDANFE").ToString.Contains(Danfe.NotaSaida("Estado").ToString) AndAlso Danfe.NotaSaida("Base_Substituicao").ToString.Trim <> "" AndAlso Danfe.NotaSaida("Valor_Substituicao").ToString.Trim <> "" AndAlso Not CBool(Danfe.NotaSaida("NaoSomarSubstTotalNF").ToString) Then
            wsObs.Append(vbCrLf)
            wsObs.Append("Base de Cálculo ICMS ST: R$ " & MFFormatarMoeda(MFVal(Danfe.NotaSaida("Base_Substituicao").ToString), 2) & Space(10))
            wsObs.Append("Valor ICMS ST: R$ : R$ " & MFFormatarMoeda(MFVal(Danfe.NotaSaida("Valor_Substituicao").ToString), 2) & Space(10))
        End If

        If Not CBool(Danfe.NotaSaida("NFComplementarSN")) AndAlso Danfe.NotaSaida("CodEndereco").ToString <> "0" AndAlso Danfe.ClienteEnderecoAdicional IsNot Nothing Then
            wsObs.Append(vbCrLf)
            wsObs.Append("Entrega: ")
            wsObs.Append(Danfe.ClienteEnderecoAdicional("Endereco") & ", " & Danfe.ClienteEnderecoAdicional("NumeroEnd") & ", " & Danfe.ClienteEnderecoAdicional("Bairro") & " - " & Danfe.ClienteEnderecoAdicional("Cidade") & "/" & Danfe.ClienteEnderecoAdicional("Estado"))
        End If

        If Danfe.DANFEImprimirPortador AndAlso Danfe.NotaSaida IsNot Nothing Then
            wsObs.Append(vbCrLf & "Portador: " & Danfe.NotaSaida("NomePortador").ToString & Space(10))
        End If
        If Danfe.DANFEImprimirTipoDocumento AndAlso Danfe.NotaSaida IsNot Nothing Then
            wsObs.Append("TipoDocumento: " & Danfe.NotaSaida("NomeTipoDocumento").ToString & Space(10))
        End If
        If Danfe.DANFEImprimirPontoReferencia Then
            If Danfe.NotaSaida("CodEndereco") <> "0" AndAlso Danfe.ClienteEnderecoAdicional IsNot Nothing Then
                wsObs.Append(vbCrLf & "Referência: " & Danfe.ClienteEnderecoAdicional("PontoReferencia").ToString)
            ElseIf Not MFEmpty(Danfe.NotaSaida("PontoReferencia").ToString) Then
                wsObs.Append(vbCrLf & "Referência: " & Danfe.NotaSaida("PontoReferencia").ToString)
            End If
        End If

        If Danfe.ICImprimirCondicaoPagamento Then
            wsObs.Append(vbCrLf & "Cond. Pagto: " & Danfe.NotaSaida("NomeCondicao").ToString)
        End If

        wsOrcamentos = Danfe.Orcamentos()
        If Danfe.ICImprimirOrcamento AndAlso Not MFEmpty(wsOrcamentos) Then
            wsObs.Append(vbCrLf & "Orçamento(s): " & wsOrcamentos)
        End If

        If Danfe.ICImprimirComprador AndAlso wsOrcamentos <> "" Then
            wsComprador = Danfe.Comprador(wsOrcamentos)
            If Not MFEmpty(wsComprador) Then
                wsObs.Append(vbCrLf & "Comprador: " & wsComprador)
            End If
        End If

        If Danfe.DANFEImprimirNomeFantasia AndAlso Danfe.NotaSaida("TipoPessoa").ToString = "J" Then
            wsObs.Append(vbCrLf & "Nome Cliente: " & Danfe.NotaSaida("NomeCliente").ToString)
        End If

        If MFVal(Danfe.Empresa("AliqICMReceitaAnual").ToString) > 0 Then
            Dim wbPossuiInscEstatual As Boolean = Not MFEmpty(woERP.dbADO.ValorCampoString("Select CodCliente from Clientes where CodCliente = '" & Danfe.CodCliente & "' and TipoPessoa = 'J' and Len(Rtrim('" & Danfe.NotaSaida("Inscricao_RG").ToString & "')) > 0 And Not UPPER('" & Danfe.NotaSaida("Inscricao_RG").ToString & "') Like 'ISEN%'"))
            Dim wdlValorProdsMsgCredito As Double = woERP.dbADO.ValorCampoNumerico("Select Sum(CASE WHEN CalculaTotalPorPesoSN <> 0 Then Round((PesoLiquido * PrecoUnitario) - ((PesoLiquido * PrecoUnitario) * PercentualDesconto / 100),2) ELSE Round((Quantidade * PrecoUnitario) - ((Quantidade * PrecoUnitario) * PercentualDesconto / 100),2) END) as TotalTributado From MovimentoEstoque where Numero = '" & Danfe.Numero & "' and CodEmpresa = " & Danfe.CodEmpresa & " and TipoOrigem = 'S' and Right(SituacaoTributaria,2) = '00'")
            Dim wdlCredICMSSN As Double = (MFVal(Danfe.Empresa("AliqICMReceitaAnual").ToString) / 100) * wdlValorProdsMsgCredito
            wsObs.Append(vbCrLf & "Permite o aproveitamento do crédito de icms no valor de R$ " & MFFormatarMoeda(wdlCredICMSSN, 2) & "; correspondente a aliquota de " & MFFormatarMoeda(MFVal(Danfe.Empresa("AliqICMReceitaAnual").ToString), 2) & "%, nos termos do Art. 23 da LC 123")
        End If

        If Danfe.NotaSaida("Observacao").ToString.Trim <> "" Then
            wsObs.Append(vbCrLf & Danfe.NotaSaida("Observacao").ToString.Replace(Chr(13), " ").Replace(Chr(10), " "))
        End If
        If Danfe.NotaSaida("RefPedidoCliente").ToString.Trim <> "" Then
            wsObs.Append(vbCrLf & "Nº Referência Cliente" & Danfe.NotaSaida("RefPedidoCliente").ToString)
        End If

        If Danfe.DANFEMsgPISCOFINS AndAlso Danfe.ValorIsentoProdutos > 0 Then
            If Danfe.ModeloDANFE = 3 Then
                wsObs.Append(vbCrLf & CNT_MSG_PIS_COFINS_MODELO3 & Danfe.ValorIsentoProdutos)
            Else
                wsObs.Append(vbCrLf & CNT_MSG_PIS_COFINS_MODELO1)
            End If
        End If

        If Danfe.FormaEmissaoNFe <> Imprime.Danfe.TipoEmissao.Normal Then 'Modo de Contingencia
            If Danfe.ContingenciaDataHora <> csDataVazia Then
                wsObs.Append(vbCrLf & "Horário: " & Danfe.ContingenciaDataHora)
            End If
            If Not MFEmpty(Danfe.ContingenciaMotivo) Then
                wsObs.Append(IIf(Danfe.ContingenciaDataHora <> csDataVazia, " ", vbCrLf) & "Motivo: " & Danfe.ContingenciaMotivo)
            End If
        End If

        Return wsObs.ToString
    End Function
End Class