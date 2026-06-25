Imports System.Data
Imports System.Drawing
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CEOSoftware.ERP.NFe
Imports CEOSoftware.Util
Imports DevExpress.XtraPrinting.Drawing
Imports DevExpress.XtraReports.UI.XtraReport

Public Class xrNFCeDANFE2

    Dim woTabela As DataTable
    Dim woTabelaSub As DataTable
    Dim woTabelaSubComprovanteTEF As DataTable

    Dim woReportSub As DevExpress.XtraReports.UI.XtraReport
    Dim woReportSubComprovanteTEF As DevExpress.XtraReports.UI.XtraReport

    Dim wsOrdemItem As Integer = 0

    ''' <summary>
    ''' Valor inteiro indicando a razão de redução do QRCode. 
    ''' Quanto maior o número, mais reduzidas serão suas dimensões.
    ''' </summary>
    ''' <param name="poDataSource">Dataset com os dados do relatório e do sub-relatório.</param>
    ''' <param name="psNomeTabelaDANFE">Nome do datatable que contém os dados do relatório principal.</param>
    ''' <param name="psNomeTabelaFormasPagamento">Nome do datatable que contém os dados do sub-relatório.</param>
    ''' <remarks></remarks>
    Public Sub New(ByRef poDataSource As DataSet, ByVal psNomeTabelaDANFE As String, ByVal psNomeTabelaFormasPagamento As String)
        ' This call is required by the designer.
        InitializeComponent()

        If poDataSource Is Nothing Or psNomeTabelaDANFE Is Nothing Then
            Exit Sub
        End If

        woTabela = poDataSource.Tables(psNomeTabelaDANFE)
        woTabelaSub = poDataSource.Tables(psNomeTabelaFormasPagamento)
        woTabelaSubComprovanteTEF = poDataSource.Tables(psNomeTabelaFormasPagamento)

        Util.BindDataSourceToReport(Me, woTabela)
        woReportSub = New xrNFCeDANFEFormasPagamento(woTabelaSub)
        xrSubRepFormasPagamento.ReportSource = woReportSub

        woReportSubComprovanteTEF = New xrNFCeDANFEComprovanteTEF(woTabelaSubComprovanteTEF)
        xrSubRepComprovanteTEF.ReportSource = woReportSubComprovanteTEF
        MFTamanhofonte()

        If MFEmpty(woTabela.Rows(0)("NFeProtocolo")) OrElse woTabela.Rows(0)("NFeProtocolo") = NFe.DadosNFe.ContingenciaOfflineProtocoloAutorizacao Then
            Me.Bands("GroupFooter4").Visible = True
            Me.Bands("GroupHeader2").Visible = True
        Else
            Me.Bands("GroupFooter4").Visible = False
            Me.Bands("GroupHeader2").Visible = False
        End If

        If MFVal(woTabela.Rows(0)("TipoAmbiente")) <= 1 Then
            Me.Bands("GroupFooter2").Visible = False
            Me.Bands("GroupFooter4").Visible = False
        Else
            Me.Bands("GroupFooter2").Visible = True
        End If

        Me.Bands("GroupFooter6").Visible = (woTabelaSub.Rows.Count > 0)
        Me.Bands("GroupFooter7").Visible = Me.DataSource.Rows(0)("Situacao") <> "C"
        Me.Bands("GroupFooter8").Visible = (Me.DataSource.Rows(0)("InformacoesComplementaresNFCe").ToString.Trim <> String.Empty)
        Me.Bands("GroupFooter9").Visible = (Me.DataSource.Rows(0)("ClienteNaoIdentificadoSN") = True)
        Me.Bands("GroupFooter5").Visible = (Me.DataSource.Rows(0)("ClienteNaoIdentificadoSN") = False)
        Me.Bands("GroupFooter10").Visible = True
        If CBool(Cadastros.Dados.ConfiguracaoVariavel.LerConfiguracao("ImprimirComprovanteTEFJuntoComNFCe", "0")) Then
            If woTabelaSubComprovanteTEF.Rows.Count > 0 Then
                Me.Bands("GroupFooter11").Visible = (woTabelaSubComprovanteTEF.Rows(0)("Comprovante1") <> String.Empty)
            End If
        End If

        If Me.DataSource.Rows(0)("Situacao") <> "C" Then
            Me.DrawWatermark = False
            Me.Watermark.Text = ""
        End If

        If Not MFEmpty(Me.DataSource.Rows(0)("Versao").ToString) Then
            lbVersaoXML.Text = Me.DataSource.Rows(0)("Versao").ToString
        End If
    End Sub

    Private Sub xrVia_PrintOnPage(sender As Object, e As DevExpress.XtraReports.UI.PrintOnPageEventArgs) Handles xrVia.PrintOnPage
        sender.Text = xrVia.Text
    End Sub

    Private Sub lbSerieFiscal_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbSerieFiscal.BeforePrint
        If Me.DataSource IsNot Nothing Then
            lbSerieFiscal.Text = String.Format("{0:000}", GetCurrentRow().Row("SerieFiscal"))
        End If
    End Sub

    Private Sub XrLabel1_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel1.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If Me.DataSource.Rows(0)("Inscricao_RGCliente") <> " " Then
                If Me.DataSource.Rows(0)("ECFInsc_RGSN") Then
                    XrLabel1.Visible = True
                End If
            End If
        End If
    End Sub

    Private Sub XrLabel5_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel5.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If Me.DataSource.Rows(0)("Inscricao_RGCliente") <> " " Then
                If Me.DataSource.Rows(0)("ECFInsc_RGSN") Then
                    If Me.DataSource.Rows(0)("CGC_CPF").ToString.Length < 14 Then
                        XrLabel5.Text = "RG:"
                    End If
                    XrLabel5.Visible = True
                End If
            End If
        End If
    End Sub

    Private Sub lbCNPJEmpresa_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbCNPJEmpresa.BeforePrint
        If Me.DataSource IsNot Nothing Then
            lbCNPJEmpresa.Text = Util.MFFormatarCPFCNPJ(Me.DataSource.Rows(0)("CNPJEmpresa"))
        End If
    End Sub
    Private Sub lbCNPJ_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbCNPJ.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If Me.DataSource.Rows(0)("CNPJEmpresa").ToString.Length < 14 Then
                lbCNPJ.Text = "CPF"
            End If
        End If
    End Sub

    Private Sub lbDataHoraNFeProtocolo_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbDataHoraNFeProtocolo.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If MFEmpty(Me.DataSource.Rows(0)("NfeProtocolo")) Then
                lbDataHoraNFeProtocolo.Visible = False
            End If
        End If
    End Sub

    Private Sub lbData_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbData.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If MFEmpty(Me.DataSource.Rows(0)("NfeProtocolo")) Then
                lbData.Visible = False
            End If
        End If
    End Sub
    Private Sub xrNFCeDANFE2_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles MyBase.BeforePrint
        If Name = "Via estabelecimento" Then
            xrVia.Text = "Via estabelecimento"
        End If
    End Sub

    Private Sub lbFormaEnvioDescricao_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs)
        If Me.DataSource IsNot Nothing Then
            sender.Text = Me.DataSource.Rows(0)("FormaEnvioDescricao")
        End If
    End Sub

    Private Sub lbQuantidade_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbQuantidade.BeforePrint
        Try
            If Me.DataSource IsNot Nothing Then
                If Not MFEmpty(GetCurrentRow().Row("Quantidade").ToString()) AndAlso Not MFEmpty(GetCurrentRow().Row("NumDecimais").ToString()) AndAlso MFVal(GetCurrentRow().Row("Quantidade").ToString()) < 1 Then
                    lbQuantidade.Text = MFFormatarMoeda(GetCurrentRow().Row("Quantidade"), MFVal(GetCurrentRow().Row("NumDecimais")))
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub lbSubTotal_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles lbSubtotal.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If Me.DataSource.Rows(0)("Situacao") = "C" Then
                lbSubtotal.Text = "0,00"
            End If
        End If
    End Sub
    Private Sub lbOrdemItem_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles lbOrdemItem.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If MFVal(GetCurrentRow().Row("OrdemItem").ToString()) <> 0 Then
                If MFVal(lbOrdemItem.Text) = 1 Then
                    wsOrdemItem = 1
                    lbOrdemItem.Text = wsOrdemItem
                    wsOrdemItem += 1
                Else
                    lbOrdemItem.Text = wsOrdemItem
                    wsOrdemItem += 1
                End If
            End If
        End If
    End Sub
    Private Sub XrPanel1_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrPanel1.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If Not MFEmpty(GetCurrentRow().Row("TotalDescontoItem").ToString()) Then
                If GetCurrentRow("TotalDescontoItem") > 0 Then
                    xrDescontoItem.Text = FormatNumber(GetCurrentRow("TotalDescontoItem") * (-1), 2)
                End If
            End If
            If Not MFEmpty(GetCurrentRow().Row("PrecoUnitario").ToString()) Then
                If GetCurrentRow("PrecoUnitario") = GetCurrentRow("PrecoUnitario") Then
                    xrPrecocunitario.Text = FormatNumber(GetCurrentRow("PrecoUnitario"), 2)
                End If
            End If

            If Not MFEmpty(GetCurrentRow().Row("PrecoFinal").ToString()) AndAlso Not MFEmpty(GetCurrentRow().Row("PrecoUnitario").ToString()) Then
                If GetCurrentRow("PrecoFinal") < GetCurrentRow("PrecoUnitario") Then
                    xrPrecoFinal.Text = FormatNumber(GetCurrentRow("PrecoFinal"), 2)
                Else
                    xrPrecoFinal.Text = FormatNumber(MFVal(GetCurrentRow("PrecoUnitario")) - MFVal(GetCurrentRow().Row("TotalDescontoItem")), 2)
                End If
            Else
                If MFEmpty(GetCurrentRow().Row("PrecoUnitario").ToString()) AndAlso MFEmpty(GetCurrentRow().Row("TotalDescontoItem").ToString()) OrElse Me.DataSource.Rows(0)("Situacao") = "C" Then
                    xrPrecoFinal.Visible = False
                    xrDescontoItem.Visible = False
                    xrPrecocunitario.Visible = False
                    xrDescontoSobreItem.Visible = False
                    xrDe.Visible = False
                    xrPor.Visible = False
                End If
            End If
        End If
    End Sub
    Private Sub xrDe_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles xrDe.BeforePrint, xrPrecoFinal.BeforePrint, xrPrecocunitario.BeforePrint, xrPor.BeforePrint, xrDescontoItem.BeforePrint, xrDescontoSobreItem.BeforePrint
        If Me.DataSource IsNot Nothing Then
            If Not MFEmpty(GetCurrentRow().Row("TotalDescontoItem").ToString()) Then
                If GetCurrentRow("TotalDescontoItem") > 0.00 Then
                    e.Cancel = False
                Else
                    e.Cancel = True
                End If
            End If
        End If
    End Sub
    Private Sub lbVersaoSistema_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbVersaoSistema.BeforePrint
        Dim woVersao As String = woERP.Versao
        lbVersaoSistema.Text = "CEOSoftware ERP " & woVersao
    End Sub
    Private Sub lbPropaganda_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbPropaganda.BeforePrint

        lbPropaganda.Text = "CEOSoftware Sistemas de Informática Ltda." & vbCrLf & "(32) 3257-3400  www.ceosoftware.com.br "
    End Sub

    Private Sub xrNFCeDANFE2_AfterPrint(sender As Object, e As EventArgs) Handles Me.AfterPrint
        If Me.DataSource IsNot Nothing Then
            If Me.DataSource.Rows(0)("Situacao") = "C" Then
                Pages(0).AssignWatermark(CreateTextWatermark("Cancelado"))
            End If
        End If
    End Sub
    Private Function CreateTextWatermark(ByVal text As String) As Watermark
        Dim textWatermark As New Watermark()
        textWatermark.Text = text
        textWatermark.TextDirection = DirectionMode.ForwardDiagonal
        textWatermark.Font = New Font(textWatermark.Font.FontFamily, 44)
        textWatermark.ForeColor = Color.Red
        textWatermark.TextTransparency = 150
        textWatermark.ShowBehind = False
        Return textWatermark
    End Function

    Public Sub MFTamanhofonte()
        Dim wiFonteDanfeNfce As Integer = EmpresasConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Empresa.Codigo, "TamanhoFonteDanfeNfc-e", 0)
        If wiFonteDanfeNfce = 1 Then
            lbItem.Font = New System.Drawing.Font(lbItem.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbDescricao.Font = New System.Drawing.Font(lbDescricao.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbCodigo.Font = New System.Drawing.Font(lbCodigo.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbQtde.Font = New System.Drawing.Font(lbQtde.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbUn.Font = New System.Drawing.Font(lbUn.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbVlUnit.Font = New System.Drawing.Font(lbVlUnit.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbVlTotal.Font = New System.Drawing.Font(lbVlTotal.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbOrdemItem.Font = New System.Drawing.Font(lbOrdemItem.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbDescricaoProduto.Font = New System.Drawing.Font(lbDescricaoProduto.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbCodDigitado.Font = New Font(lbCodDigitado.Font.FontFamily, 8)
            lbQuantidade.Font = New Font(lbQuantidade.Font.FontFamily, 8)
            lbUnidadeSaida.Font = New Font(lbUnidadeSaida.Font.FontFamily, 8)
            lbPrecoUnitario.Font = New Font(lbPrecoUnitario.Font.FontFamily, 8)
            lbTotalProduto.Font = New System.Drawing.Font(lbTotalProduto.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            xrDe.Font = New System.Drawing.Font(xrDe.Font.FontFamily, 7.0!, System.Drawing.FontStyle.Bold)
            xrPrecocunitario.Font = New Font(xrPrecocunitario.Font.FontFamily, 7)
            xrPor.Font = New System.Drawing.Font(xrPor.Font.FontFamily, 7.0!, System.Drawing.FontStyle.Bold)
            xrPrecoFinal.Font = New Font(xrPrecoFinal.Font.FontFamily, 7)
            xrDescontoSobreItem.Font = New Font(xrDescontoSobreItem.Font.FontFamily, 7)
            xrDescontoItem.Font = New Font(xrDescontoItem.Font.FontFamily, 7)
            lbQTDTOTALDEITENS.Font = New Font(lbQTDTOTALDEITENS.Font.FontFamily, 8)
            lbValor.Font = New Font(lbValor.Font.FontFamily, 8)
            lbACRESCIMOS.Font = New Font(lbACRESCIMOS.Font.FontFamily, 8)
            lbDESCONTOS.Font = New Font(lbDESCONTOS.Font.FontFamily, 8)
            lbVALORAPAGAR.Font = New System.Drawing.Font(lbVALORAPAGAR.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
            lbTotalItens.Font = New Font(lbTotalItens.Font.FontFamily, 8)
            lbSubtotal.Font = New Font(lbSubtotal.Font.FontFamily, 8)
            lbOutrasDespesas.Font = New Font(lbOutrasDespesas.Font.FontFamily, 8)
            lbTotalDesconto.Font = New Font(lbTotalDesconto.Font.FontFamily, 8)
            lbValorNota.Font = New System.Drawing.Font(lbValorNota.Font.FontFamily, 8.0!, System.Drawing.FontStyle.Bold)
        End If
    End Sub

End Class