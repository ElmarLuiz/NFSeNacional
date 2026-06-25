<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrSubRelatorioTaxas
    Inherits DevExpress.XtraReports.UI.XtraReport

    'XtraReport overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Designer
    'It can be modified using the Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim XrSummary5 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary3 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary4 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.pNomeRelatorio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pNomeConsulta = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pCodNomeEmpresa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.xrLblDetDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.pCodNomeUsuario = New DevExpress.XtraReports.Parameters.Parameter()
        Me.bottMargem = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.topMargem = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.pVersao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.ParametroConsultas = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pDataHoraEmissao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.xrLblDetValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetQuantidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.xrLblTotQuantidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.xrLblColValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColQuantidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalCaixaTexto = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel10 = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'pNomeRelatorio
        '
        Me.pNomeRelatorio.Description = "Nome do relatório"
        Me.pNomeRelatorio.Name = "pNomeRelatorio"
        Me.pNomeRelatorio.Visible = False
        '
        'pNomeConsulta
        '
        Me.pNomeConsulta.Description = "Nome da consulta"
        Me.pNomeConsulta.Name = "pNomeConsulta"
        Me.pNomeConsulta.Visible = False
        '
        'pCodNomeEmpresa
        '
        Me.pCodNomeEmpresa.Description = "Código + NomeFantasia da Empresa"
        Me.pCodNomeEmpresa.Name = "pCodNomeEmpresa"
        Me.pCodNomeEmpresa.Visible = False
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblDetQuantidade, Me.xrLblDetValorPago, Me.xrLblDetDesc, Me.xrLblDetJuros, Me.xrLblDetValor, Me.xrLblDetDescricao})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 16.75002!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'xrLblDetDescricao
        '
        Me.xrLblDetDescricao.Dpi = 100.0!
        Me.xrLblDetDescricao.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.xrLblDetDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 1.37501!)
        Me.xrLblDetDescricao.Name = "xrLblDetDescricao"
        Me.xrLblDetDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetDescricao.SizeF = New System.Drawing.SizeF(414.2917!, 14.0!)
        Me.xrLblDetDescricao.StylePriority.UseFont = False
        Me.xrLblDetDescricao.StylePriority.UsePadding = False
        '
        'pCodNomeUsuario
        '
        Me.pCodNomeUsuario.Description = "Código + Nome Usuario "
        Me.pCodNomeUsuario.Name = "pCodNomeUsuario"
        Me.pCodNomeUsuario.Visible = False
        '
        'bottMargem
        '
        Me.bottMargem.Dpi = 100.0!
        Me.bottMargem.HeightF = 13.54163!
        Me.bottMargem.Name = "bottMargem"
        '
        'topMargem
        '
        Me.topMargem.Dpi = 100.0!
        Me.topMargem.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.topMargem.HeightF = 15.00003!
        Me.topMargem.Name = "topMargem"
        Me.topMargem.StylePriority.UseFont = False
        '
        'pVersao
        '
        Me.pVersao.Description = "Versão do sistema"
        Me.pVersao.Name = "pVersao"
        Me.pVersao.Visible = False
        '
        'ParametroConsultas
        '
        Me.ParametroConsultas.Name = "ParametroConsultas"
        Me.ParametroConsultas.Visible = False
        '
        'pDataHoraEmissao
        '
        Me.pDataHoraEmissao.Description = "Data de Impressão"
        Me.pDataHoraEmissao.Name = "pDataHoraEmissao"
        Me.pDataHoraEmissao.Type = GetType(Date)
        Me.pDataHoraEmissao.Visible = False
        '
        'xrLblDetValorPago
        '
        Me.xrLblDetValorPago.Dpi = 100.0!
        Me.xrLblDetValorPago.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.xrLblDetValorPago.LocationFloat = New DevExpress.Utils.PointFloat(772.9496!, 1.37501!)
        Me.xrLblDetValorPago.Name = "xrLblDetValorPago"
        Me.xrLblDetValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetValorPago.SizeF = New System.Drawing.SizeF(131.2171!, 14.0!)
        Me.xrLblDetValorPago.StylePriority.UseFont = False
        Me.xrLblDetValorPago.StylePriority.UsePadding = False
        Me.xrLblDetValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetDesc
        '
        Me.xrLblDetDesc.Dpi = 100.0!
        Me.xrLblDetDesc.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.xrLblDetDesc.LocationFloat = New DevExpress.Utils.PointFloat(653.3992!, 1.375008!)
        Me.xrLblDetDesc.Name = "xrLblDetDesc"
        Me.xrLblDetDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetDesc.SizeF = New System.Drawing.SizeF(119.5504!, 14.0!)
        Me.xrLblDetDesc.StylePriority.UseFont = False
        Me.xrLblDetDesc.StylePriority.UsePadding = False
        Me.xrLblDetDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetJuros
        '
        Me.xrLblDetJuros.Dpi = 100.0!
        Me.xrLblDetJuros.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.xrLblDetJuros.LocationFloat = New DevExpress.Utils.PointFloat(533.8455!, 1.37501!)
        Me.xrLblDetJuros.Name = "xrLblDetJuros"
        Me.xrLblDetJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetJuros.SizeF = New System.Drawing.SizeF(119.5538!, 14.0!)
        Me.xrLblDetJuros.StylePriority.UseFont = False
        Me.xrLblDetJuros.StylePriority.UsePadding = False
        Me.xrLblDetJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetValor
        '
        Me.xrLblDetValor.Dpi = 100.0!
        Me.xrLblDetValor.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.xrLblDetValor.LocationFloat = New DevExpress.Utils.PointFloat(414.2917!, 1.37501!)
        Me.xrLblDetValor.Name = "xrLblDetValor"
        Me.xrLblDetValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetValor.SizeF = New System.Drawing.SizeF(119.5538!, 14.0!)
        Me.xrLblDetValor.StylePriority.UseFont = False
        Me.xrLblDetValor.StylePriority.UsePadding = False
        Me.xrLblDetValor.Tag = "Valor"
        Me.xrLblDetValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetQuantidade
        '
        Me.xrLblDetQuantidade.Dpi = 100.0!
        Me.xrLblDetQuantidade.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.xrLblDetQuantidade.LocationFloat = New DevExpress.Utils.PointFloat(904.1667!, 1.375008!)
        Me.xrLblDetQuantidade.Name = "xrLblDetQuantidade"
        Me.xrLblDetQuantidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetQuantidade.SizeF = New System.Drawing.SizeF(93.33337!, 14.0!)
        Me.xrLblDetQuantidade.StylePriority.UseFont = False
        Me.xrLblDetQuantidade.StylePriority.UsePadding = False
        Me.xrLblDetQuantidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblTotalCaixaTexto, Me.xrLblTotValor, Me.xrLblTotJuros, Me.xrLblTotDesc, Me.xrLblTotValorPago, Me.xrLblTotQuantidade})
        Me.ReportFooter.Dpi = 100.0!
        Me.ReportFooter.HeightF = 26.04167!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'xrLblTotQuantidade
        '
        Me.xrLblTotQuantidade.Dpi = 100.0!
        Me.xrLblTotQuantidade.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotQuantidade.LocationFloat = New DevExpress.Utils.PointFloat(904.1667!, 6.020832!)
        Me.xrLblTotQuantidade.Name = "xrLblTotQuantidade"
        Me.xrLblTotQuantidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotQuantidade.SizeF = New System.Drawing.SizeF(93.33337!, 14.0!)
        Me.xrLblTotQuantidade.StylePriority.UseFont = False
        Me.xrLblTotQuantidade.StylePriority.UsePadding = False
        XrSummary5.FormatString = "{0:#,#}"
        XrSummary5.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotQuantidade.Summary = XrSummary5
        Me.xrLblTotQuantidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotValor
        '
        Me.xrLblTotValor.Dpi = 100.0!
        Me.xrLblTotValor.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotValor.LocationFloat = New DevExpress.Utils.PointFloat(414.2917!, 6.020834!)
        Me.xrLblTotValor.Name = "xrLblTotValor"
        Me.xrLblTotValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotValor.SizeF = New System.Drawing.SizeF(119.5538!, 14.0!)
        Me.xrLblTotValor.StylePriority.UseFont = False
        Me.xrLblTotValor.StylePriority.UsePadding = False
        XrSummary1.FormatString = "{0:n2}"
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotValor.Summary = XrSummary1
        Me.xrLblTotValor.Tag = "Valor"
        Me.xrLblTotValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotJuros
        '
        Me.xrLblTotJuros.Dpi = 100.0!
        Me.xrLblTotJuros.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotJuros.LocationFloat = New DevExpress.Utils.PointFloat(533.8455!, 6.020834!)
        Me.xrLblTotJuros.Name = "xrLblTotJuros"
        Me.xrLblTotJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotJuros.SizeF = New System.Drawing.SizeF(119.5538!, 14.0!)
        Me.xrLblTotJuros.StylePriority.UseFont = False
        Me.xrLblTotJuros.StylePriority.UsePadding = False
        XrSummary2.FormatString = "{0:n2}"
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotJuros.Summary = XrSummary2
        Me.xrLblTotJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotDesc
        '
        Me.xrLblTotDesc.Dpi = 100.0!
        Me.xrLblTotDesc.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotDesc.LocationFloat = New DevExpress.Utils.PointFloat(653.3992!, 6.020832!)
        Me.xrLblTotDesc.Name = "xrLblTotDesc"
        Me.xrLblTotDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotDesc.SizeF = New System.Drawing.SizeF(119.5504!, 14.0!)
        Me.xrLblTotDesc.StylePriority.UseFont = False
        Me.xrLblTotDesc.StylePriority.UsePadding = False
        XrSummary3.FormatString = "{0:n2}"
        XrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotDesc.Summary = XrSummary3
        Me.xrLblTotDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotValorPago
        '
        Me.xrLblTotValorPago.Dpi = 100.0!
        Me.xrLblTotValorPago.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotValorPago.LocationFloat = New DevExpress.Utils.PointFloat(772.9496!, 6.020834!)
        Me.xrLblTotValorPago.Name = "xrLblTotValorPago"
        Me.xrLblTotValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotValorPago.SizeF = New System.Drawing.SizeF(131.2171!, 14.0!)
        Me.xrLblTotValorPago.StylePriority.UseFont = False
        Me.xrLblTotValorPago.StylePriority.UsePadding = False
        XrSummary4.FormatString = "{0:n2}"
        XrSummary4.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotValorPago.Summary = XrSummary4
        Me.xrLblTotValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel10, Me.xrLblColValorPago, Me.xrLblColDesc, Me.xrLblColJuros, Me.xrLblColValor, Me.xrLblColDescricao, Me.xrLblColQuantidade})
        Me.ReportHeader.Dpi = 100.0!
        Me.ReportHeader.HeightF = 40.625!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'xrLblColValorPago
        '
        Me.xrLblColValorPago.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.xrLblColValorPago.Dpi = 100.0!
        Me.xrLblColValorPago.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblColValorPago.LocationFloat = New DevExpress.Utils.PointFloat(772.9496!, 21.0!)
        Me.xrLblColValorPago.Name = "xrLblColValorPago"
        Me.xrLblColValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValorPago.SizeF = New System.Drawing.SizeF(131.2171!, 14.0!)
        Me.xrLblColValorPago.StylePriority.UseBackColor = False
        Me.xrLblColValorPago.StylePriority.UseFont = False
        Me.xrLblColValorPago.StylePriority.UsePadding = False
        Me.xrLblColValorPago.Text = "Total"
        Me.xrLblColValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColDesc
        '
        Me.xrLblColDesc.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.xrLblColDesc.Dpi = 100.0!
        Me.xrLblColDesc.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblColDesc.LocationFloat = New DevExpress.Utils.PointFloat(653.3992!, 20.99999!)
        Me.xrLblColDesc.Name = "xrLblColDesc"
        Me.xrLblColDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDesc.SizeF = New System.Drawing.SizeF(119.5504!, 14.0!)
        Me.xrLblColDesc.StylePriority.UseBackColor = False
        Me.xrLblColDesc.StylePriority.UseFont = False
        Me.xrLblColDesc.StylePriority.UsePadding = False
        Me.xrLblColDesc.Text = "Desconto"
        Me.xrLblColDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColJuros
        '
        Me.xrLblColJuros.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.xrLblColJuros.Dpi = 100.0!
        Me.xrLblColJuros.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblColJuros.LocationFloat = New DevExpress.Utils.PointFloat(533.8455!, 20.99999!)
        Me.xrLblColJuros.Name = "xrLblColJuros"
        Me.xrLblColJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColJuros.SizeF = New System.Drawing.SizeF(119.5538!, 14.0!)
        Me.xrLblColJuros.StylePriority.UseBackColor = False
        Me.xrLblColJuros.StylePriority.UseFont = False
        Me.xrLblColJuros.StylePriority.UsePadding = False
        Me.xrLblColJuros.Text = "Juros"
        Me.xrLblColJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColValor
        '
        Me.xrLblColValor.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.xrLblColValor.Dpi = 100.0!
        Me.xrLblColValor.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblColValor.LocationFloat = New DevExpress.Utils.PointFloat(414.2917!, 20.99999!)
        Me.xrLblColValor.Name = "xrLblColValor"
        Me.xrLblColValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValor.SizeF = New System.Drawing.SizeF(119.5538!, 14.0!)
        Me.xrLblColValor.StylePriority.UseBackColor = False
        Me.xrLblColValor.StylePriority.UseFont = False
        Me.xrLblColValor.StylePriority.UsePadding = False
        Me.xrLblColValor.Text = "Valor"
        Me.xrLblColValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColDescricao
        '
        Me.xrLblColDescricao.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.xrLblColDescricao.Dpi = 100.0!
        Me.xrLblColDescricao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblColDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 20.99997!)
        Me.xrLblColDescricao.Name = "xrLblColDescricao"
        Me.xrLblColDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDescricao.SizeF = New System.Drawing.SizeF(414.2917!, 14.0!)
        Me.xrLblColDescricao.StylePriority.UseBackColor = False
        Me.xrLblColDescricao.StylePriority.UseFont = False
        Me.xrLblColDescricao.StylePriority.UsePadding = False
        Me.xrLblColDescricao.Text = "Descrição"
        '
        'xrLblColQuantidade
        '
        Me.xrLblColQuantidade.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.xrLblColQuantidade.Dpi = 100.0!
        Me.xrLblColQuantidade.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblColQuantidade.LocationFloat = New DevExpress.Utils.PointFloat(904.1667!, 20.99998!)
        Me.xrLblColQuantidade.Name = "xrLblColQuantidade"
        Me.xrLblColQuantidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColQuantidade.SizeF = New System.Drawing.SizeF(93.33337!, 14.0!)
        Me.xrLblColQuantidade.StylePriority.UseBackColor = False
        Me.xrLblColQuantidade.StylePriority.UseFont = False
        Me.xrLblColQuantidade.StylePriority.UsePadding = False
        Me.xrLblColQuantidade.Text = "Quantidade"
        Me.xrLblColQuantidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalCaixaTexto
        '
        Me.xrLblTotalCaixaTexto.Dpi = 100.0!
        Me.xrLblTotalCaixaTexto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalCaixaTexto.LocationFloat = New DevExpress.Utils.PointFloat(332.8333!, 6.020832!)
        Me.xrLblTotalCaixaTexto.Name = "xrLblTotalCaixaTexto"
        Me.xrLblTotalCaixaTexto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalCaixaTexto.SizeF = New System.Drawing.SizeF(81.45834!, 14.0!)
        Me.xrLblTotalCaixaTexto.StylePriority.UseFont = False
        Me.xrLblTotalCaixaTexto.StylePriority.UsePadding = False
        Me.xrLblTotalCaixaTexto.Text = "Total"
        Me.xrLblTotalCaixaTexto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel10
        '
        Me.XrLabel10.BackColor = System.Drawing.Color.Gainsboro
        Me.XrLabel10.Dpi = 100.0!
        Me.XrLabel10.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel10.LocationFloat = New DevExpress.Utils.PointFloat(0!, 7.0!)
        Me.XrLabel10.Name = "XrLabel10"
        Me.XrLabel10.SizeF = New System.Drawing.SizeF(1099.0!, 14.0!)
        Me.XrLabel10.StylePriority.UseBackColor = False
        Me.XrLabel10.StylePriority.UseFont = False
        Me.XrLabel10.StylePriority.UseTextAlignment = False
        Me.XrLabel10.Text = "Serviços / Taxas"
        Me.XrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrSubRelatorioTaxas
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.topMargem, Me.Detail, Me.bottMargem, Me.ReportFooter, Me.ReportHeader})
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Landscape = True
        Me.Margins = New System.Drawing.Printing.Margins(40, 30, 15, 14)
        Me.PageHeight = 827
        Me.PageWidth = 1169
        Me.PaperKind = System.Drawing.Printing.PaperKind.A4
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.pCodNomeUsuario, Me.pCodNomeEmpresa, Me.pVersao, Me.pNomeConsulta, Me.pNomeRelatorio, Me.pDataHoraEmissao, Me.ParametroConsultas})
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.SnapGridSize = 4.166667!
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents pNomeRelatorio As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pNomeConsulta As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pCodNomeEmpresa As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pCodNomeUsuario As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pVersao As DevExpress.XtraReports.Parameters.Parameter
    Public WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Public WithEvents bottMargem As DevExpress.XtraReports.UI.BottomMarginBand
    Public WithEvents topMargem As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents pDataHoraEmissao As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents ParametroConsultas As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents xrLblDetDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetQuantidade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents xrLblTotValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotQuantidade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents xrLblColValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColQuantidade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalCaixaTexto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel10 As DevExpress.XtraReports.UI.XRLabel
End Class
