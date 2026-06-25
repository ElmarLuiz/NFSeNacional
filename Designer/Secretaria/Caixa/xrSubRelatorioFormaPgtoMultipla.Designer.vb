<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrSubRelatorioFormaPgtoMultipla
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
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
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
        Me.xrLblColValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColQuantidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetQuantidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.xrLblTotQuantidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.xrLblTotalCaixaTexto = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblDetQuantidade, Me.xrLblDetValorPago, Me.xrLblDetDescricao})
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
        Me.xrLblDetDescricao.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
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
        Me.topMargem.HeightF = 10.83337!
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
        'xrLblColValorPago
        '
        Me.xrLblColValorPago.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.xrLblColValorPago.Dpi = 100.0!
        Me.xrLblColValorPago.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblColValorPago.LocationFloat = New DevExpress.Utils.PointFloat(809.5485!, 14.0!)
        Me.xrLblColValorPago.Name = "xrLblColValorPago"
        Me.xrLblColValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValorPago.SizeF = New System.Drawing.SizeF(93.33002!, 14.0!)
        Me.xrLblColValorPago.StylePriority.UseBackColor = False
        Me.xrLblColValorPago.StylePriority.UseFont = False
        Me.xrLblColValorPago.StylePriority.UsePadding = False
        Me.xrLblColValorPago.Text = "Total"
        Me.xrLblColValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColDescricao
        '
        Me.xrLblColDescricao.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.xrLblColDescricao.Dpi = 100.0!
        Me.xrLblColDescricao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblColDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0.000007947286!, 13.99997!)
        Me.xrLblColDescricao.Name = "xrLblColDescricao"
        Me.xrLblColDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDescricao.SizeF = New System.Drawing.SizeF(809.5485!, 14.0!)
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
        Me.xrLblColQuantidade.LocationFloat = New DevExpress.Utils.PointFloat(902.8785!, 13.99996!)
        Me.xrLblColQuantidade.Name = "xrLblColQuantidade"
        Me.xrLblColQuantidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColQuantidade.SizeF = New System.Drawing.SizeF(93.33!, 14.0!)
        Me.xrLblColQuantidade.StylePriority.UseBackColor = False
        Me.xrLblColQuantidade.StylePriority.UseFont = False
        Me.xrLblColQuantidade.StylePriority.UsePadding = False
        Me.xrLblColQuantidade.Text = "Quantidade"
        Me.xrLblColQuantidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetQuantidade
        '
        Me.xrLblDetQuantidade.Dpi = 100.0!
        Me.xrLblDetQuantidade.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.xrLblDetQuantidade.LocationFloat = New DevExpress.Utils.PointFloat(902.8785!, 0.6875048!)
        Me.xrLblDetQuantidade.Name = "xrLblDetQuantidade"
        Me.xrLblDetQuantidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetQuantidade.SizeF = New System.Drawing.SizeF(93.33002!, 14.0!)
        Me.xrLblDetQuantidade.StylePriority.UseFont = False
        Me.xrLblDetQuantidade.StylePriority.UsePadding = False
        Me.xrLblDetQuantidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetValorPago
        '
        Me.xrLblDetValorPago.Dpi = 100.0!
        Me.xrLblDetValorPago.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.xrLblDetValorPago.LocationFloat = New DevExpress.Utils.PointFloat(809.5485!, 2.062514!)
        Me.xrLblDetValorPago.Name = "xrLblDetValorPago"
        Me.xrLblDetValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetValorPago.SizeF = New System.Drawing.SizeF(93.33!, 14.0!)
        Me.xrLblDetValorPago.StylePriority.UseFont = False
        Me.xrLblDetValorPago.StylePriority.UsePadding = False
        Me.xrLblDetValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblTotalCaixaTexto, Me.xrLblTotValor, Me.xrLblTotQuantidade})
        Me.ReportFooter.Dpi = 100.0!
        Me.ReportFooter.HeightF = 20.83333!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'xrLblTotQuantidade
        '
        Me.xrLblTotQuantidade.Dpi = 100.0!
        Me.xrLblTotQuantidade.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotQuantidade.LocationFloat = New DevExpress.Utils.PointFloat(902.8785!, 0!)
        Me.xrLblTotQuantidade.Name = "xrLblTotQuantidade"
        Me.xrLblTotQuantidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotQuantidade.SizeF = New System.Drawing.SizeF(93.33002!, 14.0!)
        Me.xrLblTotQuantidade.StylePriority.UseFont = False
        Me.xrLblTotQuantidade.StylePriority.UsePadding = False
        XrSummary2.FormatString = "{0:#,#}"
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotQuantidade.Summary = XrSummary2
        Me.xrLblTotQuantidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotValor
        '
        Me.xrLblTotValor.Dpi = 100.0!
        Me.xrLblTotValor.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotValor.LocationFloat = New DevExpress.Utils.PointFloat(809.5485!, 0!)
        Me.xrLblTotValor.Name = "xrLblTotValor"
        Me.xrLblTotValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotValor.SizeF = New System.Drawing.SizeF(93.33002!, 14.0!)
        Me.xrLblTotValor.StylePriority.UseFont = False
        Me.xrLblTotValor.StylePriority.UsePadding = False
        XrSummary1.FormatString = "{0:n2}"
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotValor.Summary = XrSummary1
        Me.xrLblTotValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblColDescricao, Me.XrLabel1, Me.xrLblColQuantidade, Me.xrLblColValorPago})
        Me.ReportHeader.Dpi = 100.0!
        Me.ReportHeader.HeightF = 29.0!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'xrLblTotalCaixaTexto
        '
        Me.xrLblTotalCaixaTexto.Dpi = 100.0!
        Me.xrLblTotalCaixaTexto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalCaixaTexto.LocationFloat = New DevExpress.Utils.PointFloat(728.0901!, 0!)
        Me.xrLblTotalCaixaTexto.Name = "xrLblTotalCaixaTexto"
        Me.xrLblTotalCaixaTexto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalCaixaTexto.SizeF = New System.Drawing.SizeF(81.45834!, 14.0!)
        Me.xrLblTotalCaixaTexto.StylePriority.UseFont = False
        Me.xrLblTotalCaixaTexto.StylePriority.UsePadding = False
        Me.xrLblTotalCaixaTexto.Text = "Total"
        Me.xrLblTotalCaixaTexto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel1
        '
        Me.XrLabel1.BackColor = System.Drawing.Color.Gainsboro
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0.000007947286!, 0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(1099.0!, 14.0!)
        Me.XrLabel1.StylePriority.UseBackColor = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "Formas de pagamento"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrSubRelatorioFormaPgtoMultipla
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.topMargem, Me.Detail, Me.bottMargem, Me.ReportFooter, Me.ReportHeader})
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Landscape = True
        Me.Margins = New System.Drawing.Printing.Margins(40, 30, 11, 14)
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
    Friend WithEvents xrLblColValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColQuantidade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetQuantidade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents xrLblTotValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotQuantidade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents xrLblTotalCaixaTexto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
End Class
