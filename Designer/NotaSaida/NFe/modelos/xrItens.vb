Imports CEOSoftware.Util
Imports System.Data

Public Class xrItens

    Public Property Danfe As Danfe

    Private wiTamanhoSeparacaoProduto As Integer = 0

    Public Function PreencherItens() As Boolean
        If Danfe.ModeloDANFE = 1 OrElse Danfe.ModeloDANFE = 3 Then
            MFPreencherItensModelo1()
        ElseIf Danfe.ModeloDANFE = 2 Then
            MFPreencherItensModelo2()
        Else
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Modelo " & Danfe.ModeloDANFE & " não implementado", Excecao.ErroTipo.etAviso)
        End If
        Return True
    End Function

    Private Function MFPreencherItensModelo1() As Boolean
        Dim waCampos As List(Of String) = MFCamposModelo1()
        Dim waValores As New List(Of String)
        Dim wsDescricao As String = ""
        Dim wdcTotalProdutoBruto As Decimal = 0
        Dim wsUnidade As String = ""

        MFImprimirRegistroMAPA(tbModelo1Itens, tbModelo1Cabecalho)
        MFImprimirColunaPeso(tbModelo1Itens, tbModelo1Cabecalho)

        For i As Integer = 0 To Danfe.MovimentoEstoque.Rows.Count - 1
            waValores.Clear()

            Dim woRowMovEst As DataRow = Danfe.MovimentoEstoque.Rows(i)

            wsDescricao = MFDescricaoItem(woRowMovEst("NomeOficial").ToString, woRowMovEst("CodFiscalPIS").ToString, MFVal(woRowMovEst("PercentualDesconto").ToString))
            wdcTotalProdutoBruto = MFTotalProdutoBruto(MFVal(woRowMovEst("PrecoUnitario").ToString), MFVal(woRowMovEst("Quantidade").ToString), MFVal(woRowMovEst("PesoLiquido").ToString), woRowMovEst("CalculaTotalPorPesoSN"))
            wsUnidade = IIf(Danfe.TipoDeNota = Imprime.Danfe.TipoNota.Saida, woRowMovEst("UnidadeSaida").ToString, woRowMovEst("Unidade").ToString)

            waValores.Add(woRowMovEst("CodDigitado").ToString)
            waValores.Add(wsDescricao)
            waValores.Add(woRowMovEst("RegistroMAPA").ToString)
            waValores.Add(woRowMovEst("CodNCM").ToString)
            waValores.Add(woRowMovEst("SituacaoTributaria").ToString)
            waValores.Add(woRowMovEst("CodFiscal").ToString)
            waValores.Add(wsUnidade)
            waValores.Add(IIf(MFVal(woRowMovEst("Quantidade").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Quantidade").ToString))).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("PesoLiquido").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("PesoLiquido").ToString))).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("PrecoUnitario").ToString) = 0, " ", MFFormatarMoeda(MFVal(woRowMovEst("PrecoUnitario").ToString), 2)).ToString)
            waValores.Add(IIf(wdcTotalProdutoBruto = 0, " ", MFFormatarMoeda(wdcTotalProdutoBruto, 2)))
            waValores.Add(IIf(MFVal(woRowMovEst("Base_ICM").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Base_ICM").ToString))).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("Valor_ICM").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Valor_ICM").ToString))).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("Valor_IPI").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Valor_IPI").ToString))).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("Aliquota_ICM").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Aliquota_ICM").ToString))).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("Aliquota_IPI").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Aliquota_IPI").ToString))).ToString)

            Danfe.PreencherControle(tbModelo1Itens, waCampos, waValores, CBool(IIf(i = 0, False, True)))
        Next

        Return True
    End Function
    Private Function MFPreencherItensModelo2() As Boolean
        Dim waCampos As List(Of String) = MFCamposModelo2()
        Dim waValores As New List(Of String)
        Dim wsDescricao As String = ""
        Dim wdcPrecoSemDesc As Decimal = 0
        Dim wdcTotalProdutoBruto As Decimal = 0
        Dim wsUnidade As String = ""
        Dim wsQuantidade As String = ""

        MFImprimirColunaPeso(tbModelo2Itens, tbModelo2Cabecalho)

        For i As Integer = 0 To Danfe.MovimentoEstoque.Rows.Count - 1
            waValores.Clear()

            Dim woRowMovEst As DataRow = Danfe.MovimentoEstoque.Rows(i)

            wsDescricao = MFDescricaoItem(woRowMovEst("NomeOficial").ToString, woRowMovEst("CodFiscalPIS").ToString, MFVal(woRowMovEst("PercentualDesconto").ToString))
            wdcPrecoSemDesc = Danfe.ApuraPrecoParaDescontoComercial(MFVal(Danfe.NotaSaida("PercDescontoCom").ToString), MFVal(woRowMovEst("PrecoUnitario").ToString))
            wdcTotalProdutoBruto = MFTotalProdutoBruto(MFVal(woRowMovEst("PrecoUnitario").ToString), MFVal(woRowMovEst("Quantidade").ToString), MFVal(woRowMovEst("PesoLiquido").ToString), woRowMovEst("CalculaTotalPorPesoSN"))
            wsUnidade = IIf(Danfe.TipoDeNota = Imprime.Danfe.TipoNota.Saida, woRowMovEst("UnidadeSaida").ToString, woRowMovEst("Unidade").ToString)
            wsQuantidade = IIf(MFVal(woRowMovEst("Quantidade").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Quantidade").ToString))).ToString

            If woRowMovEst("CalculaTotalPorPesoSN") Then
                If wsUnidade.Trim.ToUpper <> "KG" Then
                    If Not MFEmpty(wsQuantidade) Then
                        wsQuantidade += " " & wsUnidade
                    End If
                End If
                wsUnidade = "KG"
            End If

            waValores.Add(woRowMovEst("CodDigitado").ToString)
            waValores.Add(wsDescricao)
            waValores.Add(woRowMovEst("CodNCM").ToString)
            waValores.Add(woRowMovEst("SituacaoTributaria").ToString)
            waValores.Add(woRowMovEst("CodFiscal").ToString)
            waValores.Add(wsUnidade)
            waValores.Add(wsQuantidade)
            waValores.Add(IIf(MFVal(woRowMovEst("PesoLiquido").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("PesoLiquido").ToString))).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("PrecoUnitario").ToString) = 0, " ", MFFormatarMoeda(MFVal(woRowMovEst("PrecoUnitario").ToString), 2)).ToString)
            waValores.Add(IIf(wdcPrecoSemDesc > 0, MFFormatarMoeda(wdcPrecoSemDesc, 2), ""))
            waValores.Add(IIf(wdcTotalProdutoBruto = 0, " ", MFFormatarMoeda(wdcTotalProdutoBruto, 2)))
            waValores.Add(IIf(MFVal(woRowMovEst("Base_ICM").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Base_ICM").ToString), 2)).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("Valor_ICM").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Valor_ICM").ToString), 2)).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("Valor_IPI").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Valor_IPI").ToString), 2)).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("Aliquota_ICM").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Aliquota_ICM").ToString), 2)).ToString)
            waValores.Add(IIf(MFVal(woRowMovEst("Aliquota_IPI").ToString) = 0, " ", FormataValorSemDecimais(MFVal(woRowMovEst("Aliquota_IPI").ToString), 2)).ToString)

            Danfe.PreencherControle(tbModelo2Itens, waCampos, waValores, CBool(IIf(i = 0, False, True)))
        Next

        Return True
    End Function
    Private Function MFCamposModelo1() As List(Of String)
        Dim waCampos As New List(Of String)

        waCampos.Add("CodProduto")
        waCampos.Add("DescricaoProduto")
        waCampos.Add("RegistroMAPA")
        waCampos.Add("NCM_SH")
        waCampos.Add("CST")
        waCampos.Add("CFOP")
        waCampos.Add("UND")
        waCampos.Add("QUANT")
        waCampos.Add("PESO")
        waCampos.Add("VUNITARIO")
        waCampos.Add("VTOTAL")
        waCampos.Add("BCICMS")
        waCampos.Add("VICMS")
        waCampos.Add("VIPI")
        waCampos.Add("PercICMS")
        waCampos.Add("PercIPI")

        Return waCampos
    End Function
    Private Function MFCamposModelo2() As List(Of String)
        Dim waCampos As New List(Of String)

        waCampos.Add("CodProduto")
        waCampos.Add("DescricaoProduto")
        waCampos.Add("NCM_SH")
        waCampos.Add("CST")
        waCampos.Add("CFOP")
        waCampos.Add("UND")
        waCampos.Add("QUANT")
        waCampos.Add("PESO")
        waCampos.Add("VUNITARIO")
        waCampos.Add("PrecoSemDesconto")
        waCampos.Add("VTOTAL")
        waCampos.Add("BCICMS")
        waCampos.Add("VICMS")
        waCampos.Add("VIPI")
        waCampos.Add("PercICMS")
        waCampos.Add("PercIPI")

        Return waCampos
    End Function
    Private Function MFImprimirRegistroMAPA(poTabela As DevExpress.XtraReports.UI.XRTable, poTabelaCab As DevExpress.XtraReports.UI.XRTable) As Boolean
        If Not Danfe.DANFEImprimirRegMAPA OrElse Danfe.ModeloDANFE = 3 Then
            Dim woRegMapa As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabela, "RegistroMAPA")
            Dim woRegMapaCab As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabelaCab, "RegistroMAPACab")
            Dim woDescricaoProduto As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabela, "DescricaoProduto")
            Dim woDescricaoProdutoCab As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabelaCab, "DescricaoProdutoCab")

            woRegMapa.Visible = False
            woRegMapaCab.Visible = False
            woDescricaoProduto.WidthF += woRegMapa.WidthF
            woDescricaoProdutoCab.WidthF += woRegMapaCab.WidthF
        End If
        Return True
    End Function
    Private Function MFImprimirColunaPeso(poTabela As DevExpress.XtraReports.UI.XRTable, poTabelaCab As DevExpress.XtraReports.UI.XRTable) As Boolean
        If Danfe.DANFENaoImprimirPeso Then
            Dim wiWidthValorUnit As Integer = 0
            Dim wiWidthValorTot As Integer = 0
            Dim wiWidthValorBas As Integer = 0
            Dim wiTotalGanho As Integer = 0
            Dim wiWidthPrecSemDesc As Integer = 0

            Dim woRegPeso As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabela, "Peso")
            Dim woRegPesoCab As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabelaCab, "PesoCab")
            Dim woValorTotal As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabela, "VTOTAL")
            Dim woValorTotalCab As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabelaCab, "VTOTALCab")
            Dim woValorUnitario As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabela, "VUNITARIO")
            Dim woValorUnitarioCab As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabelaCab, "VUNITARIOCab")
            Dim woBaseICMS As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabela, "BCICMS")
            Dim woBaseICMSCab As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabelaCab, "BICMSCab")
            Dim woValorICMS As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabela, "VICMS")
            Dim woValorICMSCab As DevExpress.XtraReports.UI.XRTableCell = Danfe.ObterXrControleTabela(poTabelaCab, "VICMSCab")
            Dim woPrecoSemDesc As DevExpress.XtraReports.UI.XRTableCell = Nothing
            Dim woPrecoSemDescCab As DevExpress.XtraReports.UI.XRTableCell = Nothing

            If Danfe.ModeloDANFE = 2 Then
                woPrecoSemDesc = Danfe.ObterXrControleTabela(poTabela, "PrecoSemDesconto")
                woPrecoSemDescCab = Danfe.ObterXrControleTabela(poTabelaCab, "PrecoSemDescontoCab")
                wiWidthPrecSemDesc = woPrecoSemDesc.WidthF
            End If
            wiWidthValorTot = woValorTotal.WidthF
            wiWidthValorUnit = woValorUnitario.WidthF
            wiWidthValorBas = woBaseICMS.WidthF

            woRegPeso.Visible = False
            woRegPesoCab.Visible = False
            woRegPeso.Width = 0
            woRegPesoCab.Width = 0

            wiTotalGanho = MFRound((woValorUnitario.WidthF - wiWidthValorUnit) / 3, 0, CSTipoArredondamento.Truncar)
            woValorUnitario.WidthF = wiWidthValorUnit
            woValorUnitarioCab.WidthF = wiWidthValorUnit

            If Not woPrecoSemDesc Is Nothing Then
                woPrecoSemDesc.WidthF = wiWidthPrecSemDesc
                woPrecoSemDescCab.WidthF = wiWidthPrecSemDesc
            End If

            woValorTotal.WidthF = wiWidthValorTot + wiTotalGanho
            woValorTotalCab.WidthF = wiWidthValorTot + wiTotalGanho
            woBaseICMS.WidthF = wiWidthValorBas + wiTotalGanho
            woBaseICMSCab.WidthF = wiWidthValorBas + wiTotalGanho
        End If
        Return True
    End Function
    Private Function MFDescricaoItem(psDescricao As String, psCSTPIS_COFINS As String, pdlPercDesc As Decimal) As String
        Dim wsDescricao As String = psDescricao
        Dim woDescricao As DevExpress.XtraReports.UI.XRTableCell = Nothing

        Dim wiTamanhoMaximo As Integer = 0
        If Danfe.DANFEMsgPISCOFINS AndAlso psCSTPIS_COFINS = "09" Then
            wsDescricao = "(*) " & psDescricao
        End If

        If Danfe.ICImprimirDescontoDescricItem Then
            If MFVal(pdlPercDesc) > 0 And Danfe.TipoDeNota = Imprime.Danfe.TipoNota.Saida Then
                woDescricao = Danfe.ObterXrControleTabela(tbModelo1Itens, "DescricaoProduto")
                If Not Danfe.DANFEImprimirDescricaoLinhaDupla Then
                    While TamanhoStringEmPixel(wsDescricao & " - " & MFFormatarMoeda(pdlPercDesc, 2) & " %", tbModelo1Itens.Font) > woDescricao.WidthF
                        wsDescricao = Mid(wsDescricao, 1, wsDescricao.Length - Len(" - " & MFFormatarMoeda(pdlPercDesc, 2) & " %"))
                    End While
                End If
                wsDescricao += " - " & MFFormatarMoeda(pdlPercDesc, 2) & "%"
            End If
        End If

        Return wsDescricao & IIf(Danfe.DANFELinhaDupla, vbCrLf, "")
    End Function
    Private Function MFTotalProdutoBruto(pdcPrecUnitario As Decimal, pdlQuantidade As Double, pdlPesoLiquido As Decimal, pbTotalporKg As Boolean) As Decimal
        Dim wdcQuantidade As Double = 0
        wdcQuantidade = IIf(pbTotalporKg, pdlPesoLiquido, pdlQuantidade)

        If pbTotalporKg Then
            wdcQuantidade = pdlPesoLiquido
        Else
            wdcQuantidade = pdlQuantidade
        End If

        Return MFRound(pdcPrecUnitario * wdcQuantidade, 2, IIf(Danfe.NotaSaida("TipoArredondamento").ToString = "A", Util.CSTipoArredondamento.Arredondar, Util.CSTipoArredondamento.Truncar))
    End Function
End Class
