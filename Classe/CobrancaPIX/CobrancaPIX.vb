Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraPrinting
Imports System.Data
Imports System.IO
Imports CEOSoftware.ERP.IntegracaoBancaria
Imports DevExpress.XtraRichEdit.Layout

Public Class CobrancaPIX
    Public Function ExportarPDF(ByVal pBoleto As BoletoEnvioModelo, ByVal pArquivo As String) As String
        Dim dt As New DataTable("tabela")
        dt.Columns.Add("NomeCliente", GetType(String))
        dt.Columns.Add("RazaoSocial", GetType(String))
        dt.Columns.Add("EnderecoEmpresa", GetType(String))
        dt.Columns.Add("EnderecoCliente", GetType(String))
        dt.Columns.Add("Valor", GetType(Decimal))
        dt.Columns.Add("qrCodeConteudo", GetType(String))
        dt.Columns.Add("Observacao", GetType(String))
        dt.Columns.Add("DataEmissao", GetType(String))
        dt.Columns.Add("DataVencimento", GetType(String))
        dt.Columns.Add("NumeroAReceber", GetType(String))
        dt.Columns.Add("Desconto", GetType(Decimal))
        dt.Columns.Add("Juros", GetType(Decimal))
        dt.Columns.Add("Multa", GetType(Decimal))

        Dim row = dt.NewRow()
        row("NomeCliente") = pBoleto.pagador.nome
        row("RazaoSocial") = pBoleto.NomeEmpresa
        row("EnderecoEmpresa") = $"{pBoleto.Logradouro} {pBoleto.NumEndereco}, {pBoleto.Bairro}, CEP: {pBoleto.CEP}, {pBoleto.Cidade}, {pBoleto.UF}"
        row("EnderecoCliente") = $"{pBoleto.pagador.endereco} {pBoleto.pagador.numEndereco}, {pBoleto.pagador.bairro}, CEP: {pBoleto.pagador.cep}, {pBoleto.pagador.cidade}, {pBoleto.pagador.uf}"
        row("qrCodeConteudo") = pBoleto.QRCode.emv
        row("DataEmissao") = FormatDateTime(CDate(pBoleto.dataEmissao), DateFormat.ShortDate)
        row("DataVencimento") = FormatDateTime(CDate(pBoleto.dataVencimento), DateFormat.ShortDate)
        row("NumeroAReceber") = pBoleto.NumeroAReceber
        row("Observacao") = pBoleto.Observacao
        row("Valor") = pBoleto.valorOriginal
        If pBoleto.valorAbatimento > 0 Then
            row("Desconto") = pBoleto.valorAbatimento
        End If
        If pBoleto.jurosMora IsNot Nothing Then
            row("Juros") = pBoleto.jurosMora.porcentagem
        End If
        If pBoleto.multa IsNot Nothing Then
            row("Multa") = pBoleto.multa.porcentagem
        End If

        dt.Rows.Add(row)

        Dim woRelatorio As New xrCobrancaPIX
        woRelatorio.DataSource = dt
        woRelatorio.LogoBanco = MFImagemBanco(pBoleto.CodBanco)

        Dim options As New PdfExportOptions() With {
            .ShowPrintDialogOnOpen = False,
            .ConvertImagesToJpeg = True
            }

        woRelatorio.ExportToPdf(pArquivo, options)
        Return pArquivo
    End Function
    Public Function ExportarPDF(ByVal pListaBoletoEnvio As List(Of CEOSoftware.ERP.IntegracaoBancaria.BoletoEnvioModelo)) As String
        Dim wsArquivo As String = ""
        Try
            Dim waArquivos As New List(Of String)
            Dim woPDFMerge As New CEOSoftware.PDFMerge

            For Each b In pListaBoletoEnvio
                wsArquivo = MFNomeArquivoPDF()
                ExportarPDF(b, wsArquivo)
                woPDFMerge.PDFIncluir(wsArquivo)
            Next

            If woPDFMerge.TotalPDFIncluido > 1 Then
                woPDFMerge.PDFGerar = MFNomeArquivoPDF()
                woPDFMerge.Merge()
                Return woPDFMerge.PDFGerar
            Else
                Return wsArquivo
            End If
        Catch ex As Exception
            Throw New ApplicationException("Erro ao exportar cobrança PIX para PDF", ex)
        End Try
    End Function
    Private Function MFImagemBanco(ByVal pCodBanco As String) As String
        Dim basePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AcbrLib", "Logos")
        Dim logoPath = System.IO.Path.Combine(basePath, Left(pCodBanco, 3) + ".bmp")

        If (System.IO.File.Exists(logoPath)) Then
            Return logoPath
        End If
        Return ""
    End Function
    Private Function MFNomeArquivoPDF() As String
        Dim wsArquivo As String = ""
        Try
            wsArquivo = IO.Path.GetTempFileName
            If Not MFEmpty(wsArquivo) Then
                MFExcluirArquivo(wsArquivo)
            End If
            Return $"{IO.Path.ChangeExtension(IO.Path.GetTempFileName, ".pdf")}"
        Catch ex As Exception
            If ex.Message.Contains("exist") Then
                Throw New Exception($"Não foi possível criar arquivo temporário, apague os registros da pasta: {IO.Path.GetTempPath}.")
            End If
            Throw New Exception(ex.Message)
        End Try
    End Function
End Class
